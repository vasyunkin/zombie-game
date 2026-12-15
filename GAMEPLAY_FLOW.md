# Как работает zombie-game

Короткая цепочка для объяснения: кнопка «Играть» загружает сцену `Game`. Контроллер матча накапливает время и запускает спавнер, физика перемещает персонажей, огнемёт проверяет попадания, а HUD обновляется по событиям.

## 1. Пользователь нажимает «Играть»

| Файл и функция | Что происходит |
| --- | --- |
| [MainMenu.unity](Assets/Scenes/MainMenu.unity), кнопка «Играть» | В сцене у кнопки настроен вызов `MainMenuActions.StartMatch()` через `Button.onClick`. |
| [MainMenuActions.cs](Assets/Scripts/Core/MainMenuActions.cs), `StartMatch()` | Возвращает обычную скорость времени (`Time.timeScale = 1`) и вызывает `SceneManager.LoadScene("Game")`. Unity загружает [сцену Game](Assets/Scenes/Game.unity) с ареной, игроком и HUD. |
| [MatchController.cs](Assets/Scripts/Core/MatchController.cs), `Awake()` и `OnEnable()` | Создаёт объект для работы с рекордами и подписывается на события `HitByEnemy` и `EnemyKilled`. Новый контроллер начинает в `Playing`, первом значении перечисления `MatchState`. Новый объект `MatchStats` уже содержит нули. |
| [PlayerMovement.cs](Assets/Scripts/Gameplay/PlayerMovement.cs), `Awake()` | Получает физическое тело и коллайдер игрока, ставит тело в центр арены. |
| [MatchView.cs](Assets/Scripts/UI/MatchView.cs), `OnEnable()` и `ShowState()` | Подписывает интерфейс на события контроллера, сразу выводит `00:00` и `0`, показывает игровой прицел и скрывает системный курсор. |

Время и убийства во время матча хранятся в памяти. Запись результата на диск происходит при завершении матча.

- **Время.** `MatchController.Update()` в состоянии `Playing` на каждом кадре передаёт `Time.deltaTime` в [`MatchStats.Advance()`](Assets/Scripts/Core/MatchStats.cs). Когда меняется целая секунда, контроллер отправляет `TimeChanged`, а `MatchView.ShowTime()` обновляет HUD в формате `мм:сс`. То же накопленное время контроллер передаёт спавнеру.
- **Убийства.** При гибели заражённого огнемёт отправляет событие `EnemyKilled`. `MatchController.CountKill()` вызывает `MatchStats.AddKill()` и отправляет `KillsChanged`. `MatchView.ShowKills()` выводит новое число.

## 2. Как появляются заражённые

1. [`EnemySpawner.Tick()`](Assets/Scripts/Gameplay/EnemySpawner.cs) вызывается из `MatchController.Update()` только во время активной игры. Он сравнивает время матча со временем предыдущей попытки спавна.
2. `EnemySpawner.DifficultyAt()` повышает уровень сложности с 1:00 каждые 30 секунд до уровня 7 в 4:00. `EnemySpawner.IntervalAt()` вычитает по 0,175 с за уровень из начальных 1,3 с и ограничивает интервал снизу значением 0,5 с. При текущей настройке интервал достигает минимума уже на 3:00.
3. Когда интервал прошёл, `Tick()` отмечает время попытки и с вероятностью 80% выбирает случайный угол. Центр врага размещается на расстоянии «радиус арены минус радиус врага» от центра арены. `Physics2D.OverlapCircle()` проверяет, свободно ли место. При неудачной попытке спавнер ждёт следующего интервала.
4. [`EnemyFactory.Create()`](Assets/Scripts/Gameplay/EnemyFactory.cs) создаёт экземпляр [Enemy.prefab](Assets/Prefabs/Enemy.prefab) и вызывает [`Enemy.Initialize()`](Assets/Scripts/Gameplay/Enemy.cs). Эта функция передаёт врагу ссылку на игрока и арену, задаёт скорость и создаёт запас здоровья.

## 3. Как движутся игрок и заражённые

