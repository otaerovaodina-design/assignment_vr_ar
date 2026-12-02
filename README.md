# AR/VR Systems and Applications (4-ARV-10-826) — лабораторные, группа **Odina**

Один Unity-проект со всеми лабами: недели **1–7 и 10–12**. Листов недель 8–9 у нас не было.
Unity-проект лежит в [`XR_Lab1_Odina/`](XR_Lab1_Odina), ответы и отчёты — в [`Docs/`](Docs).

*English summary below.*

---

## Что внутри

| Неделя | Сцена (`XR_Lab1_Odina/Assets/Scenes/…`) | Отчёт |
|---|---|---|
| 1 | `Week01/Lab1_Scene` — Camera Rig + Grab Interaction (Building Blocks) | [Docs/Week01.md](Docs/Week01.md) |
| 2 | `Week02/Lab2_TransformPuzzle` — стол, опыт с reparent, ProBuilder → модель → Prefab | [Docs/Week02.md](Docs/Week02.md) |
| 3 | `Week03/Lab3_StereoLayers`, `Week03/Lab3_Vection` | [Docs/Week03.md](Docs/Week03.md) |
| 4 | `Week04/Lab4_Lifecycle`, `Week04/Lab4_Grab` | [Docs/Week04.md](Docs/Week04.md) |
| 5 | `Week05/Lab5_InteractionModalities`, `Week05/Lab5_SpatialMenu` | [Docs/Week05.md](Docs/Week05.md) |
| 6 | `Week06/Lab6_ThirdPerson`, `Week06/Lab6_VRLocomotion` | [Docs/Week06.md](Docs/Week06.md) |
| 7 | `Week07/Lab7_Tracking`, `Week07/Lab7_SpatialAnchors` (MRUK) | [Docs/Week07.md](Docs/Week07.md) |
| 10 | `Week10/Lab10_PassthroughOcclusion`, `Week10/Lab10_EnvironmentalTags` | [Docs/Week10.md](Docs/Week10.md) |
| 11 | `Week11/Lab11_Networking` (Netcode for GameObjects) | [Docs/Week11.md](Docs/Week11.md) |
| 12 | `Week12/Lab12_Playtest` (логгер, задачи, детектор затруднений) | [Docs/Week12.md](Docs/Week12.md) |

* Скрипты из лабораторных листов — в `Assets/Scripts/WeekNN/`. Код из листов оставлен как есть, задания
  «If You Finish Early» добавлены поверх. Каждое отличие от листа помечено комментарием в коде.
* CSV-шаблоны для данных лежат в корне Unity-проекта, как требуют листы: `Week3_Results.csv`, `Week5_Results.csv`,
  `Week6_Results.csv`, `Week12_SUS_Scoring.csv`.

## Как открыть на Windows (или любом другом компьютере)

1. **Unity Hub → Installs → Install Editor → Unity 6000.6.6f1.** Нужна именно эта версия (или более новая 6000.6.x).
   * На старых версиях, например 6000.0.x, проект **не откроется**: пакеты URP 17.6, XRI и Meta SDK 209 требуют 6000.6.
   * Если версии нет в списке, её можно взять в архиве на https://unity.com/releases/editor/archive.
2. При установке отметьте модули **Android Build Support** → **OpenJDK** и **Android SDK & NDK Tools**.
   Сборка под Windows (Mono) в Windows-версии Unity уже есть.
