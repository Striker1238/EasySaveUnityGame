using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Threading.Tasks;
using UnityEngine;

namespace EasySaveUnityGameSystem
{
    public static class SaveManager
    {
        private static Dictionary<string, ISaveable> _registry = new();
        private static ISaveStorage _saveStorage;
        private static SaveSystemSettings _settings;

        public static bool IsInitialized => _saveStorage != null;

        public static void Initialize(SaveSystemSettings settings, ISaveStorage storage = null)
        {
            if (settings == null)
                throw new ArgumentNullException(nameof(settings));

            _settings = settings;
            _saveStorage = storage ?? new FileSaveStorage(
                Path.Combine(Application.persistentDataPath, settings.SaveFileName),
                new JsonSaveSerializer());
        }

        public static void Register(ISaveable saveable, string key = null)
        {
            if (saveable == null)
            {
                Debug.LogError("SaveManager.Register: saveable is null.");
                return;
            }

            if (string.IsNullOrEmpty(key))
            {
                key = saveable.GetType().Name;
            }

            if (!_registry.TryAdd(key, saveable))
            {
                Debug.LogError($"SaveManager.Register: key '{key}' is already registered. " +
                               "Pass an explicit unique key for multiple instances of the same type.");
                return;
            }

            OnRegistered?.Invoke(key);
        }

        public static void Unregister(string key)
        {
            if (_registry.Remove(key))
            {
                OnUnregistered?.Invoke(key);
            }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        public static void ResetRegistry()
        {
            _registry.Clear();
            _saveStorage = null;
            _settings = null;
            OnRegistered = null;
            OnUnregistered = null;
            OnSaveCompleted = null;
            OnLoadCompleted = null;
            OnSaveFailed = null;
            OnLoadFailed = null;
        }

        /// <summary>
        /// Saves the current game state asynchronously.
        /// </summary>
        public static async Task SaveAsync()
        {
            EnsureInitialized();

            var data = new Dictionary<string, object>(_registry.Count);
            foreach (var kvp in _registry)
            {
                try
                {
                    data[kvp.Key] = kvp.Value.CaptureState();
                }
                catch (Exception ex)
                {
                    Debug.LogError($"SaveManager: CaptureState failed for '{kvp.Key}', entry skipped.");
                    Debug.LogException(ex);
                }
            }

            SaveData saveData = new SaveData
            {
                Version = _settings.Version,
                Timestamp = DateTime.UtcNow.ToString("o", CultureInfo.InvariantCulture),
                Data = data
            };

            try
            {
                await _saveStorage.SaveAsync(saveData);
            }
            catch (Exception ex)
            {
                Debug.LogError("SaveManager: save failed.");
                Debug.LogException(ex);
                OnSaveFailed?.Invoke(ex);
                return;
            }

            OnSaveCompleted?.Invoke();
        }

        /// <summary>
        /// Загружает сохраненные данные игры асинхронно.
        /// </summary>
        public static async Task LoadAsync()
        {
            EnsureInitialized();

            SaveData saveData;
            try
            {
                saveData = await _saveStorage.LoadAsync();
            }
            catch (Exception ex)
            {
                Debug.LogError("SaveManager: load failed.");
                Debug.LogException(ex);
                OnLoadFailed?.Invoke(ex);
                return;
            }

            if (saveData?.Data == null)
            {
                Debug.LogWarning("No save data found. Load operation aborted.");
                return;
            }

            if (saveData.Version > _settings.Version)
            {
                Debug.LogError($"Save file version {saveData.Version} is newer than " +
                               $"supported version {_settings.Version}. Load aborted.");
                OnLoadFailed?.Invoke(new InvalidOperationException("Save file version is newer than supported."));
                return;
            }

            if (saveData.Version < _settings.Version)
            {
                Debug.LogWarning($"Save file version {saveData.Version} is older than current " +
                                 $"{_settings.Version}. Loading as-is (no migrations defined).");
            }

            foreach (var kvp in _registry)
            {
                string key = kvp.Key;
                ISaveable saveable = kvp.Value;

                if (saveData.Data.TryGetValue(key, out object state))
                {
                    try
                    {
                        saveable.RestoreState(state);
                    }
                    catch (Exception ex)
                    {
                        Debug.LogError($"SaveManager: RestoreState failed for '{key}', entry skipped.");
                        Debug.LogException(ex);
                    }
                }
                else
                {
                    Debug.LogWarning($"No saved state found for key: {key}");
                }
            }
            OnLoadCompleted?.Invoke();
        }

        /// <summary>
        /// Удалеяет сохраненные данные игры асинхронно.
        /// </summary>
        public static Task DeleteAsync()
        {
            EnsureInitialized();
            return _saveStorage.Delete();
        }



        private static void EnsureInitialized()
        {
            if (!IsInitialized)
                throw new InvalidOperationException(
                    "SaveManager is not initialized. Call SaveManager.Initialize(settings) first.");
        }

        public static event Action<string> OnRegistered;
        public static event Action<string> OnUnregistered;
        public static event Action OnSaveCompleted;
        public static event Action OnLoadCompleted;
        public static event Action<Exception> OnSaveFailed;
        public static event Action<Exception> OnLoadFailed;
    }
}
