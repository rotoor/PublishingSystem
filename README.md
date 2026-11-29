# PublishingSystem — інформаційна система видавництва

Навчальний проєкт із дисципліни **«Проєктування та розробка інформаційних систем»**. Настільна програма для обліку книг, авторів, жанрів, замовників, друкарень, замовлень, друкарських тиражів і складських залишків.

## Технології

- **C# / .NET 8**, Windows Forms;
- **MySQL 8.0**, бібліотека **MySql.Data 9.5.0**;
- **Visual Studio** (для роботи з вихідним кодом);
- файли **Word (.docx)** та **Excel (.xlsx)** для формування звітів; Microsoft Office не потрібен для створення файлів.

## Вимоги

- Windows 10/11;
- встановлений **MySQL Server 8.0** (за замовчуванням `localhost:3306`);
- **.NET 8 SDK** для збирання проєкту (або Visual Studio з компонентом «Розробка класичних програм .NET»);
- **.NET 8 Desktop Runtime** для запуску вже зібраної версії без SDK;
- MySQL-користувач із правами адміністратора для одноразового створення бази та облікових записів.

**DBeaver — необов'язковий:** він може використовуватися для імпорту SQL та перегляду таблиць.

## Структура репозиторію

```text
PublishingSystem.slnx                   — рішення Visual Studio
PublishingSystem/
  PublishingSystem.csproj               — проєкт .NET 8
  Program.cs                            — точка входу
  Database.cs                           — підключення до MySQL та авторизація
  BooksForm.cs, OrdersForm.cs, ...      — форми застосунку
  WarehouseService.cs                   — складський облік і резервування
  OfficeReports.cs                      — формування звітів
  Resources/                            — зображення та іконки
  rep_copy/                             — шаблони Word і Excel
 database/
  publishing_radchuk.sql                — структура та демонстраційні дані БД
```

> **Увага:** файл `database/publishing_radchuk.sql` потрібно додати до Git окремо. У початковому `.gitignore` є правило `*.sql`, тому стандартний `git add .` його пропускає. Див. розділ «Додавання бази до Git» нижче.

## 1. Отримання проєкту

Завантажте репозиторій через **Code → Download ZIP** на GitHub або клонуйте його командою `git clone` і відкрийте отриману папку.

## 2. Відновлення бази даних

База даних має назву **`publishing_radchuk`**. SQL-дамп містить таблиці, подання `vw_bookstock` і демонстраційні записи.

Відкрийте **Командний рядок Windows (`cmd.exe`)** та підключіться до MySQL під адміністратором:

```bat
mysql -u root -p
```

Введіть пароль адміністратора MySQL і виконайте:

```sql
CREATE DATABASE IF NOT EXISTS publishing_radchuk
  CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci;
EXIT;
```

Поверніться до **кореневої папки репозиторію**, де міститься `PublishingSystem.slnx`. Виконайте в `cmd.exe`:

```bat
mysql -u root -p --default-character-set=utf8mb4 publishing_radchuk < database\publishing_radchuk.sql
```

Ця команда використовує синтаксис **`cmd.exe`**. Якщо `mysql` не знайдено, запустіть `mysql.exe` з папки `bin` вашої інсталяції MySQL або додайте цю папку до змінної середовища `PATH`.

Альтернатива — відкрити SQL-дамп у DBeaver, вибрати базу `publishing_radchuk` і **виконати весь SQL-скрипт**, а не лише поточну команду.

**Примітка:** подання `vw_bookstock` у наданому дампі має `DEFINER=root@localhost`. Для звичайної локальної інсталяції, де є обліковий запис `root@localhost`, імпортуйте дамп саме адміністратором MySQL. Якщо сервер використовує інший обліковий запис адміністратора, може знадобитися скоригувати `DEFINER` у дампі перед імпортом.

## 3. Створення користувачів програми

**Програма не використовує `root` для входу.** У `Database.cs` дозволено тільки два імені користувачів: `publisher_admin` та `publisher_viewer`.

Підключіться в MySQL як адміністратор:

```bat
mysql -u root -p
```

Для **нової інсталяції**, де цих користувачів ще немає, виконайте наведений SQL, замінивши обидва приклади паролів на власні:

```sql
CREATE USER 'publisher_admin'@'localhost'
  IDENTIFIED BY 'ЗМІНІТЬ_НА_СВІЙ_ПАРОЛЬ_АДМІНА';

CREATE USER 'publisher_viewer'@'localhost'
  IDENTIFIED BY 'ЗМІНІТЬ_НА_СВІЙ_ПАРОЛЬ_ПЕРЕГЛЯДУ';

GRANT SELECT, INSERT, UPDATE, DELETE
  ON publishing_radchuk.* TO 'publisher_admin'@'localhost';

GRANT SELECT
  ON publishing_radchuk.* TO 'publisher_viewer'@'localhost';
```

