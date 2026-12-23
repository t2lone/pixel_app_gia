/*
    Скрипт создания базы данных PixelDB
    Модуль 1 (ГИА 2026)
    СУБД: Microsoft SQL Server (SSMS)
*/

USE master;
GO

/* Если база уже есть, отключаем подключения и удаляем */
IF DB_ID(N'PixelDB') IS NOT NULL
BEGIN
    ALTER DATABASE PixelDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE PixelDB;
END;
GO

/* Создаем базу данных */
CREATE DATABASE PixelDB;
GO

USE PixelDB;
GO

/* -- Справочные таблицы -- */

/* Роли пользователей */
CREATE TABLE dbo.roles
(
    role_id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_roles PRIMARY KEY,
    role_name NVARCHAR(50) NOT NULL CONSTRAINT UQ_roles_name UNIQUE
);
GO

/* Категории товаров */
CREATE TABLE dbo.categories
(
    category_id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_categories PRIMARY KEY,
    category_name NVARCHAR(100) NOT NULL CONSTRAINT UQ_categories_name UNIQUE
);
GO

/* Производители */
CREATE TABLE dbo.manufacturers
(
    manufacturer_id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_manufacturers PRIMARY KEY,
    manufacturer_name NVARCHAR(100) NOT NULL CONSTRAINT UQ_manufacturers_name UNIQUE
);
GO

/* Поставщики */
CREATE TABLE dbo.suppliers
(
    supplier_id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_suppliers PRIMARY KEY,
    supplier_name NVARCHAR(150) NOT NULL CONSTRAINT UQ_suppliers_name UNIQUE
);
GO

/* Единицы измерения */
CREATE TABLE dbo.units
(
    unit_id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_units PRIMARY KEY,
    unit_name NVARCHAR(20) NOT NULL CONSTRAINT UQ_units_name UNIQUE
);
GO

/* Статусы заказов */
CREATE TABLE dbo.order_statuses
(
    status_id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_order_statuses PRIMARY KEY,
    status_name NVARCHAR(50) NOT NULL CONSTRAINT UQ_order_statuses_name UNIQUE
);
GO

/* Пункты выдачи */
CREATE TABLE dbo.pickup_points
(
    pickup_point_id INT NOT NULL CONSTRAINT PK_pickup_points PRIMARY KEY,
    pickup_address NVARCHAR(255) NOT NULL CONSTRAINT UQ_pickup_points_address UNIQUE
);
GO

/* -- Основные таблицы-- */

/* Пользователи системы */
CREATE TABLE dbo.users
(
    user_id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_users PRIMARY KEY,
    full_name NVARCHAR(150) NOT NULL,
    role_id INT NOT NULL,
    login NVARCHAR(50) NOT NULL,
    password NVARCHAR(100) NOT NULL,
    CONSTRAINT UQ_users_login UNIQUE (login),
    CONSTRAINT FK_users_roles FOREIGN KEY (role_id)
        REFERENCES dbo.roles (role_id)
);
GO

/* Товары */
CREATE TABLE dbo.products
(
    product_id INT NOT NULL CONSTRAINT PK_products PRIMARY KEY,
    product_article NVARCHAR(20) NOT NULL,
    product_name NVARCHAR(150) NOT NULL,
    description NVARCHAR(500) NULL,
    category_id INT NOT NULL,
    manufacturer_id INT NOT NULL,
    supplier_id INT NOT NULL,
    unit_id INT NOT NULL,
    price DECIMAL(10,2) NOT NULL,
    stock_quantity INT NOT NULL,
    discount_percent DECIMAL(5,2) NOT NULL,
    photo_path NVARCHAR(255) NULL,
    CONSTRAINT UQ_products_article UNIQUE (product_article),
    CONSTRAINT FK_products_categories FOREIGN KEY (category_id)
        REFERENCES dbo.categories (category_id),
    CONSTRAINT FK_products_manufacturers FOREIGN KEY (manufacturer_id)
        REFERENCES dbo.manufacturers (manufacturer_id),
    CONSTRAINT FK_products_suppliers FOREIGN KEY (supplier_id)
        REFERENCES dbo.suppliers (supplier_id),
    CONSTRAINT FK_products_units FOREIGN KEY (unit_id)
        REFERENCES dbo.units (unit_id),
    CONSTRAINT CK_products_price CHECK (price >= 0),
    CONSTRAINT CK_products_stock CHECK (stock_quantity >= 0),
    CONSTRAINT CK_products_discount CHECK (discount_percent >= 0 AND discount_percent <= 100)
);
GO

