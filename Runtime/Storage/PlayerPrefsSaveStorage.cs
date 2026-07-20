using System;
using System.Threading.Tasks;
using UnityEngine;

namespace EasySaveUnityGameSystem
{
    public class PlayerPrefsSaveStorage : ISaveStorage
    {
        private readonly string _key;
        private readonly ISaveSerializer _serializer;

        public PlayerPrefsSaveStorage(ISaveSerializer serializer, string key = "GameSave")
        {
            if (string.IsNullOrEmpty(key))
                throw new ArgumentException("Key must not be empty.", nameof(key));

            _key = key;
            _serializer = serializer ?? throw new ArgumentNullException(nameof(serializer));
        }

        public Task SaveAsync(SaveData saveData)
        {
            var data = _serializer.Serialize(saveData);
            PlayerPrefs.SetString(_key, data);
            PlayerPrefs.Save();
            return Task.CompletedTask;
        }

        public Task<SaveData> LoadAsync()
        {
            if (!PlayerPrefs.HasKey(_key))
                return null;

            var data = PlayerPrefs.GetString(_key);
            var saveData = _serializer.Deserialize(data);
            return Task.FromResult(saveData);
        }

        public Task Delete()
        {
            if (PlayerPrefs.HasKey(_key))
            {
                PlayerPrefs.DeleteKey(_key);
                PlayerPrefs.Save();
            }
            return Task.CompletedTask;
        }
    }
}