# Changelog
All notable changes to this package will be documented in this file.

The format is based on [Keep a Changelog](http://keepachangelog.com/en/1.0.0/)
and this project adheres to [Semantic Versioning](http://semver.org/spec/v2.0.0.html).

## [0.1.0] - 2026-07-20

### Added
- `ISaveable` — контракт `CaptureState()` / `RestoreState(object)` для сохраняемых объектов.
- `SaveManager` — статический реестр сохраняемых объектов, асинхронные `SaveAsync`/`LoadAsync`/`DeleteAsync`, события `OnRegistered`/`OnUnregistered`/`OnSaveCompleted`/`OnLoadCompleted`/`OnSaveFailed`/`OnLoadFailed`, проверка версии сейва при загрузке.
- `SaveSystemSettings` — ScriptableObject с настройками (версия формата, имя файла сохранения, автосохранение на паузе/выходе).
- `SaveSystemBootstrap` — компонент для инициализации `SaveManager` и автосохранения в `OnApplicationPause`/`OnApplicationQuit`.
- `FileSaveStorage` — хранение в файле с атомарной записью (temp-файл + подмена) и откатом на резервную копию при повреждении основного файла.
- `PlayerPrefsSaveStorage` — хранение в `PlayerPrefs` (в т.ч. для WebGL).
- `JsonSaveSerializer` — сериализация через Newtonsoft.Json.
- Интеграционный тест `SaveLoadRoundTripTests` (сохранение → загрузка → сравнение состояния).

### Known limitations
- `XmlSaveSerializer` пока не работает: `System.Xml.Serialization.XmlSerializer` не умеет сериализовать `Dictionary<string, object>`, из которого состоит `SaveData.Data`. Не использовать до переработки.
