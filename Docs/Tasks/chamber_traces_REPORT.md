# Laboratory Δ · Следы предыдущих циклов

По две находки в каждой из семи сцен. Ссылки открывают контрольные кадры Unity с камерой на высоте глаз, без HUD. В таблице опущен общий префикс `inspect.` для события `Narrator.Requested`.

| Сцена | Первая находка | Вторая находка |
|---|---|---|
| 01 | [Я был тут](../Screenshots/Traces/here.png) · 01.here | [Засечки с дополнительной чертой после возврата](../Screenshots/Traces/tally.png) · 01.tally |
| 02 | [Перечёркнутая камера](../Screenshots/Traces/eye.png) · 02.eye | [Снова](../Screenshots/Traces/again.png) · 02.again |
| 03 | [Отпечатки в начале спуска](../Screenshots/Traces/frost.png) · 03.frost | [Беги](../Screenshots/Traces/flee.png) · 03.flee |
| 04 | [Сколько раз?](../Screenshots/Traces/count.png) · 04.count | [Схема цикла](../Screenshots/Traces/loop.png) · 04.loop |
| 05 | [За стеклом никого](../Screenshots/Traces/glass.png) · 05.glass | [Он видит тебя](../Screenshots/Traces/watched.png) · 05.watched |
| 06 | [Не верь ему](../Screenshots/Traces/warning.png) · 06.warning | [Это твой почерк](../Screenshots/Traces/hand.png) · 06.hand |
| Финал | [Выхода нет](../Screenshots/Traces/exit.png) · finale.exit | [До встречи](../Screenshots/Traces/until.png) · finale.until |

## Реализация

- В Unity команда `Lab/Apply inscription interactions` заново расставляет следы в семи сценах. Она требует единственной сохранённой сцены вне Play Mode. Генераторы комнат используют ту же функцию HistoryMarks.
- Вырезанные линии имитируют два прозрачных слоя с небольшим смещением. Атласы Cuts0–Cuts3 находятся в `laboratory/Assets/_Project/Art/Traces`. Следы на непрозрачном льду сделаны поверхностными отпечатками с холодным бликом, осмотр доступен до начала скольжения. Дополнительных коллайдеров нет.
- В камере 06 сигнал сканера сохранён. Обе находки доступны для осмотра после включения света. Обе финальные надписи расположены до триггера концовки.
- Используется существующая система осмотра. Первое обращение к каждому ключу вызывает событие, повторное доступно без реплики. Аудио, реплики и субтитры не добавлены.

## Проверка

- Проверены все 14 кадров и попадание Inscription.Aim из 14 точек. При двух вызовах Inspect для каждой находки получены ровно 14 разных событий. История осмотров восстановлена.
- В Play Mode на отпечатках проверены подсказка «[E] Осмотреть», прямой вызов PlayerController.Inspect, изменение угла обзора с 72° до 45,36° и подсказка выхода. Сквозную проверку физического нажатия E в фоновом окне подтвердить не удалось. Полное прохождение не проводилось.
- Windows Preview собрана с 0 ошибками. Единственное предупреждение касается предварительного расчёта коллизий у 26 мешей. Консоль Unity без ошибок. ZIP проверен по CRC, все семь файлов уровней совпали с локальной сборкой, в каждом по два ключа. Проверен краткий запуск без графики.

<details>
<summary>Промпты исходных атласов</summary>

### Cuts0.png

A transparent PNG decal atlas, square 1:1, a production asset of 4 sharply scratched Cyrillic inscriptions for a moody science fiction game. Alpha transparency is essential. Everything except the scratch lines themselves completely transparent. Four equal quadrants in an invisible 2 x 2 grid. No photographs, no plates, absolutely no background, lines of a grid, no frames, no surfaces. Consistent generous clear padding from edges of each quadrant so they can be cut separately. Each inscription is ONE horizontal line of text centered within its own quadrant, as wide as possible in that quadrant.
Art direction: these markings were gouged into hard metal by hand with the corner of a piece of steel. Raw, angular, hand-scratched Cyrillic capital letters made of several thin, tense, brittle strokes. Narrow straight hesitant strokes of varying pressure, uneven letter heights and irregular spacing, small retracing slips, thin parallel double scoring where a cut went wrong, occasional overshoots, a bit of chipped-out debris at cut intersections. A believable desperate scrawl, yet legible, matte light silvery WHITE exposed metal cuts, single color only. NO pen or marker, no brush strokes, no smooth typesetting, no cursive, no broad strokes, no orange, no red, no glow, no underlines. This is subtle, quiet, human. Think of lines scratched into a steel elevator wall. Not a horror logo.
Upper left quarter: "Я БЫЛ ТУТ" exactly, one long uneven line.
Upper right quarter: "НЕ ВЕРЬ" exactly, cramped upright individual letters, one line.
Lower left quarter: "СНОВА" exactly, with two short small groups of five thin deeply scored tally scratches below it.
Lower right quarter: "БЕГИ" exactly, a little larger, hastier and more strongly carved, one line.
Only these four Russian phrases in Cyrillic, no quotation marks. White marks over empty transparent background.

