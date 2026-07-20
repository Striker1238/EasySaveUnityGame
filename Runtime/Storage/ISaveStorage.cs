using System.Threading.Tasks;

namespace EasySaveUnityGameSystem
{
    public interface ISaveStorage
    {
        Task SaveAsync(SaveData saveData);
        Task<SaveData> LoadAsync();
        Task Delete();
    }
}