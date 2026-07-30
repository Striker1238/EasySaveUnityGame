using UnityEngine;

namespace EasySaveUnityGameSystem
{
    public class ESUGSystemBootstrap : MonoBehaviour
    {
        [SerializeField] private ESUGSystemSettings settings;

        private static ESUGSystemBootstrap _instance;

        private void Awake()
        {
            if (_instance != null)
            {
                Destroy(gameObject);
                return;
            }
            _instance = this;
            DontDestroyOnLoad(gameObject);

            if (settings == null)
            {
                Debug.LogError("[ESUGSystemBootstrap]: settings asset is not assigned.", this);
                return;
            }

            SaveManager.Initialize(settings);
        }

        private void OnApplicationPause(bool pauseStatus)
        {
            if (pauseStatus && settings.SaveOnPause && SaveManager.IsInitialized)
            {
                _ = SaveManager.SaveAsync();
            }
        }

        private void OnApplicationQuit()
        {
            if (settings.SaveOnQuit && SaveManager.IsInitialized)
            {
                _ = SaveManager.SaveAsync();
            }
        }

        private void OnDestroy()
        {
            if (_instance == this)
            {
                _instance = null;
            }
        }
    }
}
