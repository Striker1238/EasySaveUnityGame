using System;
using System.IO;
using System.Threading.Tasks;
using NUnit.Framework;
using UnityEngine;

namespace EasySaveUnityGameSystem.Tests
{
    public class SaveLoadRoundTripTests
    {
        private string _savePath;
        private SaveSystemSettings _settings;

        [Serializable]
        public class PlayerState
        {
            public string Name;
            public int Level;
            public float Health;
        }

        public class FakePlayer : ISaveable
        {
            public string Name;
            public int Level;
            public float Health;

            public object CaptureState() => new PlayerState
            {
                Name = Name,
                Level = Level,
                Health = Health
            };

            public void RestoreState(object state)
            {
                var s = (PlayerState)state;
                Name = s.Name;
                Level = s.Level;
                Health = s.Health;
            }
        }

        [SetUp]
        public void SetUp()
        {
            SaveManager.ResetRegistry();

            _savePath = Path.Combine(Application.temporaryCachePath, $"TestSave_{Guid.NewGuid():N}.json");
            _settings = ScriptableObject.CreateInstance<SaveSystemSettings>();

            SaveManager.Initialize(_settings, new FileSaveStorage(_savePath, new JsonSaveSerializer()));
        }

        [TearDown]
        public void TearDown()
        {
            foreach (var path in new[] { _savePath, _savePath + ".bak", _savePath + ".tmp" })
            {
                if (File.Exists(path))
                    File.Delete(path);
            }

            if (_settings != null)
                ScriptableObject.DestroyImmediate(_settings);

            SaveManager.ResetRegistry();
        }

        [Test]
        public async Task SaveThenLoad_RestoresCapturedState()
        {
            var original = new FakePlayer { Name = "Hero", Level = 42, Health = 73.5f };
            SaveManager.Register(original, "player");

            await SaveManager.SaveAsync();

            Assert.IsTrue(File.Exists(_savePath), "Save file was not created on disk.");
            StringAssert.Contains("Hero", File.ReadAllText(_savePath),
                "Captured state did not reach the save file.");

            // Полный ресет — имитируем перезапуск игры: новый реестр, новый storage, новый экземпляр объекта с дефолтным состоянием.
            SaveManager.ResetRegistry();
            SaveManager.Initialize(_settings, new FileSaveStorage(_savePath, new JsonSaveSerializer()));

            var restored = new FakePlayer { Name = "Nobody", Level = 0, Health = 0f };
            SaveManager.Register(restored, "player");

            await SaveManager.LoadAsync();

            Assert.AreEqual(original.Name, restored.Name, "Name was not restored.");
            Assert.AreEqual(original.Level, restored.Level, "Level was not restored.");
            Assert.AreEqual(original.Health, restored.Health, "Health was not restored.");
        }
    }
}