/* Заказы */
CREATE TABLE dbo.orders
(
    order_id INT NOT NULL CONSTRAINT PK_orders PRIMARY KEY,
    order_article NVARCHAR(20) NOT NULL,
    status_id INT NOT NULL,
    pickup_point_id INT NOT NULL,
    order_date DATE NOT NULL,
    delivery_date DATE NOT NULL,
    CONSTRAINT UQ_orders_article UNIQUE (order_article),
    CONSTRAINT FK_orders_statuses FOREIGN KEY (status_id)
        REFERENCES dbo.order_statuses (status_id),
    CONSTRAINT FK_orders_pickup_points FOREIGN KEY (pickup_point_id)
        REFERENCES dbo.pickup_points (pickup_point_id),
    CONSTRAINT CK_orders_dates CHECK (delivery_date >= order_date)
);
GO

/* Позиции заказов */
CREATE TABLE dbo.order_items
(
    order_item_id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_order_items PRIMARY KEY,
    order_id INT NOT NULL,
    product_id INT NOT NULL,
    quantity INT NOT NULL,
    CONSTRAINT FK_order_items_orders FOREIGN KEY (order_id)
        REFERENCES dbo.orders (order_id),
    CONSTRAINT FK_order_items_products FOREIGN KEY (product_id)
        REFERENCES dbo.products (product_id),
    CONSTRAINT UQ_order_items_order_product UNIQUE (order_id, product_id),
    CONSTRAINT CK_order_items_quantity CHECK (quantity > 0)
);
GO

/* -- Загрузка справочников -- */

INSERT INTO dbo.roles (role_name)
VALUES
    (N'Администратор'),
    (N'Менеджер'),
    (N'Клиент');
GO

INSERT INTO dbo.categories (category_name)
VALUES
    (N'Клавиатуры'),
    (N'Мыши'),
    (N'Гарнитуры'),
    (N'Веб-камеры'),
    (N'Коврики'),
    (N'USB-концентраторы');
GO

INSERT INTO dbo.manufacturers (manufacturer_name)
VALUES
    (N'KeyForge'),
    (N'Orbit Devices'),
    (N'Nova Gear'),
    (N'Pulse Tech'),
    (N'Vector Lab');
GO

INSERT INTO dbo.suppliers (supplier_name)
VALUES
    (N'ООО «ТехноСклад»'),
    (N'ООО «Вектор Поставка»'),
    (N'АО «Цифровой опт»'),
    (N'ООО «Периферия Плюс»');
GO

INSERT INTO dbo.units (unit_name)
VALUES
    (N'шт.');
GO

INSERT INTO dbo.order_statuses (status_name)
VALUES
    (N'Новый'),
    (N'В обработке'),
    (N'Готов к выдаче'),
    (N'Выдан'),
    (N'Отменен');
GO

INSERT INTO dbo.pickup_points (pickup_point_id, pickup_address)
VALUES
    (1, N'г. Учебный, ул. Центральная, 12'),
    (2, N'г. Учебный, ул. Лесная, 8'),
    (3, N'г. Учебный, пр. Мира, 31'),
    (4, N'г. Учебный, ул. Садовая, 5');
GO

/* -- Загрузка пользователей -- */

/* Включаем явную вставку ID пользователей (1-10 из импорта) */
SET IDENTITY_INSERT dbo.users ON;
GO

INSERT INTO dbo.users (user_id, full_name, role_id, login, password)
VALUES
    (1, N'Смирнова Анна Олеговна', (SELECT role_id FROM dbo.roles WHERE role_name = N'Администратор'), N'px_admin1', N'Test3-01!'),
    (2, N'Кузнецов Павел Игоревич', (SELECT role_id FROM dbo.roles WHERE role_name = N'Администратор'), N'px_admin2', N'Test3-02!'),
    (3, N'Орлова Мария Сергеевна', (SELECT role_id FROM dbo.roles WHERE role_name = N'Менеджер'), N'px_manager3', N'Test3-03!'),
    (4, N'Волков Дмитрий Андреевич', (SELECT role_id FROM dbo.roles WHERE role_name = N'Менеджер'), N'px_manager4', N'Test3-04!'),
    (5, N'Морозова Елена Викторовна', (SELECT role_id FROM dbo.roles WHERE role_name = N'Менеджер'), N'px_manager5', N'Test3-05!'),
    (6, N'Соколов Артем Денисович', (SELECT role_id FROM dbo.roles WHERE role_name = N'Клиент'), N'px_client6', N'Test3-06!'),
    (7, N'Лебедева Ирина Максимовна', (SELECT role_id FROM dbo.roles WHERE role_name = N'Клиент'), N'px_client7', N'Test3-07!'),
    (8, N'Новиков Роман Алексеевич', (SELECT role_id FROM dbo.roles WHERE role_name = N'Клиент'), N'px_client8', N'Test3-08!'),
    (9, N'Федорова Ольга Ивановна', (SELECT role_id FROM dbo.roles WHERE role_name = N'Клиент'), N'px_client9', N'Test3-09!'),
    (10, N'Козлов Никита Романович', (SELECT role_id FROM dbo.roles WHERE role_name = N'Клиент'), N'px_client10', N'Test3-10!');
