# О пакете EasySaveUnityGame

EasySaveUnityGame — система сохранений для Unity: объекты сцены регистрируются в едином реестре, а сохранение/загрузка их состояния выполняется через сменные реализации хранилища (файл, PlayerPrefs) и сериализации (JSON).

# Установка

## Через Package Manager (git URL)

Window → Package Manager → `+` → **Install package from git URL...**

```
https://github.com/Striker1238/EasySaveUnityGame.git
```

## Тесты пакета

Package Manager по умолчанию скрывает тесты пакетов, установленных не как embedded (в т.ч. через git URL). Чтобы `Tests/Editor` и `Tests/Runtime` появились в Test Runner вашего проекта, добавьте пакет в `testables` в `Packages/manifest.json`:

```json
"testables": ["com.striker1238.easysaveunitygame"]
```

# Использование

## 1. Настройки

Создайте ассет настроек: **Assets → Create → SaveSystem → Settings**.

## 2. Инициализация

Повесьте `SaveSystemBootstrap` на объект в первой сцене, назначьте ему ассет настроек. Он сам инициализирует `SaveManager` и сохранит игру при сворачивании (`OnApplicationPause`) и выходе (`OnApplicationQuit`).

## 3. Сохраняемый объект

Реализуйте `ISaveable` — состояние должно быть простым сериализуемым DTO (не Unity-типами вроде `Vector3`/`Quaternion` напрямую, у них самоссылающиеся свойства вроде `normalized`, которые ломают JSON-сериализацию):

```csharp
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
        _health = s.Health;
        _level = s.Level;
        _stamina = s.Stamina;
    }
}
```

Зарегистрируйте объект и вызывайте сохранение/загрузку там, где это нужно по логике игры:

```csharp
void OnEnable()  => SaveManager.Register(this, key: "player");
void OnDisable() => SaveManager.Unregister("player");

async void Save() => await SaveManager.SaveAsync();
async void Load() => await SaveManager.LoadAsync();
```

Ключ `key` обязателен для нескольких экземпляров одного типа (два сундука, два врага) — без явного ключа регистрируется имя типа, и второй экземпляр будет отклонён с ошибкой в консоли.

# Технические детали

## Требования

- Unity 6000.x
- Newtonsoft.Json (`com.unity.nuget.newtonsoft-json`) — подключается автоматически как зависимость пакета

## Известные ограничения

- `XmlSaveSerializer` не поддерживается: `System.Xml.Serialization.XmlSerializer` не сериализует `Dictionary<string, object>`. Используйте `JsonSaveSerializer`.
- Формат сохранения версионируется (`SaveData.Version`), но автоматических миграций между версиями пока нет — при несовпадении версий загрузка либо выполняется как есть (более старая версия), либо отклоняется (более новая версия сейва, чем поддерживает игра).
- На WebGL для `FileSaveStorage` требуется синхронизация виртуальной ФС (`FS.syncfs`) — используйте `PlayerPrefsSaveStorage` вместо файлового хранилища.

## Содержимое пакета

| Папка | Описание |
|---|---|
| `Runtime/Core` | `ISaveable`, `SaveManager`, `SaveData`, `SaveSystemBootstrap` |
| `Runtime/Storage` | `ISaveStorage`, `FileSaveStorage`, `PlayerPrefsSaveStorage` |
| `Runtime/Serialization` | `ISaveSerializer`, `JsonSaveSerializer`, `XmlSaveSerializer` |
| `Runtime/Settings` | `SaveSystemSettings` |
| `Tests/Editor` | Интеграционный тест сохранения/загрузки |
