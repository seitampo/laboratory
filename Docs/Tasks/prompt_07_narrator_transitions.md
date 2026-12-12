# ОТЛОЖЕНО — пока не запускать (звук и реплики добавим позже; переходы между камерами уже в промпте 0b)

# Промпт 7 — голос/субтитры ИИ и переходы между камерами

```
Задача: единая система реплик ИИ, субтитров и переходов между камерами. Ветка: narrator-transitions.

1. VoiceLine (ScriptableObject): id, AudioClip (может быть null), текст субтитра, длительность (если клипа нет — по длине текста, ~14 символов/с, минимум 2 с). VoiceLibrary (ScriptableObject) со списком; создай Assets/_Project/Data/VoiceLibrary.asset и заполни все реплики, которые уже есть в коде камер (найди вызовы AIVoice.Say), id в формате vo_c1_enter, vo_c1_hint, vo_c2_enter и т.д.
   Аудиофайлы будут лежать в Assets/_Project/Audio/Voice/<id>.wav|mp3 — сделай editor-кнопку Lab/Link Voice Clips, которая сама привязывает найденные файлы к репликам по имени.
2. Narrator (на «глазе» ИИ или синглтон): очередь реплик, чтобы не накладывались; приоритет (важные прерывают подсказки); AudioSource 3D на глазе ИИ, если он есть в сцене, иначе 2D; AudioMixer Assets/_Project/Audio/Main.mixer с группами Music, SFX, Voice (на Voice: лёгкий Distortion, High-pass ~250 Гц, короткое Echo — «роботский» голос).
   Перепиши AIVoice так, чтобы старые вызовы Say(id, text) работали через Narrator (обратная совместимость).
3. Субтитры: uGUI внизу экрана, полупрозрачная плашка, плавное появление; можно выключить в настройках (PlayerPrefs subtitles).
4. Заставка камеры при входе: «КАМЕРА 01 · МАССА», «02 · ПРИТЯЖЕНИЕ», «03 · ТРЕНИЕ», «04 · ИМПУЛЬС», «05 · СВЕТ», «06 · ЭХО», «07 · ЭКЗАМЕН» — крупно по центру, 2 с, fade.
5. LevelLoader: LoadNext() по порядку Build Settings (MainMenu, Chamber01…06, Chamber07 если есть, Finale, Credits), затемнение ScreenFader, сохранение PlayerPrefs lastChamber. LevelExit в каждой камере используй его. Пропуск Chamber07, если её нет.
6. Отладка: F5 — перезапустить текущую камеру, F6 — следующая камера (только в Editor и Development Build).

Готово, когда: все существующие реплики идут через Narrator с субтитрами, есть VoiceLibrary с id, переходы работают по цепочке всех существующих камер с заставками, Chamber01 и остальные камеры запускаются без ошибок.

Общие правила (обязательно):
- Сначала прочитай Docs/CODEX_HANDOFF.md. Репозиторий: C:\Users\asana\Documents\GameJam, Unity-проект laboratory/ (Unity 6000.7, URP, новый Input System, namespace Lab).
- Начни с актуального main: git checkout main && git pull, затем создай ветку (имя указано в начале задачи).
- Переиспользуй Scripts/Core (PlayerController с полем gravityDir, Manipulator, Grabbable, Interactable, Door, Checkpoint, KillZone, LevelExit, ScreenFader, AIVoice) и префабы Assets/_Project/Prefabs (Player, Door, AIEye). Если правишь Core, не ломай Chamber01: после изменений открой Chamber01 и проверь, что она запускается.
- Сцена — обычная сохранённая сцена (можно собрать editor-скриптом Assets/_Project/Editor/<Name>Builder.cs с меню Lab/Build <Name>, как Chamber01Builder.cs, и запустить его), НЕ генерация кодом в Awake. Стены/пол/потолок/балконы/ступени/перила/лампы — из Assets/_Project/Art/Models/Kit (сетка 2 м), материалы из Assets/_Project/Materials, свет и Global Volume как в Chamber01 (Bloom, ACES, туман, голубые светящиеся полосы).
- Не трогай FBX и .blend, не переименовывай модели. Не открывай и не сохраняй чужие сцены (кроме проверки Chamber01 на Play без сохранения).
- Проверка через unityMCP (разреши вызовы): refresh, консоль без ошибок, Play, программная проверка ключевых механик (execute_code), скриншоты не класть в Assets (используй папку Captures и удали её потом).
- В конце: добавь сцену в Build Settings в правильном порядке, закоммить всё вместе с .meta (сообщение на английском), напиши отчёт Docs/Tasks/<имя ветки>_REPORT.md (что сделано, как пройти, как проверить, известные проблемы), закоммить его, слей ветку в main (merge --no-ff) и запушь: git push origin main.
```
