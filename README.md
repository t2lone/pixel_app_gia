# Приложение «Пиксель» — ГИА, вариант № 3 (2026)

Настольное приложение на C# (WinForms, .NET Framework 4.8) для работы с каталогом товаров и заказами компании «Пиксель». База данных — MS SQL Server (T-SQL, 3НФ).

## Состав поставки

| Папка / файл | Содержание |
| --- | --- |
| `module1_database/Pixel_Database.sql` | Модуль 1: создание и наполнение БД `PixelDB` (сценарий для SSMS) |
| `module1_database/ER_diagram.pdf` | ER-диаграмма: таблицы, атрибуты, ключи, связи |
| `module2_application/schema.pdf` | Модуль 2: блок-схема алгоритма по ГОСТ 19.701-90 |
| `PixelApp/PixelApp.sln` | Модули 2–4: решение Visual Studio Community |
| `PixelApp/PixelApp/bin/Debug/PixelApp.exe` | Исполняемый файл приложения |
| `Протокол_проверки_приложения_Пиксель.docx` | Протокол проверки по модулям 2–4 |

## Требования

- Visual Studio Community (разработка WinForms на .NET Framework 4.8; дополнительные расширения и NuGet-пакеты не нужны)
- SQL Server Management Studio (SSMS) + SQL Server (Expression / LocalDB / полная версия)
- Дополнительные пакеты для сборки не требуются: `System.Data.SqlClient` входит в .NET Framework 4.8

## Настройка базы данных

1. Откройте `module1_database/Pixel_Database.sql` в SSMS.
2. Выполните сценарий (F5). Будет создана база `PixelDB` с таблицами и данными из файлов import (30 товаров, 10 пользователей, 12 заказов, 28 позиций заказов).
3. При необходимости поменяйте сервер в `PixelApp/PixelApp/App.config` (параметр `PixelDb`):

```xml
<connectionStrings>
  <add name="PixelDb"
       connectionString="Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=PixelDB;Integrated Security=True;"
       providerName="System.Data.SqlClient" />
</connectionStrings>
```

Для SQLEXPRESS укажите `Data Source=localhost\SQLEXPRESS`.

## Сборка и запуск

1. Откройте `PixelApp/PixelApp.sln` в Visual Studio Community.
2. Соберите решение: `Сборка → Собрать решение` (F6). Конфигурация — Debug или Release.
3. Запустите `PixelApp.exe` из `PixelApp/PixelApp/bin/Debug/` (или F5 в Visual Studio).

Готовый `PixelApp.exe` уже приложен в папке сборки. Папка `Resources\images\` с изображениями товаров копируется рядом с exe автоматически.

## Учётные записи для проверки

| Роль | Логин | Пароль |
| --- | --- | --- |
| Администратор | `px_admin1` | `Test3-01!` |
| Администратор | `px_admin2` | `Test3-02!` |
| Менеджер | `px_manager3` | `Test3-03!` |
| Менеджер | `px_manager4` | `Test3-04!` |
| Менеджер | `px_manager5` | `Test3-05!` |
| Клиент | `px_client6` | `Test3-06!` |
| Клиент | `px_client7` | `Test3-07!` |
| Клиент | `px_client8` | `Test3-08!` |
| Клиент | `px_client9` | `Test3-09!` |
| Клиент | `px_client10` | `Test3-10!` |

Гостевой вход: кнопка «Войти как гость» на экране авторизации (только просмотр каталога).

## Права ролей

| Возможность | Гость | Клиент | Менеджер | Администратор |
| --- | :---: | :---: | :---: | :---: |
| Просмотр товаров | + | + | + | + |
| Поиск, сортировка, фильтр по скидке | - | - | + | + |
| Просмотр заказов | - | - | + | + |
| Добавление / редактирование / удаление товаров | - | - | - | + |
| Добавление / редактирование / удаление заказов | - | - | - | + |

## Цветовая схема (Приложение 3)

- Основной фон: `#F2F7FA`
- Акцент кнопок: `#245C78`
- Скидка более 20 %: `#D9EAD3`
- Нет товара на складе: `#D9D9D9` (приоритет над цветом скидки)
- Исходная цена при скидке: `#C00000` (зачёркнутая)
- Шрифт: Arial, 12–14 pt, заголовки полужирные
