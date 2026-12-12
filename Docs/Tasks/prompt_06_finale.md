# Промпт 6 — финал с проектором

```
Задача: сцена Assets/_Project/Scenes/Finale.unity и повтор камеры 1 «после финала». Ветка: finale.

Как играется:
1. Игрок входит в светлую комнату. За «стеклом» (Art/Models/Finale/SM_FakeWindow.fbx, дочерний Screen — сюда материал с картинкой улицы: небо, деревья, свет; картинку сделай заглушкой-градиентом, если нет текстуры, путь Assets/_Project/Art/Textures/Street.png — подхвати, если появится) видна «улица». ИИ тепло: «Ты свободен. Иди.»
2. В центре комнаты триггер: двери за спиной захлопываются (Door.Close(fast)), из вентиляций (SM_GasVent.fbx, 2–3 шт.) идёт газ (ParticleSystem).
3. Картинка «улицы» мигает: на 1 с материал меняется на шум, виден луч проектора (SM_Projector.fbx на потолке: конус света + пылинки) — это не окно, а проекция.
4. ИИ: «Физика не обманывает. Обманывают только твои убеждения.» Экран уходит в размытие и темноту (вес Volume с Depth of Field/Vignette растёт со временем), управление гаснет.
5. Затемнение → загрузка Chamber01 в режиме «после финала»: статический флаг/PlayerPrefs GameState.loop = true. В Chamber01 при loop: на стене на одну зарубку больше (TallyMarks: добавь +1 штрих), первая реплика ИИ «Добро пожаловать. Начнём урок.» Через ~6 с затемнение и сцена Credits.
6. Credits.unity: чёрный экран, логотип «Laboratory Δ», прокрутка титров (команда, инструменты: Unity, Blender, Codex, Claude, ElevenLabs), в конце возврат в MainMenu (если её нет — Chamber01).

Готово, когда: финал проигрывается от входа до титров без ввода игрока после триггера, Chamber01 в режиме loop показывает +1 зарубку и другую реплику, Credits возвращает в меню, остальные камеры работают.

Общие правила (обязательно):
- Сначала прочитай Docs/CODEX_HANDOFF.md. Репозиторий: C:\Users\asana\Documents\GameJam, Unity-проект laboratory/ (Unity 6000.7, URP, новый Input System, namespace Lab).
- Начни с актуального main: git checkout main && git pull, затем создай ветку (имя указано ниже).
- Переиспользуй Scripts/Core (PlayerController с полем gravityDir, Manipulator, Grabbable, Interactable, Door, Checkpoint, KillZone, LevelExit, ScreenFader, AIVoice) и префабы Assets/_Project/Prefabs (Player, Door, AIEye). Если правишь Core, не ломай Chamber01: после изменений открой Chamber01 и проверь, что она запускается.
- Сцена — обычная сохранённая сцена (можно собрать editor-скриптом Assets/_Project/Editor/<Name>Builder.cs с меню Lab/Build <Name>, как Chamber01Builder.cs, и запустить его), НЕ генерация кодом в Awake. Стены/пол/потолок/балконы/ступени/перила/лампы — из Assets/_Project/Art/Models/Kit (сетка 2 м), материалы из Assets/_Project/Materials, свет и Global Volume как в Chamber01 (Bloom, ACES, туман, голубые светящиеся полосы).
- Не трогай FBX и .blend, не переименовывай модели. Не открывай и не сохраняй чужие сцены (кроме проверки Chamber01 на Play без сохранения).
- Проверка через unityMCP (разреши вызовы): refresh, консоль без ошибок, Play, программная проверка ключевых механик (execute_code), скриншоты не класть в Assets (используй папку Captures и удали её потом).
- В конце: добавь сцену в Build Settings в правильном порядке, закоммить всё вместе с .meta (сообщение на английском), напиши отчёт Docs/Tasks/<имя ветки>_REPORT.md (что сделано, как пройти, как проверить, известные проблемы), закоммить его, слей ветку в main (merge --no-ff) и запушь: git push origin main.
```
