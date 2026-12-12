# Промпт 0 — починить поворот мыши и слить переделку камеры 1

```
Ты работаешь в репозитории C:\Users\asana\Documents\GameJam (Unity-проект в папке laboratory/, Unity 6000.7, URP, новый Input System). Сначала прочитай Docs/CODEX_HANDOFF.md: там структура проекта, правила и сценарий игры.

Текущая ветка: codex/chamber01-rework. В ней лежат НЕЗАКОММИЧЕННЫЕ изменения переделки камеры 1 (задание Docs/Tasks/codex_task_02_chamber01_rework.md). Они рабочие, не откатывай их.

Баг: в Play mode в сцене Assets/_Project/Scenes/Chamber01.unity мышь крутит камеру только вверх-вниз, а влево-вправо игрок не поворачивается.
Файл: laboratory/Assets/_Project/Scripts/Core/PlayerController.cs. Сейчас yaw делается через transform.Rotate(0, look.x, 0) в Update, при этом на игроке Rigidbody (freezeRotation, interpolation = Interpolate) и в FixedUpdate задаётся linearVelocity. Вероятная причина: физика/интерполяция перезаписывает поворот transform. Почини надёжно, например: копи yaw в поле (float yaw) в Update и применяй через body.MoveRotation(Quaternion.Euler(0, yaw, 0)) в FixedUpdate, а камеру-ребёнка поворачивай по pitch. Учти, что поле gravityDir позже будет меняться (камера 2): поворот должен считаться относительно up = -gravityDir (используй Quaternion.LookRotation(forwardOnPlane, up)). Respawn() должен сбрасывать yaw по сохранённому повороту.
Также проверь, что направление ходьбы (transform.forward/right) соответствует повороту.

Проверка (через unityMCP, разреши вызовы): обнови ассеты, прочитай консоль (0 ошибок), запусти Play, программно подай yaw (или вызови метод поворота) и убедись, что transform.rotation игрока меняется по Y и что ходьба идёт в сторону взгляда. Скриншоты не сохраняй в Assets.

Готово, когда:
- поворот мыши работает по обеим осям, ошибок в консоли нет;
- изменения закоммичены в codex/chamber01-rework (включая все .meta, сцену, префабы, материалы, Editor/Chamber01Builder.cs), сообщение коммита на английском;
- ветка слита в main (git checkout main, git merge --no-ff codex/chamber01-rework) и запушена: git push origin main;
- написан отчёт Docs/Tasks/codex_task_02_REPORT.md: что сделано в переделке камеры 1 и в этом фиксе, как проверить, известные проблемы. Его тоже закоммить и запушить.
```