- **`publisher_admin`** — перегляд, додавання, редагування та видалення.
- **`publisher_viewer`** — тільки перегляд даних.

Якщо ці користувачі вже створені, команди `CREATE USER` повторно виконувати не потрібно: перевірте або налаштуйте їхні паролі та права.

Паролі вводяться у вікні авторизації й **не записуються до репозиторію**.

## 4. Запуск програми

### Варіант A — через Visual Studio

1. Відкрийте `PublishingSystem.slnx` у версії Visual Studio, яка підтримує формат `.slnx`, або відкрийте безпосередньо `PublishingSystem/PublishingSystem.csproj`.
2. Дочекайтеся відновлення NuGet-пакетів (`MySql.Data`).
3. Запустіть проєкт (`F5` або `Ctrl+F5`).
4. У вікні входу введіть **`publisher_admin`** або **`publisher_viewer`** та відповідний пароль з кроку 3.

### Варіант B — через .NET CLI

Відкрийте термінал у **корені репозиторію**:

```bat
dotnet restore .\PublishingSystem\PublishingSystem.csproj
dotnet run --project .\PublishingSystem\PublishingSystem.csproj
```

### Варіант C — зібрати версію для запуску

```bat
dotnet publish .\PublishingSystem\PublishingSystem.csproj -c Release -r win-x64 --self-contained false -o .\publish
```

Після збирання запустіть `publish\PublishingSystem.exe`. На комп'ютері має бути встановлений **.NET 8 Desktop Runtime**. Папку `publish` слід переносити **цілком**, разом з усіма бібліотеками, `Resources` і `rep_copy`.

## 5. Налаштування іншого сервера MySQL

За замовчуванням програма підключається до `Server=localhost;Port=3306;Database=publishing_radchuk;`.

Якщо MySQL використовує інший порт або адресу, перед запуском у **тому самому вікні `cmd.exe`** можна задати змінну середовища, наприклад:

```bat
set "PUBLISHING_MYSQL_CONNECTION=Server=localhost;Port=3307;Database=publishing_radchuk;"
dotnet run --project .\PublishingSystem\PublishingSystem.csproj
```

Імена користувачів і паролі беруться з форми входу; змінна середовища не повинна містити пароль. Назва бази у програмі зафіксована як `publishing_radchuk`.

## 6. Звіти

Застосунок формує **5 видів звітів**:

- специфікацію замовлення у форматі Word;
- рейтинг продажів книг;
- рейтинг друкарень;
- рейтинг замовників;
- звіт про складські залишки.

Шаблони розміщені в `PublishingSystem/rep_copy/` і автоматично копіюються до папки зібраної програми. Готові файли створюються у папці **`rep` поруч із запущеним EXE**. Для автоматичного відкриття звіту потрібен відповідний застосунок, який підтримує `.docx` або `.xlsx`, але для створення файлів Microsoft Office не обов'язковий.

## 7. Типові проблеми

| Повідомлення або ситуація | Що перевірити |
|---|---|
| Не вдається підключитися до MySQL | Чи запущений сервер, правильний порт, пароль та назва БД `publishing_radchuk` |
| Програма не дозволяє вхід через `root` | Входьте тільки як `publisher_admin` або `publisher_viewer` |
| У `publisher_admin` недостатньо прав | Права `SELECT`, `INSERT`, `UPDATE`, `DELETE` на `publishing_radchuk.*` |
| У `publisher_viewer` неправильні права | Цей користувач повинен мати лише `SELECT` |
| Не знайдено `vw_bookstock` | Імпортуйте **повний** SQL-дамп, включно з поданням |
| Помилка `DEFINER` під час імпорту або запиту | Перевірте наявність MySQL-користувача, зазначеного в `DEFINER` подання |
| «Не знайдено шаблон звіту» | Переконайтеся, що папка `rep_copy` є поруч із виконуваним файлом |
| `dotnet` або `mysql` не розпізнається | Встановіть відповідне ПЗ та перевірте `PATH` |

## Додавання бази до Git (для автора репозиторію)

У корені репозиторію створіть папку `database`, помістіть туди файл `publishing_radchuk.sql` і виконайте:

```bat
git add README.md
git add -f database/publishing_radchuk.sql
git commit -m "Add setup instructions and MySQL database dump"
git push
```

Команда `git add -f` потрібна, тому що в `.gitignore` проєкту є правило `*.sql`. Переконайтеся, що дамп не містить реальних приватних даних користувачів чи паролів перед публікацією репозиторію.

---

**Навчальний проєкт:** НУВГП, ІСТ-41, 2026.