GO

SET IDENTITY_INSERT dbo.users OFF;
GO

/* -- Загрузка товаров -- */

INSERT INTO dbo.products
(
    product_id,
    product_article,
    product_name,
    description,
    category_id,
    manufacturer_id,
    supplier_id,
    unit_id,
    price,
    stock_quantity,
    discount_percent,
    photo_path
)
VALUES
    (1, N'PX-001', N'Клавиатура механическая K68', N'68 клавиш, USB-C, белая подсветка', (SELECT category_id FROM dbo.categories WHERE category_name = N'Клавиатуры'), (SELECT manufacturer_id FROM dbo.manufacturers WHERE manufacturer_name = N'KeyForge'), (SELECT supplier_id FROM dbo.suppliers WHERE supplier_name = N'ООО «ТехноСклад»'), (SELECT unit_id FROM dbo.units WHERE unit_name = N'шт.'), 4290.5, 0, 0, N'images/PX-001.png'),
    (2, N'PX-002', N'Клавиатура мембранная K104', N'104 клавиши, USB, тихий ход', (SELECT category_id FROM dbo.categories WHERE category_name = N'Клавиатуры'), (SELECT manufacturer_id FROM dbo.manufacturers WHERE manufacturer_name = N'Orbit Devices'), (SELECT supplier_id FROM dbo.suppliers WHERE supplier_name = N'ООО «Вектор Поставка»'), (SELECT unit_id FROM dbo.units WHERE unit_name = N'шт.'), 1490, 32, 9.99, N'images/PX-002.png'),
    (3, N'PX-003', N'Клавиатура беспроводная Air 75', N'75 клавиш, Bluetooth, компактный корпус', (SELECT category_id FROM dbo.categories WHERE category_name = N'Клавиатуры'), (SELECT manufacturer_id FROM dbo.manufacturers WHERE manufacturer_name = N'Nova Gear'), (SELECT supplier_id FROM dbo.suppliers WHERE supplier_name = N'АО «Цифровой опт»'), (SELECT unit_id FROM dbo.units WHERE unit_name = N'шт.'), 3690, 18, 10, N'images/PX-003.png'),
    (4, N'PX-004', N'Клавиатура TKL Pro', N'87 клавиш, механические переключатели', (SELECT category_id FROM dbo.categories WHERE category_name = N'Клавиатуры'), (SELECT manufacturer_id FROM dbo.manufacturers WHERE manufacturer_name = N'Pulse Tech'), (SELECT supplier_id FROM dbo.suppliers WHERE supplier_name = N'ООО «Периферия Плюс»'), (SELECT unit_id FROM dbo.units WHERE unit_name = N'шт.'), 5290, 49, 19.99, NULL),
    (5, N'PX-005', N'Клавиатура Slim Office', N'Низкопрофильные клавиши, USB', (SELECT category_id FROM dbo.categories WHERE category_name = N'Клавиатуры'), (SELECT manufacturer_id FROM dbo.manufacturers WHERE manufacturer_name = N'Vector Lab'), (SELECT supplier_id FROM dbo.suppliers WHERE supplier_name = N'ООО «ТехноСклад»'), (SELECT unit_id FROM dbo.units WHERE unit_name = N'шт.'), 2190, 62, 20, N'images/PX-005.png'),
    (6, N'PX-006', N'Мышь Gaming M7', N'Оптический сенсор 12000 DPI, 6 кнопок', (SELECT category_id FROM dbo.categories WHERE category_name = N'Мыши'), (SELECT manufacturer_id FROM dbo.manufacturers WHERE manufacturer_name = N'Orbit Devices'), (SELECT supplier_id FROM dbo.suppliers WHERE supplier_name = N'АО «Цифровой опт»'), (SELECT unit_id FROM dbo.units WHERE unit_name = N'шт.'), 2890, 10, 20.01, N'images/PX-006.png'),
    (7, N'PX-007', N'Мышь Silent M2', N'Беспроводная, тихие кнопки', (SELECT category_id FROM dbo.categories WHERE category_name = N'Мыши'), (SELECT manufacturer_id FROM dbo.manufacturers WHERE manufacturer_name = N'Nova Gear'), (SELECT supplier_id FROM dbo.suppliers WHERE supplier_name = N'ООО «Периферия Плюс»'), (SELECT unit_id FROM dbo.units WHERE unit_name = N'шт.'), 1290, 0, 25, N'images/PX-007.png'),
    (8, N'PX-008', N'Мышь Ergo V1', N'Вертикальная форма, USB', (SELECT category_id FROM dbo.categories WHERE category_name = N'Мыши'), (SELECT manufacturer_id FROM dbo.manufacturers WHERE manufacturer_name = N'Pulse Tech'), (SELECT supplier_id FROM dbo.suppliers WHERE supplier_name = N'ООО «ТехноСклад»'), (SELECT unit_id FROM dbo.units WHERE unit_name = N'шт.'), 2490.5, 3, 30, N'images/PX-008.png'),
    (9, N'PX-009', N'Мышь Travel Mini', N'Bluetooth, компактная', (SELECT category_id FROM dbo.categories WHERE category_name = N'Мыши'), (SELECT manufacturer_id FROM dbo.manufacturers WHERE manufacturer_name = N'Vector Lab'), (SELECT supplier_id FROM dbo.suppliers WHERE supplier_name = N'ООО «Вектор Поставка»'), (SELECT unit_id FROM dbo.units WHERE unit_name = N'шт.'), 1690, 62, 5, N'images/PX-009.png'),
    (10, N'PX-010', N'Мышь Precision X', N'Сенсор 26000 DPI, 8 кнопок', (SELECT category_id FROM dbo.categories WHERE category_name = N'Мыши'), (SELECT manufacturer_id FROM dbo.manufacturers WHERE manufacturer_name = N'KeyForge'), (SELECT supplier_id FROM dbo.suppliers WHERE supplier_name = N'АО «Цифровой опт»'), (SELECT unit_id FROM dbo.units WHERE unit_name = N'шт.'), 4590, 35, 12, N'images/PX-010.png'),
    (11, N'PX-011', N'Гарнитура Sound H5', N'Закрытые чашки, микрофон, 3,5 мм', (SELECT category_id FROM dbo.categories WHERE category_name = N'Гарнитуры'), (SELECT manufacturer_id FROM dbo.manufacturers WHERE manufacturer_name = N'Nova Gear'), (SELECT supplier_id FROM dbo.suppliers WHERE supplier_name = N'ООО «ТехноСклад»'), (SELECT unit_id FROM dbo.units WHERE unit_name = N'шт.'), 2990, 31, 15, N'images/PX-011.png'),
    (12, N'PX-012', N'Гарнитура Air H9', N'Беспроводная, съемный микрофон', (SELECT category_id FROM dbo.categories WHERE category_name = N'Гарнитуры'), (SELECT manufacturer_id FROM dbo.manufacturers WHERE manufacturer_name = N'Pulse Tech'), (SELECT supplier_id FROM dbo.suppliers WHERE supplier_name = N'ООО «Вектор Поставка»'), (SELECT unit_id FROM dbo.units WHERE unit_name = N'шт.'), 6590, 26, 18, NULL),
    (13, N'PX-013', N'Гарнитура Office H1', N'USB, поворотный микрофон', (SELECT category_id FROM dbo.categories WHERE category_name = N'Гарнитуры'), (SELECT manufacturer_id FROM dbo.manufacturers WHERE manufacturer_name = N'Vector Lab'), (SELECT supplier_id FROM dbo.suppliers WHERE supplier_name = N'АО «Цифровой опт»'), (SELECT unit_id FROM dbo.units WHERE unit_name = N'шт.'), 1990, 62, 0, N'images/PX-013.png'),
    (14, N'PX-014', N'Гарнитура Studio H7', N'50 мм динамики, регулируемое оголовье', (SELECT category_id FROM dbo.categories WHERE category_name = N'Гарнитуры'), (SELECT manufacturer_id FROM dbo.manufacturers WHERE manufacturer_name = N'KeyForge'), (SELECT supplier_id FROM dbo.suppliers WHERE supplier_name = N'ООО «Периферия Плюс»'), (SELECT unit_id FROM dbo.units WHERE unit_name = N'шт.'), 4790, 0, 7, N'images/PX-014.png'),
    (15, N'PX-015', N'Гарнитура Light H3', N'Легкая конструкция, 3,5 мм', (SELECT category_id FROM dbo.categories WHERE category_name = N'Гарнитуры'), (SELECT manufacturer_id FROM dbo.manufacturers WHERE manufacturer_name = N'Orbit Devices'), (SELECT supplier_id FROM dbo.suppliers WHERE supplier_name = N'ООО «ТехноСклад»'), (SELECT unit_id FROM dbo.units WHERE unit_name = N'шт.'), 2390.5, 62, 22, N'images/PX-015.png'),
    (16, N'PX-016', N'Веб-камера Vision C1', N'720p, встроенный микрофон', (SELECT category_id FROM dbo.categories WHERE category_name = N'Веб-камеры'), (SELECT manufacturer_id FROM dbo.manufacturers WHERE manufacturer_name = N'Pulse Tech'), (SELECT supplier_id FROM dbo.suppliers WHERE supplier_name = N'АО «Цифровой опт»'), (SELECT unit_id FROM dbo.units WHERE unit_name = N'шт.'), 1590, 52, 10, N'images/PX-016.png'),
    (17, N'PX-017', N'Веб-камера Vision C2', N'1080p, автофокус', (SELECT category_id FROM dbo.categories WHERE category_name = N'Веб-камеры'), (SELECT manufacturer_id FROM dbo.manufacturers WHERE manufacturer_name = N'Vector Lab'), (SELECT supplier_id FROM dbo.suppliers WHERE supplier_name = N'ООО «Периферия Плюс»'), (SELECT unit_id FROM dbo.units WHERE unit_name = N'шт.'), 3290, 21, 35, N'images/PX-017.png'),
    (18, N'PX-018', N'Веб-камера Stream C4', N'4K, шторка приватности', (SELECT category_id FROM dbo.categories WHERE category_name = N'Веб-камеры'), (SELECT manufacturer_id FROM dbo.manufacturers WHERE manufacturer_name = N'KeyForge'), (SELECT supplier_id FROM dbo.suppliers WHERE supplier_name = N'ООО «ТехноСклад»'), (SELECT unit_id FROM dbo.units WHERE unit_name = N'шт.'), 7490, 31, 3, N'images/PX-018.png'),
    (19, N'PX-019', N'Веб-камера Meeting C3', N'1080p, широкоугольная оптика', (SELECT category_id FROM dbo.categories WHERE category_name = N'Веб-камеры'), (SELECT manufacturer_id FROM dbo.manufacturers WHERE manufacturer_name = N'Orbit Devices'), (SELECT supplier_id FROM dbo.suppliers WHERE supplier_name = N'ООО «Вектор Поставка»'), (SELECT unit_id FROM dbo.units WHERE unit_name = N'шт.'), 3890, 21, 14, N'images/PX-019.png'),
    (20, N'PX-020', N'Веб-камера Clip C5', N'1080p, поворотное крепление', (SELECT category_id FROM dbo.categories WHERE category_name = N'Веб-камеры'), (SELECT manufacturer_id FROM dbo.manufacturers WHERE manufacturer_name = N'Nova Gear'), (SELECT supplier_id FROM dbo.suppliers WHERE supplier_name = N'АО «Цифровой опт»'), (SELECT unit_id FROM dbo.units WHERE unit_name = N'шт.'), 2690, 68, 20, N'images/PX-020.png'),
    (21, N'PX-021', N'Коврик Control S', N'250×210 мм, тканевая поверхность', (SELECT category_id FROM dbo.categories WHERE category_name = N'Коврики'), (SELECT manufacturer_id FROM dbo.manufacturers WHERE manufacturer_name = N'Vector Lab'), (SELECT supplier_id FROM dbo.suppliers WHERE supplier_name = N'ООО «ТехноСклад»'), (SELECT unit_id FROM dbo.units WHERE unit_name = N'шт.'), 490, 51, 24, N'images/PX-021.png'),
    (22, N'PX-022', N'Коврик Speed M', N'350×280 мм, нескользящее основание', (SELECT category_id FROM dbo.categories WHERE category_name = N'Коврики'), (SELECT manufacturer_id FROM dbo.manufacturers WHERE manufacturer_name = N'KeyForge'), (SELECT supplier_id FROM dbo.suppliers WHERE supplier_name = N'ООО «Вектор Поставка»'), (SELECT unit_id FROM dbo.units WHERE unit_name = N'шт.'), 790.5, 3, 0, N'images/PX-022.png'),
    (23, N'PX-023', N'Коврик Desk XL', N'900×400 мм, прошитый край', (SELECT category_id FROM dbo.categories WHERE category_name = N'Коврики'), (SELECT manufacturer_id FROM dbo.manufacturers WHERE manufacturer_name = N'Orbit Devices'), (SELECT supplier_id FROM dbo.suppliers WHERE supplier_name = N'АО «Цифровой опт»'), (SELECT unit_id FROM dbo.units WHERE unit_name = N'шт.'), 1490, 0, 11, N'images/PX-023.png'),
    (24, N'PX-024', N'Коврик RGB L', N'800×300 мм, подсветка USB', (SELECT category_id FROM dbo.categories WHERE category_name = N'Коврики'), (SELECT manufacturer_id FROM dbo.manufacturers WHERE manufacturer_name = N'Nova Gear'), (SELECT supplier_id FROM dbo.suppliers WHERE supplier_name = N'ООО «Периферия Плюс»'), (SELECT unit_id FROM dbo.units WHERE unit_name = N'шт.'), 2190, 10, 27, NULL),
    (25, N'PX-025', N'Коврик Ergo Pad', N'Подушка под запястье, 240×200 мм', (SELECT category_id FROM dbo.categories WHERE category_name = N'Коврики'), (SELECT manufacturer_id FROM dbo.manufacturers WHERE manufacturer_name = N'Pulse Tech'), (SELECT supplier_id FROM dbo.suppliers WHERE supplier_name = N'ООО «ТехноСклад»'), (SELECT unit_id FROM dbo.units WHERE unit_name = N'шт.'), 990, 22, 6, N'images/PX-025.png'),
    (26, N'PX-026', N'Концентратор Hub 4', N'4 порта USB-A 3.0', (SELECT category_id FROM dbo.categories WHERE category_name = N'USB-концентраторы'), (SELECT manufacturer_id FROM dbo.manufacturers WHERE manufacturer_name = N'KeyForge'), (SELECT supplier_id FROM dbo.suppliers WHERE supplier_name = N'АО «Цифровой опт»'), (SELECT unit_id FROM dbo.units WHERE unit_name = N'шт.'), 1390, 7, 16, N'images/PX-026.png'),
    (27, N'PX-027', N'Концентратор Hub 7', N'7 портов USB-A, внешнее питание', (SELECT category_id FROM dbo.categories WHERE category_name = N'USB-концентраторы'), (SELECT manufacturer_id FROM dbo.manufacturers WHERE manufacturer_name = N'Orbit Devices'), (SELECT supplier_id FROM dbo.suppliers WHERE supplier_name = N'ООО «Периферия Плюс»'), (SELECT unit_id FROM dbo.units WHERE unit_name = N'шт.'), 2990, 40, 19, N'images/PX-027.png'),
    (28, N'PX-028', N'Концентратор Type C 5', N'USB-C, HDMI, 3 USB-A', (SELECT category_id FROM dbo.categories WHERE category_name = N'USB-концентраторы'), (SELECT manufacturer_id FROM dbo.manufacturers WHERE manufacturer_name = N'Nova Gear'), (SELECT supplier_id FROM dbo.suppliers WHERE supplier_name = N'ООО «ТехноСклад»'), (SELECT unit_id FROM dbo.units WHERE unit_name = N'шт.'), 3590, 5, 21, N'images/PX-028.png'),
    (29, N'PX-029', N'Концентратор Travel 3', N'3 порта USB-A, компактный корпус', (SELECT category_id FROM dbo.categories WHERE category_name = N'USB-концентраторы'), (SELECT manufacturer_id FROM dbo.manufacturers WHERE manufacturer_name = N'Pulse Tech'), (SELECT supplier_id FROM dbo.suppliers WHERE supplier_name = N'ООО «Вектор Поставка»'), (SELECT unit_id FROM dbo.units WHERE unit_name = N'шт.'), 990.5, 36, 0, N'images/PX-029.png'),
    (30, N'PX-030', N'Концентратор Dock 8', N'USB-C, HDMI, Ethernet, картридер', (SELECT category_id FROM dbo.categories WHERE category_name = N'USB-концентраторы'), (SELECT manufacturer_id FROM dbo.manufacturers WHERE manufacturer_name = N'Vector Lab'), (SELECT supplier_id FROM dbo.suppliers WHERE supplier_name = N'АО «Цифровой опт»'), (SELECT unit_id FROM dbo.units WHERE unit_name = N'шт.'), 5990, 0, 8, NULL);
