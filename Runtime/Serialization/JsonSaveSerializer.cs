using Newtonsoft.Json;

namespace EasySaveUnityGameSystem
{
    public class JsonSaveSerializer : ISaveSerializer
    {
        private static readonly JsonSerializerSettings Settings = new()
        {
            TypeNameHandling = TypeNameHandling.Auto,
            Formatting = Formatting.Indented
        };

        public string Serialize(SaveData saveData)
        {
            return JsonConvert.SerializeObject(saveData, Settings);
        }

        public SaveData Deserialize(string serializedData)
        {
            return JsonConvert.DeserializeObject<SaveData>(serializedData, Settings);
        }
    }
}
