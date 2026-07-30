# EasySaveUnityGame

Пакет сохранений для Unity. Избавляет от ручного кода сериализации: объект реализует `ISaveable`, регистрируется в `SaveManager`, а дальше система сама собирает состояние всех зарегистрированных объектов в один сейв и восстанавливает его при загрузке.

Что позволяет сделать:

- Сохранять и загружать состояние игры одним вызовом — `SaveManager.SaveAsync()` / `LoadAsync()`.
- Хранить сейв в файле (`FileSaveStorage` — атомарная запись и откат на резервную копию) или в `PlayerPrefs` (`PlayerPrefsSaveStorage`, в том числе для WebGL).
- Менять формат сериализации; по умолчанию JSON (`JsonSaveSerializer` на Newtonsoft.Json).
- Задавать версию формата, имя файла и правила автосохранения через ScriptableObject `ESUGSystemSettings`.
- Автосохраняться при уходе игры в фон и при выходе — компонент `ESUGSystemBootstrap`.
- Подписываться на события сохранения, загрузки и их ошибок.

## Установка

Window → Package Manager → `+` → **Install package from git URL...**

```
https://github.com/Striker1238/EasySaveUnityGame.git
```

Требуется Unity 6000.x. Зависимость Newtonsoft.Json (`com.unity.nuget.newtonsoft-json`) подтягивается автоматически.

Чтобы тесты пакета были видны в Test Runner проекта, добавьте в `Packages/manifest.json`:

```json
"testables": ["com.striker1238.easysaveunitygame"]
```

## Документация

```
.
├── README.md                    — этот файл: обзор и установка
├── Documentation/
│   └── EasySaveUnityGame.md     — руководство: настройки, инициализация, пример ISaveable,
│                                  требования, известные ограничения
├── CHANGELOG.md                 — история версий
├── LICENSE.md                   — лицензия MIT
└── Third Party Notices.md       — сторонние компоненты и их лицензии
```

Начните с [Documentation/EasySaveUnityGame.md](Documentation/EasySaveUnityGame.md) — там пример сохраняемого класса и разбор ограничений.
