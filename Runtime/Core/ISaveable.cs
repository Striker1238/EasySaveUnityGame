namespace EasySaveUnityGameSystem
{
    public interface ISaveable
    {
        object CaptureState();
        void RestoreState(object state);
    }
}