GO

/* -- Загрузка заказов -- */

INSERT INTO dbo.orders
(
    order_id,
    order_article,
    status_id,
    pickup_point_id,
    order_date,
    delivery_date
)
VALUES
    (1, N'PX-O001', (SELECT status_id FROM dbo.order_statuses WHERE status_name = N'Новый'), (SELECT pickup_point_id FROM dbo.pickup_points WHERE pickup_address = N'г. Учебный, ул. Центральная, 12'), CAST(N'2026-11-04' AS DATE), CAST(N'2026-11-06' AS DATE)),
    (2, N'PX-O002', (SELECT status_id FROM dbo.order_statuses WHERE status_name = N'В обработке'), (SELECT pickup_point_id FROM dbo.pickup_points WHERE pickup_address = N'г. Учебный, ул. Лесная, 8'), CAST(N'2026-11-06' AS DATE), CAST(N'2026-11-09' AS DATE)),
    (3, N'PX-O003', (SELECT status_id FROM dbo.order_statuses WHERE status_name = N'Готов к выдаче'), (SELECT pickup_point_id FROM dbo.pickup_points WHERE pickup_address = N'г. Учебный, пр. Мира, 31'), CAST(N'2026-11-08' AS DATE), CAST(N'2026-11-12' AS DATE)),
    (4, N'PX-O004', (SELECT status_id FROM dbo.order_statuses WHERE status_name = N'Выдан'), (SELECT pickup_point_id FROM dbo.pickup_points WHERE pickup_address = N'г. Учебный, ул. Садовая, 5'), CAST(N'2026-11-10' AS DATE), CAST(N'2026-11-15' AS DATE)),
    (5, N'PX-O005', (SELECT status_id FROM dbo.order_statuses WHERE status_name = N'Отменен'), (SELECT pickup_point_id FROM dbo.pickup_points WHERE pickup_address = N'г. Учебный, ул. Центральная, 12'), CAST(N'2026-11-12' AS DATE), CAST(N'2026-11-14' AS DATE)),
    (6, N'PX-O006', (SELECT status_id FROM dbo.order_statuses WHERE status_name = N'Новый'), (SELECT pickup_point_id FROM dbo.pickup_points WHERE pickup_address = N'г. Учебный, ул. Лесная, 8'), CAST(N'2026-11-14' AS DATE), CAST(N'2026-11-17' AS DATE)),
    (7, N'PX-O007', (SELECT status_id FROM dbo.order_statuses WHERE status_name = N'В обработке'), (SELECT pickup_point_id FROM dbo.pickup_points WHERE pickup_address = N'г. Учебный, пр. Мира, 31'), CAST(N'2026-11-16' AS DATE), CAST(N'2026-11-20' AS DATE)),
    (8, N'PX-O008', (SELECT status_id FROM dbo.order_statuses WHERE status_name = N'Готов к выдаче'), (SELECT pickup_point_id FROM dbo.pickup_points WHERE pickup_address = N'г. Учебный, ул. Садовая, 5'), CAST(N'2026-11-18' AS DATE), CAST(N'2026-11-23' AS DATE)),
    (9, N'PX-O009', (SELECT status_id FROM dbo.order_statuses WHERE status_name = N'Выдан'), (SELECT pickup_point_id FROM dbo.pickup_points WHERE pickup_address = N'г. Учебный, ул. Центральная, 12'), CAST(N'2026-11-20' AS DATE), CAST(N'2026-11-22' AS DATE)),
    (10, N'PX-O010', (SELECT status_id FROM dbo.order_statuses WHERE status_name = N'Отменен'), (SELECT pickup_point_id FROM dbo.pickup_points WHERE pickup_address = N'г. Учебный, ул. Лесная, 8'), CAST(N'2026-11-22' AS DATE), CAST(N'2026-11-25' AS DATE)),
    (11, N'PX-O011', (SELECT status_id FROM dbo.order_statuses WHERE status_name = N'Новый'), (SELECT pickup_point_id FROM dbo.pickup_points WHERE pickup_address = N'г. Учебный, пр. Мира, 31'), CAST(N'2026-11-24' AS DATE), CAST(N'2026-11-28' AS DATE)),
    (12, N'PX-O012', (SELECT status_id FROM dbo.order_statuses WHERE status_name = N'В обработке'), (SELECT pickup_point_id FROM dbo.pickup_points WHERE pickup_address = N'г. Учебный, ул. Садовая, 5'), CAST(N'2026-11-26' AS DATE), CAST(N'2026-12-01' AS DATE));
