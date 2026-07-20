namespace EasySaveUnityGameSystem
{
    public interface ISaveable
    {
        // Получаем снимок состояния объекта
        object CaptureState();

        // Применяем снимок состояния к объекту
        void RestoreState(object state);
    }
}