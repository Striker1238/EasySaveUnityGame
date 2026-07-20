using System.Collections.Generic;

namespace EasySaveUnityGameSystem
{
    public class SaveData
    {
        public int Version { get; set; }
        public string Timestamp { get; set; }
        public Dictionary<string, object> Data { get; set; }
    }
}