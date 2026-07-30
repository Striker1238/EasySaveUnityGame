using UnityEngine;

namespace EasySaveUnityGameSystem
{
    [CreateAssetMenu(fileName = "ESUGSettings", menuName = "ESUGSystem/Settings")]
    public class ESUGSystemSettings : ScriptableObject
    {
        [SerializeField, Min(1)] private int version = 1;
        [SerializeField] private string saveFileName = "GameSave.json";
        [SerializeField] private bool saveOnPause = true;
        [SerializeField] private bool saveOnQuit = true;



        public int Version => version;
        public string SaveFileName => saveFileName;
        public bool SaveOnPause => saveOnPause;
        public bool SaveOnQuit => saveOnQuit;
    }
}