GO

/* -- Загрузка позиций заказов -- */

/* Вставка через JOIN по артикулам заказа и товара */
INSERT INTO dbo.order_items (order_id, product_id, quantity)
SELECT
    o.order_id,
    p.product_id,
    src.quantity
FROM
(
    VALUES
    (N'PX-O001', N'PX-016', 4),
    (N'PX-O001', N'PX-020', 4),
    (N'PX-O001', N'PX-024', 4),
    (N'PX-O002', N'PX-024', 4),
    (N'PX-O002', N'PX-019', 2),
    (N'PX-O003', N'PX-012', 1),
    (N'PX-O003', N'PX-004', 2),
    (N'PX-O004', N'PX-016', 4),
    (N'PX-O004', N'PX-007', 3),
    (N'PX-O004', N'PX-009', 4),
    (N'PX-O005', N'PX-017', 3),
    (N'PX-O005', N'PX-013', 4),
    (N'PX-O006', N'PX-019', 3),
    (N'PX-O006', N'PX-008', 1),
    (N'PX-O007', N'PX-009', 2),
    (N'PX-O007', N'PX-020', 3),
    (N'PX-O007', N'PX-022', 1),
    (N'PX-O008', N'PX-023', 2),
    (N'PX-O008', N'PX-021', 3),
    (N'PX-O009', N'PX-010', 1),
    (N'PX-O009', N'PX-004', 4),
    (N'PX-O010', N'PX-021', 3),
    (N'PX-O010', N'PX-016', 1),
    (N'PX-O010', N'PX-003', 4),
    (N'PX-O011', N'PX-005', 3),
    (N'PX-O011', N'PX-001', 4),
    (N'PX-O012', N'PX-014', 1),
    (N'PX-O012', N'PX-004', 1)
) AS src (order_article, product_article, quantity)
INNER JOIN dbo.orders o ON o.order_article = src.order_article
INNER JOIN dbo.products p ON p.product_article = src.product_article;
GO

