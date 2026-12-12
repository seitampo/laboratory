# Промпт 8 — главное меню и сборка Windows

```
Задача: главное меню, настройки, пауза и сборка Windows. Ветка: menu-build.

1. Сцена Assets/_Project/Scenes/MainMenu.unity (index 0 в Build Settings): фон — вид на лабораторию (можно загрузить Chamber01 как фон или собрать маленький кусок из Kit) с медленно летящей камерой; логотип «Laboratory Δ» (если есть Assets/_Project/Art/UI/Logo.png — используй, иначе TMP-текст). Кнопки: Начать (Chamber01, сброс прогресса), Продолжить (PlayerPrefs lastChamber; неактивна, если нет), Выбор камеры (список камер из Build Settings; открыты пройденные + следующая, в Editor/Development все), Настройки, Выход. В паузе добавь «Пропустить камеру» (LevelLoader.LoadNext()).
2. Настройки (общая панель, доступна из меню и паузы): громкость Music/SFX/Voice (пустой AudioMixer Assets/_Project/Audio/Main.mixer с группами Music, SFX, Voice — звуков пока нет), чувствительность мыши (PlayerController.sensitivity), полноэкранный режим, разрешение. Всё сохраняется в PlayerPrefs и применяется при запуске.
3. Пауза по Esc (замени OnGUI в PlayerController на uGUI): Продолжить, Начать камеру заново, Настройки, В меню. Курсор освобождается.
4. Единый стиль UI из промпта 0b: шрифты Exo 2 и JetBrains Mono (TMP), палитра LabPalette, графитовые плашки с тонкой голубой рамкой, сдержанная анимация наведения. Прицел — из HUD.prefab.
5. Сборка: Player Settings — Company «NIS GameJam», Product «Laboratory Δ», иконка (если есть Logo.png), Default Fullscreen, 1920×1080, Color Space Linear, IL2CPP или Mono (что собирается без ошибок). Сделай editor-меню Lab/Build Windows, которое собирает в C:\Users\asana\Documents\GameJam\Builds\LaboratoryDelta\LaboratoryDelta.exe и затем пакует папку в Builds\LaboratoryDelta_Windows.zip. Папку Builds добавь в .gitignore.
6. Запусти сборку, убедись, что она завершилась без ошибок, и что в сборке есть все сцены по порядку.

Готово, когда: меню работает (Начать/Продолжить/Настройки/Выход), настройки сохраняются, пауза на uGUI, Windows-сборка и ZIP создаются меню Lab/Build Windows без ошибок. В отчёте укажи размер ZIP и что проверено.

Общие правила (обязательно):
- Сначала прочитай Docs/CODEX_HANDOFF.md. Репозиторий: C:\Users\asana\Documents\GameJam, Unity-проект laboratory/ (Unity 6000.7, URP, новый Input System, namespace Lab).
- Начни с актуального main: git checkout main && git pull, затем создай ветку (имя указано в начале задачи).
- Переиспользуй Scripts/Core (PlayerController с полем gravityDir, Manipulator, Grabbable, Interactable, Door, Checkpoint, KillZone, LevelExit, ScreenFader, AIVoice) и префабы Assets/_Project/Prefabs (Player, Door, AIEye). Если правишь Core, не ломай Chamber01: после изменений открой Chamber01 и проверь, что она запускается.
- Сцена — обычная сохранённая сцена (можно собрать editor-скриптом Assets/_Project/Editor/<Name>Builder.cs с меню Lab/Build <Name>, как Chamber01Builder.cs, и запустить его), НЕ генерация кодом в Awake. Стены/пол/потолок/балконы/ступени/перила/лампы — из Assets/_Project/Art/Models/Kit (сетка 2 м), материалы из Assets/_Project/Materials, свет и Global Volume как в Chamber01 (Bloom, ACES, туман, голубые светящиеся полосы).
- Не трогай FBX и .blend, не переименовывай модели. Не открывай и не сохраняй чужие сцены (кроме проверки Chamber01 на Play без сохранения).
- Проверка через unityMCP (разреши вызовы): refresh, консоль без ошибок, Play, программная проверка ключевых механик (execute_code), скриншоты не класть в Assets (используй папку Captures и удали её потом).
- В конце: добавь сцену в Build Settings в правильном порядке, закоммить всё вместе с .meta (сообщение на английском), напиши отчёт Docs/Tasks/<имя ветки>_REPORT.md (что сделано, как пройти, как проверить, известные проблемы), закоммить его, слей ветку в main (merge --no-ff) и запушь: git push origin main.
```