### Cuts1.png

Transparent PNG game decal atlas. Square image, FOUR isolated white scratch drawings centered inside their own equal quadrants of invisible 2x2 grid. Ample empty padding on all sides of each. Pure white artwork on transparent alpha. NO background, no panels, no grid, no letters. Top left: a hand scratched sketch of a surveillance camera, a single circular mechanical eye suspended on a little arm from ceiling with an emphatic X scratched through it. Top right: a rough hand scratched simple schematic of three tiny square chambers connected by three curved arrows forming a closed circular path. Bottom left: a single realistic faded white boot sole tread impression pointing up, narrow vertical footprint, missing tread fragments as if left in frost. Bottom right: FOUR groups of five tally marks each made of four vertical deep thin scratches crossed by a fifth diagonal, side by side. Drawings made with raw brittle angular thin white cuts, retracing, uneven and human, engraved with a nail, NOT brush or marker. White cuts ONLY, everything else fully transparent.

### Cuts2.png

A transparent PNG decal atlas, square 1:1, a production asset of 4 sharply scratched Cyrillic inscriptions for a moody science fiction game. Alpha transparency is essential. Everything except the scratch lines themselves completely transparent. Four equal quadrants in an invisible 2 x 2 grid. No photographs, no plates, absolutely no background, lines of a grid, no frames, no surfaces. Consistent generous clear padding from edges of each quadrant so they can be cut separately. Each inscription is ONE horizontal line of text centered within its own quadrant, as wide as possible in that quadrant.
Art direction: these markings were gouged into hard metal by hand with the corner of a piece of steel. Raw, angular, hand-scratched Cyrillic capital letters made of several thin, tense, brittle strokes. Narrow straight hesitant strokes of varying pressure, uneven letter heights and irregular spacing, small retracing slips, thin parallel double scoring where a cut went wrong, occasional overshoots, a bit of chipped-out debris at cut intersections. A believable desperate scrawl, yet legible, matte light silvery WHITE exposed metal cuts, single color only. NO pen or marker, no brush strokes, no smooth typesetting, no cursive, no broad strokes, no orange, no red, no glow, no underlines. This is subtle, quiet, human. Think of lines scratched into a steel elevator wall. Not a horror logo.
Upper left quarter exactly "СКОЛЬКО РАЗ?" on ONE line.
Upper right quarter exactly "ЗА СТЕКЛОМ НИКОГО" on ONE line.
Lower left quarter exactly "ОН ВИДИТ ТЕБЯ" on ONE line.
Lower right quarter exactly "НЕ ВЕРЬ ЕМУ" on ONE line.
Only those four phrases exactly. No additional marks or text.

### Cuts3.png

A transparent PNG decal atlas, square 1:1, a production asset of 4 sharply scratched Cyrillic inscriptions for a moody science fiction game. Alpha transparency is essential. Everything except the scratch lines themselves completely transparent. Four equal quadrants in an invisible 2 x 2 grid. No photographs, no plates, absolutely no background, lines of a grid, no frames, no surfaces. Consistent generous clear padding from edges of each quadrant so they can be cut separately. Each inscription is ONE horizontal line of text centered within its own quadrant, as wide as possible in that quadrant.
Art direction: these markings were gouged into hard metal by hand with the corner of a piece of steel. Raw, angular, hand-scratched Cyrillic capital letters made of several thin, tense, brittle strokes. Narrow straight hesitant strokes of varying pressure, uneven letter heights and irregular spacing, small retracing slips, thin parallel double scoring where a cut went wrong, occasional overshoots, a bit of chipped-out debris at cut intersections. A believable desperate scrawl, yet legible, matte light silvery WHITE exposed metal cuts, single color only. NO pen or marker, no brush strokes, no smooth typesetting, no cursive, no broad strokes, no orange, no red, no glow, no underlines. This is subtle, quiet, human. Think of lines scratched into a steel elevator wall. Not a horror logo.
Upper left quarter exactly "ЭТО ТВОЙ ПОЧЕРК" on ONE line.
Upper right quarter exactly "ВЫХОДА НЕТ" on ONE line.
Lower left quarter exactly "ДО ВСТРЕЧИ" on ONE line.
Lower right quarter exactly "СНОВА" on ONE line.
Only those four phrases exactly. No additional marks or text.

</details>
