using System.IO;

namespace EasySaveUnityGameSystem
{
    public class XmlSaveSerializer : ISaveSerializer
    {
        public string Serialize(SaveData saveData)
        {
            var xmlSerializer = new System.Xml.Serialization.XmlSerializer(typeof(SaveData));
            using (var stringWriter = new StringWriter())
            {
                xmlSerializer.Serialize(stringWriter, saveData);
                return stringWriter.ToString();
            }
        }

        public SaveData Deserialize(string serializedData)
        {
            var xmlSerializer = new System.Xml.Serialization.XmlSerializer(typeof(SaveData));
            using (var stringReader = new StringReader(serializedData))
            {
                return (SaveData)xmlSerializer.Deserialize(stringReader);
            }
        }
    }
}