3. Скачайте проект одним из способов:
   * `git clone https://github.com/otaerovaodina-design/assignment_vr_ar.git C:\XR\assignment_vr_ar`
     (лучше короткий путь вроде `C:\XR\`: у Windows есть ограничение на длину пути);
   * или на GitHub: **Code → Download ZIP**, затем распаковать.
4. **Unity Hub → Add → Add project from disk** → папка `XR_Lab1_Odina`. Нужен интернет.
   * Первое открытие займёт 5–15 минут: Unity скачает пакеты, в том числе Meta XR SDK из `npm.developer.oculus.com`, и соберёт `Library/`.
   * При первом открытии проект **сам переключится на Android** (Meta Quest).
   * Если Unity предложит *Safe Mode*, значит пакеты не скачались. Проверьте интернет и откройте проект заново.
5. Проверка: **XR Lab Tools → Play-Mode Smoke Test**, отчёт в `Logs/XRLab_PlayModeSmoke.txt`.
   На Windows ошибок «DllNotFoundException» быть не должно. Если шлем не подключён, допустима ошибка запуска OpenXR («нет runtime»).

### Шлем на Windows

* **Самый быстрый способ — Quest Link.**
  1. Установите приложение **Meta Horizon Link** и подключите шлем кабелем или через Air Link.
  2. В приложении: *Settings → General → OpenXR Runtime* → сделайте Meta Horizon Link активным.
  3. Нажмите **Play** в Unity: сцена запустится сразу в шлеме, без сборки.
  4. Так работают и passthrough (неделя 10), и комната MRUK.
* **Сборка на шлем:** **File → Build Profiles → Android** → **Build and Run**.
  * При запуске открывается первая отмеченная сцена в списке. Оставьте галочку только у нужной.
* **Без шлема:**
  * в XRI-сценах работает XR Interaction Simulator;
  * в сценах с Meta Camera Rig — ПКМ + мышь, WASD;
  * на Windows в редакторе грузится и тестовая комната MRUK (недели 7 и 10).
* **Неделя 11:**
  1. Соберите **XR Lab Tools → Build Week 11 Desktop (Windows)** → `Builds/Week11_Windows/Lab11.exe`.
  2. Запустите его дважды.
  3. На запрос брандмауэра Windows ответьте «Разрешить».

### Меню XR Lab Tools
   * **1. Configure Project** — повторно настраивает OpenXR (Standalone + Android), фичи Meta, слои и Meta Project Setup (Fix All / Apply All).
   * **2. Build All Lab Scenes** — заново генерирует все сцены из кода. Существующие сцены будут перезаписаны!
   * **Build Week 11 Desktop (Windows / Linux)** — десктоп-сборка для теста с двумя окнами.
   * **Play-Mode Smoke Test** — по очереди запускает каждую сцену на 5 секунд и пишет все ошибки в `Logs/XRLab_PlayModeSmoke.txt`.

## Управление в редакторе (без шлема)

* Сцены с XRI-ригом (недели 4–6, 12): **XR Interaction Simulator** добавляется в Play Mode автоматически. Подсказки по клавишам показаны на экране.
* Сцены с Meta Camera Rig (недели 1, 3, 7, 10): если шлем не подключён, работает запасное управление —
  **ПКМ** + мышь для обзора, **WASD** для движения, **Q/E** вниз/вверх.
* Горячие клавиши лаб:

| Неделя | Клавиши |
|---|---|
| 3 | **F6** / кнопка **B** — включить/выключить камеры для каждого глаза |
| 5 | **F1–F4** — режим крепления меню, **F5** / кнопка **Menu** — вызвать меню |
| 6 | **WASD**, мышь, **Space**, **Left Shift** (рывок) |
| 7 | **F9** — телепорт (проверка детектора потери трекинга), **F10** — разворот на 180°, **P** / ЛКМ / правый триггер — поставить объект на поверхность |
| 11 | в каждом окне **WASD**, **Q/E**, **ПКМ** |

## Ограничения Linux (проект собирался на CachyOS)

Это свойства платформ и SDK, а не ошибки проекта:

* **Meta XR Simulator** работает только на Windows/macOS. Вместо него используются XR Interaction Simulator и запасное управление.
* У **OVRPlugin** и нативной библиотеки **MRUK** нет сборок для Linux x64:
  * в Linux-редакторе не загружается синтетическая комната MRUK (недели 7 и 10);
  * при старте Play Mode один раз появляется `DllNotFoundException` — это ожидаемо.
  * Проверять эти лабы нужно в редакторе на **Windows/macOS** или на **шлеме**.
  * Скрипт `MrukNativeGuard` отключает бесконечный спам MRUK в логе, если OVRPlugin отсутствует.
* **Экспорт в FBX** (Autodesk FBX SDK) требует `libxml2.so.2`, которой на этой системе нет. Поэтому в неделе 2 —
  запасной путь из листа: ProBuilder → модель (`.obj`) → Model Importer → Prefab.

## Что нужно сделать руками (TODO)

Всё, что требует шлема, другого человека или файлов преподавателя, помечено в отчётах как **TODO**.
Никакие «экспериментальные» данные не выдуманы. Коротко:

1. **Скрипты-проверки преподавателя** `Week1/2/3_LabChecker.cs` положить в `XR_Lab1_Odina/Assets/Editor/`,
   запустить через меню *XR Lab* и приложить отчёты `WeekN_Report_Odina_<timestamp>.txt`.
2. **Шлем:**
   * неделя 1 — Build and Run + скриншот;
   * неделя 3 — монокулярный тест, комфорт при векции, оценка расстояний;
   * неделя 4 — grab на шлеме;
   * неделя 5 — таблица модальностей, 3 режима меню;
   * неделя 6 — комфорт локомоции;
   * неделя 7 — реальная комната и якоря;
   * неделя 10 — passthrough и окклюзия.
3. **Скриншоты и GIF** положить в `Docs/img/` (имена файлов указаны в отчётах).
4. **Таблицы и рефлексии** заполнить по своим впечатлениям: подсказки и концептуальные ответы уже есть в отчётах.
5. **Неделя 11:** вручную проверить два окна (Host + Client). Автоматический тест уже прошёл, лог приведён в отчёте.
6. **Неделя 12:** плейтест с человеком из другой команды. Формы SUS и комфорта — в `Docs/Week12_SUS_and_Comfort_Form.md`.

---

## English summary

One Unity 6 (6000.6.6f1, URP) project, `XR_Lab1_Odina`, contains every lab from weeks 1–7 and 10–12 of module
4-ARV-10-826, built for Meta Quest:

* **XR stack:** OpenXR + Meta XR Core / Interaction / MRUK SDK 209, XR Interaction Toolkit 3.6.1.
* **Other packages:** Netcode for GameObjects 2.13.3, ProBuilder.

The scenes are generated reproducibly by editor scripts in `Assets/Editor/XRLabTools/` (menu **XR Lab Tools**).
Lab-sheet code is kept verbatim in `Assets/Scripts/WeekNN/`, with the "If You Finish Early" extensions added.

Per-week write-ups with answers to the conceptual questions are in [`Docs/`](Docs). Anything that needs a headset, a
human tester or the instructor's checker scripts is marked **TODO**; no experimental data has been made up.

Platform limitations on Linux:

* There is no Meta XR Simulator.
* OVRPlugin and the MRUK native library ship no Linux build, so the MRUK sample rooms only load on Windows/macOS or on the Quest.
* FBX export is unavailable, so the Week 2 ProBuilder fallback was used.
