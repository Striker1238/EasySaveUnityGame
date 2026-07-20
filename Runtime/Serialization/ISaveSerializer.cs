namespace EasySaveUnityGameSystem
{
    public interface ISaveSerializer
    {
        string Serialize(SaveData saveData);
        SaveData Deserialize(string serializedData);
    }
}