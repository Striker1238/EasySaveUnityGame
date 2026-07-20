# EasySaveUnityGame

Система сохранений для Unity: регистрируете объект в `SaveManager`, а он сам собирает и восстанавливает состояние через сменные хранилище/сериализатор.

## Установка

Window → Package Manager → `+` → **Install package from git URL...**

```
https://github.com/Striker1238/EasySaveUnityGame.git
```

Чтобы тесты пакета были видны в Test Runner вашего проекта, добавьте в `Packages/manifest.json`:

```json
"testables": ["com.striker1238.easysaveunitygame"]
```

Подробности — в [Documentation/EasySaveUnityGame.md](Documentation/EasySaveUnityGame.md).

## Использование

Для сохранения настроек в вашем классе нужно создать структуру/класс с сохраняемыми данными, например: 
public class Character : MonoBehaviour, ISaveable
{
    private int _health;
    private int _level;
    private float _stamina;

    [Serializable]
    private struct State { public int Health; public int Level; public float Stamina; }

    public object CaptureState() => new State { Health = _health, Level = _level, Stamina = _stamina };

    public void RestoreState(object state)
    {
        var s = (State)state;
        _health = s.Health; _level = s.Level; _stamina = s.Stamina;
    }
}

В данном примере у персонажа будет сохранены поля _health, _level, _stamina, что видно в структуре State
[Serializable]
private struct State { public int Health; public int Level; public float Stamina; }
Обратите внимание на использование [Serializeble], поскольку данная обертка нужна для сериализации структуры/класса.
Далее в методе CapturaState, который возвращает сохраняемый объект, создается состояние new State {...}