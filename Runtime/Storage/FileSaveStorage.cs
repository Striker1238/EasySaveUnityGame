using System;
using System.IO;
using System.Threading.Tasks;
using UnityEngine;

namespace EasySaveUnityGameSystem
{
    public class FileSaveStorage : ISaveStorage
    {
        private readonly string _filePath;
        private readonly string _backupFilePath;
        private readonly string _tempFilePath;
        private readonly ISaveSerializer _serializer;

        public FileSaveStorage(string filePath, ISaveSerializer serializer)
        {
            if (string.IsNullOrEmpty(filePath))
                throw new ArgumentException("File path must not be empty.", nameof(filePath));

            _filePath = filePath;
            _backupFilePath = filePath + ".bak";
            _tempFilePath = filePath + ".tmp";
            _serializer = serializer ?? throw new ArgumentNullException(nameof(serializer));
        }

        public async Task SaveAsync(SaveData saveData)
        {
            var data = _serializer.Serialize(saveData);

            var directory = Path.GetDirectoryName(_filePath);
            if (!string.IsNullOrEmpty(directory))
            {
                Directory.CreateDirectory(directory);
            }
            
            try
            {
                await File.WriteAllTextAsync(_tempFilePath, data);

                if (File.Exists(_filePath))
                {
                    File.Copy(_filePath, _backupFilePath, true);
                }

                File.Copy(_tempFilePath, _filePath, true);
                File.Delete(_tempFilePath);
            }
            catch (Exception ex)
            {
                Debug.LogError($"Failed to save data to {_filePath}: {ex.Message}");
                throw;
            }
        }

        public async Task<SaveData> LoadAsync()
        {
            var saveData = await TryLoadAsync(_filePath);
            if (saveData != null)
                return saveData;

            saveData = await TryLoadAsync(_backupFilePath);
            if (saveData != null)
            {
                Debug.LogWarning($"Save file at {_filePath} is missing or corrupted. Loaded backup instead.");
                return saveData;
            }

            Debug.LogWarning($"Save file not found at {_filePath}. Returning empty save data.");
            return null;
        }

        private async Task<SaveData> TryLoadAsync(string path)
        {
            if (!File.Exists(path))
                return null;

            try
            {
                var data = await File.ReadAllTextAsync(path);
                return _serializer.Deserialize(data);
            }
            catch (Exception ex)
            {
                Debug.LogError($"Failed to read save data from {path}: {ex.Message}");
                return null;
            }
        }

        public Task Delete()
        {
            bool deletedAny = false;
            foreach (var path in new[] { _filePath, _backupFilePath, _tempFilePath })
            {
                if (File.Exists(path))
                {
                    File.Delete(path);
                    deletedAny = true;
                }
            }

            if (!deletedAny)
            {
                Debug.LogWarning($"Save file not found at {_filePath}. Nothing to delete.");
            }
            return Task.CompletedTask;
        }
    }
}