/* -- Контрольная проверка -- */

/* Количество записей в таблицах */
SELECT N'roles' AS table_name, COUNT(*) AS row_count FROM dbo.roles
UNION ALL
SELECT N'categories', COUNT(*) FROM dbo.categories
UNION ALL
SELECT N'manufacturers', COUNT(*) FROM dbo.manufacturers
UNION ALL
SELECT N'suppliers', COUNT(*) FROM dbo.suppliers
UNION ALL
SELECT N'units', COUNT(*) FROM dbo.units
UNION ALL
SELECT N'order_statuses', COUNT(*) FROM dbo.order_statuses
UNION ALL
SELECT N'pickup_points', COUNT(*) FROM dbo.pickup_points
UNION ALL
SELECT N'users', COUNT(*) FROM dbo.users
UNION ALL
SELECT N'products', COUNT(*) FROM dbo.products
UNION ALL
SELECT N'orders', COUNT(*) FROM dbo.orders
UNION ALL
SELECT N'order_items', COUNT(*) FROM dbo.order_items;
GO

/* Проверка связей заказов и позиций */
SELECT
    o.order_article,
    os.status_name,
    pp.pickup_address,
    o.order_date,
    o.delivery_date,
    COUNT(oi.order_item_id) AS items_count,
    SUM(oi.quantity) AS total_qty
FROM dbo.orders o
INNER JOIN dbo.order_statuses os ON os.status_id = o.status_id
INNER JOIN dbo.pickup_points pp ON pp.pickup_point_id = o.pickup_point_id
LEFT JOIN dbo.order_items oi ON oi.order_id = o.order_id
GROUP BY
    o.order_article,
    os.status_name,
    pp.pickup_address,
    o.order_date,
    o.delivery_date
ORDER BY o.order_article;
GO

