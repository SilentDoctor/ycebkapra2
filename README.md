# ArendaApp — Управление арендой недвижимости
## ДЭ В3_КОД 09.02.07-5-2025-ПУ

---

## Требуемые инструменты

| Что | Где взять |
|-----|-----------|
| .NET 6.0 SDK | https://dotnet.microsoft.com/en-us/download/dotnet/6.0 |
| PostgreSQL 14+ | https://www.postgresql.org/download/ |
| Visual Studio 2022 (Community) | https://visualstudio.microsoft.com/ — или VS Code с C# Ext. |
| TransferSimulator.exe | Файл предоставлен на экзамене |

---

## Шаг 1 — Создать базу данных

```sql
-- В psql от имени postgres:
CREATE DATABASE rental_management;
\c rental_management
\i database.sql
```

Или через pgAdmin: правой кнопкой → «Создать базу данных» → `rental_management`,
затем открыть Query Tool и выполнить содержимое `database.sql`.

**Начальный аккаунт:**  
Логин: `admin`  Пароль: `Admin123`

---

## Шаг 2 — Восстановить NuGet-пакеты и запустить

```bash
cd ArendaApp
dotnet restore      # скачает все пакеты автоматически
dotnet run          # или dotnet build → запустить .exe из bin\Debug\net6.0-windows\
```

**Нужен интернет при первом `dotnet restore`** — качает 4 пакета:
- `Npgsql` — подключение к PostgreSQL
- `BCrypt.Net-Next` — хеширование паролей
- `Newtonsoft.Json` — парсинг ответа эмулятора
- `DocumentFormat.OpenXml` — запись в ТестКейс.docx

---

## Шаг 3 — Настроить строку подключения

Открыть `Services/DatabaseService.cs` и поменять:
```csharp
public static string ConnectionString { get; set; } =
    "Host=localhost;Port=5432;Database=rental_management;Username=postgres;Password=ВАШ_ПАРОЛЬ";
```

---

## Модуль 3 — Авторизация

- Форма входа: логин + пароль (оба обязательны)
- Сообщение «Вы успешно авторизовались» при успехе
- При первом входе — принудительная смена пароля (3 обязательных поля)
- Блокировка после **3 неверных попыток** подряд
- Блокировка при **неактивности 30 дней**
- Вкладка «Пользователи» (только администратор): добавление, редактирование, снятие блокировки

---

## Модуль 4 — Валидация телефона

1. Положить `TestKeis-3.docx` рядом с `.exe` (или выбрать через кнопку `...`)
2. Запустить `TransferSimulator.exe`
3. Нажать **«Получить данные»** — GET-запрос на `localhost:4444/TransferSimulator/mobilePhone`
4. Нажать **«Отправить результат теста»** — валидация + запись в docx

**Два критерия:**
1. Допустимые символы: `+`, цифры, пробел, дефис, скобки
2. Российский формат: `+7 XXX XXX-XX-XX`

---

## Структура проекта

```
ArendaApp/
├── database.sql              ← скрипт создания БД (выполнить первым)
├── ArendaApp.csproj
├── Program.cs
├── Models/
│   ├── User.cs
│   ├── Property.cs
│   └── ValidationResult.cs
├── Services/
│   ├── DatabaseService.cs    ← строка подключения здесь
│   ├── UserService.cs
│   ├── PhoneValidationService.cs
│   ├── TransferSimulatorService.cs
│   └── TestCaseDocService.cs
└── Forms/
    ├── LoginForm.cs
    ├── ChangePasswordForm.cs
    ├── AddEditUserForm.cs
    ├── MainForm.cs            ← главная форма с вкладками
    └── ValidationTabControl.cs
```