| Файл и функция | Что происходит |
| --- | --- |
| [PlayerMovement.cs](Assets/Scripts/Gameplay/PlayerMovement.cs), `FixedUpdate()` | Считывает WASD, нормализует направление, чтобы диагональ не ускоряла движение, и рассчитывает шаг через скорость игрока и `Time.fixedDeltaTime`. Передаёт допустимую позицию в `Rigidbody2D.MovePosition()`. |
| [Enemy.cs](Assets/Scripts/Gameplay/Enemy.cs), `FixedUpdate()` | На каждом физическом шаге строит направление к текущей позиции игрока и задаёт скорость телу врага через `Rigidbody2D.linearVelocity`. |
| [Arena.cs](Assets/Scripts/Gameplay/Arena.cs), `Constrain()` | Ограничивает позицию центра тела радиусом арены за вычетом радиуса его коллайдера. Ограничение используют и игрок, и враги. |
| [PlayerMovement.cs](Assets/Scripts/Gameplay/PlayerMovement.cs), `OnCollisionEnter2D()` | При контакте с живым врагом отправляет событие `HitByEnemy`, которое обрабатывает контроллер матча. |

## 4. Как работает огнемёт

Параметры берутся из [GameConfig.asset](Assets/Config/GameConfig.asset). Текущая дальность — **4 игровые единицы**, полный угол факела — **65°**, урон — **1 HP** с интервалом **0,3 с на одного врага**. У нового заражённого **3 HP**.

1. [`Flamethrower.Update()`](Assets/Scripts/Gameplay/Flamethrower.cs) проверяет удержание левой кнопки мыши. Метод камеры `ScreenToWorldPoint()` переводит положение мыши в координаты мира. Направление огня идёт от позиции игрока к этой точке.
2. Поиск кандидатов идёт через `Physics2D.OverlapCircle()`. Радиус поиска и максимальная дальность огня равны 4. Затем код проверяет расстояние до центра каждого врага и угол между направлением огня и направлением на врага. Для попадания центр должен быть в пределах 4 единиц и не дальше 32,5° от оси огня. Так из круга получается сектор. Проверяются все враги в секторе.
3. [`Enemy.TryHit()`](Assets/Scripts/Gameplay/Enemy.cs) передаёт урон в [`EnemyHealth.TryHit()`](Assets/Scripts/Gameplay/EnemyHealth.cs). У каждого заражённого есть своё время следующего допустимого попадания. При принятом попадании здоровье уменьшается, а следующая проверка на урон для этой цели становится доступна через 0,3 с игрового времени.
4. Если враг выжил, `Enemy.TryHit()` меняет оттенок спрайта, а `Enemy.Update()` возвращает исходный цвет. При гибели `TryHit()` отключает коллайдер и физику и удаляет объект. Огнемёт показывает эффект гибели и отправляет `EnemyKilled`.
5. `Flamethrower.EmitFlame()` рисует частицы в том же секторе. Попадания рассчитываются по расстоянию и углу до вызова этой функции. [`CombatFeedback.ShowDamage()` и `ShowDeath()`](Assets/Scripts/Gameplay/CombatFeedback.cs) создают всплывающий урон и эффект гибели.

## 5. Пауза, поражение и возврат в меню

| Сценарий | Функции и результат |
| --- | --- |
| Нажатие Esc | [`MatchController.Update()`](Assets/Scripts/Core/MatchController.cs) вызывает `TogglePause()`. `ChangeState()` меняет `Playing` на `Paused` или обратно. На паузе скорость времени становится нулевой, движение и оружие отключаются, время и спавн перестают обновляться. |
| Кнопка «Продолжить» | `MatchController.ContinueFromUi()` включает `Playing`. Перед этим `Flamethrower.SuppressUntilRelease()` защищает от выстрела при нажатии кнопки мышью. |
| Столкновение с живым врагом | `MatchController.Lose()` получает `HitByEnemy`, включает `GameOver` и вызывает `SaveResult()`. [`MatchView.ShowState()`](Assets/Scripts/UI/MatchView.cs) показывает окно поражения и итоговые счётчики. Оно же переключает игровой и системный курсоры при изменении состояния. |
| Кнопки «Начальный экран» и «Играть заново» | `MatchController.ReturnToMenu()` сохраняет результат и загружает `MainMenu`. Флаг `saved` в `SaveResult()` предотвращает повторную запись после поражения. `Restart()` загружает `Game` заново и создаёт новый матч с нулевыми счётчиками. |

[`RecordStorage.Add()`](Assets/Scripts/Persistence/RecordStorage.cs) добавляет результат, а `Rank()` сортирует записи по времени жизни, затем по числу убийств, и оставляет три лучших. Таблица сохраняется в `Application.persistentDataPath/records.json`. При открытии меню [`MenuRecords.OnEnable()`](Assets/Scripts/UI/MenuRecords.cs) вызывает `RecordStorage.Load()` и выводит записи.
