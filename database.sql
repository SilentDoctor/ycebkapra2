-- ================================================================
-- БАЗА ДАННЫХ: rental_management
-- ДЭ В3_КОД 09.02.07-5-2025-ПУ | СУБД: PostgreSQL
-- ================================================================
-- Запустить в psql:
--   CREATE DATABASE rental_management;
--   \c rental_management
--   \i database.sql
-- ================================================================

-- ----------------------------------------------------------------
-- СПРАВОЧНИКИ
-- ----------------------------------------------------------------

CREATE TABLE IF NOT EXISTS roles (
    id   SERIAL PRIMARY KEY,
    name VARCHAR(50) NOT NULL UNIQUE
);

CREATE TABLE IF NOT EXISTS property_categories (
    id   SERIAL PRIMARY KEY,
    name VARCHAR(100) NOT NULL UNIQUE
);

CREATE TABLE IF NOT EXISTS property_statuses (
    id   SERIAL PRIMARY KEY,
    name VARCHAR(50) NOT NULL UNIQUE
);

-- ----------------------------------------------------------------
-- ПОЛЬЗОВАТЕЛИ СИСТЕМЫ
-- ----------------------------------------------------------------

CREATE TABLE IF NOT EXISTS users (
    id              SERIAL PRIMARY KEY,
    login           VARCHAR(100) NOT NULL UNIQUE,
    password_hash   VARCHAR(256) NOT NULL,
    role_id         INTEGER      NOT NULL REFERENCES roles(id),
    is_blocked      BOOLEAN      NOT NULL DEFAULT FALSE,
    failed_attempts INTEGER      NOT NULL DEFAULT 0,
    last_login_at   TIMESTAMP,
    is_first_login  BOOLEAN      NOT NULL DEFAULT TRUE,
    created_at      TIMESTAMP    NOT NULL DEFAULT NOW()
);

-- ----------------------------------------------------------------
-- ОБЪЕКТЫ НЕДВИЖИМОСТИ
-- ----------------------------------------------------------------

CREATE TABLE IF NOT EXISTS properties (
    id          SERIAL PRIMARY KEY,
    address     VARCHAR(255) NOT NULL UNIQUE,
    owner_name  VARCHAR(150) NOT NULL,
    owner_phone VARCHAR(20),
    category_id INTEGER NOT NULL REFERENCES property_categories(id),
    status_id   INTEGER NOT NULL REFERENCES property_statuses(id)
);

-- ----------------------------------------------------------------
-- КЛИЕНТЫ
-- ----------------------------------------------------------------

CREATE TABLE IF NOT EXISTS clients (
    id        SERIAL PRIMARY KEY,
    full_name VARCHAR(150) NOT NULL,
    phone     VARCHAR(20),
    email     VARCHAR(100)
);

-- ----------------------------------------------------------------
-- ДОГОВОРЫ АРЕНДЫ
-- ----------------------------------------------------------------

CREATE TABLE IF NOT EXISTS leases (
    id          SERIAL PRIMARY KEY,
    property_id INTEGER        NOT NULL REFERENCES properties(id),
    client_id   INTEGER        NOT NULL REFERENCES clients(id),
    user_id     INTEGER        REFERENCES users(id),
    start_date  DATE           NOT NULL,
    end_date    DATE,
    amount      NUMERIC(12,2)  NOT NULL,
    is_paid     BOOLEAN        NOT NULL DEFAULT FALSE,
    created_at  TIMESTAMP      NOT NULL DEFAULT NOW()
);

-- ----------------------------------------------------------------
-- УБОРКИ
-- ----------------------------------------------------------------

CREATE TABLE IF NOT EXISTS cleanings (
    id               SERIAL PRIMARY KEY,
    property_id      INTEGER NOT NULL REFERENCES properties(id),
    assigned_user_id INTEGER REFERENCES users(id),
    scheduled_date   DATE    NOT NULL,
    completed_date   DATE,
    status           VARCHAR(30) NOT NULL DEFAULT 'Назначена'
        CHECK (status IN ('Назначена', 'Выполнена'))
);

-- ================================================================
-- НАЧАЛЬНЫЕ ДАННЫЕ
-- ================================================================

INSERT INTO roles (name) VALUES
    ('Администратор'),
    ('Пользователь')
ON CONFLICT DO NOTHING;

INSERT INTO property_statuses (name) VALUES
    ('Свободен'),
    ('Занят'),
    ('Грязный'),
    ('Назначен к уборке'),
    ('Чистый')
ON CONFLICT DO NOTHING;

INSERT INTO property_categories (name) VALUES
    ('Квартира 2-комнатная'),
    ('Квартира 3-комнатная'),
    ('Частное домовладение'),
    ('Офис бюджет'),
    ('Офис стандарт'),
    ('Офис премиум'),
    ('Склад'),
    ('Садовый участок'),
    ('Загородный дом')
ON CONFLICT DO NOTHING;

-- ----------------------------------------------------------------
-- Начальный администратор
-- Логин: admin  Пароль: Admin123
-- Хеш BCrypt сгенерирован заранее (cost=11)
-- ----------------------------------------------------------------
INSERT INTO users (login, password_hash, role_id, is_blocked, is_first_login)
VALUES (
    'admin',
    '$2a$11$KzTB7q4YOB4n0lBfmTWVCuoXV3rqI4lLpB.P8z9JZUWqN3KUvEPxu',
    1, FALSE, FALSE
)
ON CONFLICT DO NOTHING;

-- ================================================================
-- ОБЪЕКТЫ ИЗ ФАЙЛА «Список объектов.xlsx»
-- ================================================================

INSERT INTO properties (address, owner_name, owner_phone, category_id, status_id) VALUES
('улица Гагарина, дом 23, кв. 14',          'Шевченко Ольга Викторовна',        '89287878123',
 (SELECT id FROM property_categories WHERE name='Квартира 2-комнатная'),
 (SELECT id FROM property_statuses    WHERE name='Свободен')),

('4-й Парковый проезд, дом 45, кв. 67',     'Мазалова Ирина Львовна',           '89185647218',
 (SELECT id FROM property_categories WHERE name='Квартира 2-комнатная'),
 (SELECT id FROM property_statuses    WHERE name='Занят')),

('Цветочная улица, дом 51, кв. 48',         'Семеняка Юрий Геннадьевич',        '89684512323',
 (SELECT id FROM property_categories WHERE name='Квартира 2-комнатная'),
 (SELECT id FROM property_statuses    WHERE name='Свободен')),

('улица Талалихина, дом 49, кв. 44',        'Савельев Олег Иванович',           '89287815445',
 (SELECT id FROM property_categories WHERE name='Квартира 2-комнатная'),
 (SELECT id FROM property_statuses    WHERE name='Занят')),

('улица Ивана Франко, дом 41, кв. 72',      'Габиец Игорь Леонидович',          '89185548899',
 (SELECT id FROM property_categories WHERE name='Квартира 2-комнатная'),
 (SELECT id FROM property_statuses    WHERE name='Занят')),

('Изумрудная улица, дом 56, кв. 3',         'Бунин Эдуард Михайлович',          '89623124785',
 (SELECT id FROM property_categories WHERE name='Квартира 2-комнатная'),
 (SELECT id FROM property_statuses    WHERE name='Занят')),

('улица 8-го Марта, дом 5, кв. 11',         'Бахшиев Павел Иннокентьевич',      '89286682661',
 (SELECT id FROM property_categories WHERE name='Квартира 3-комнатная'),
 (SELECT id FROM property_statuses    WHERE name='Занят')),

('Фестивальная улица, дом 34, кв. 78',      'Байчорова Агата Рустамовна',       '89643324574',
 (SELECT id FROM property_categories WHERE name='Квартира 3-комнатная'),
 (SELECT id FROM property_statuses    WHERE name='Занят')),

('Яблоневая улица, дом 1, квартира 134',    'Тюренкова Наталья Сергеевна',      '89629987214',
 (SELECT id FROM property_categories WHERE name='Квартира 3-комнатная'),
 (SELECT id FROM property_statuses    WHERE name='Свободен')),

('улица Гайдара, дом 16, кв. 45',           'Александров Петр Константинович',  '89187575654',
 (SELECT id FROM property_categories WHERE name='Квартира 3-комнатная'),
 (SELECT id FROM property_statuses    WHERE name='Занят')),

('улица Гагарина, дом 78, кв. 22',          'Мазалова Ольга Николаевна',        '89183269681',
 (SELECT id FROM property_categories WHERE name='Квартира 3-комнатная'),
 (SELECT id FROM property_statuses    WHERE name='Свободен')),

('Ударная улица, дом 2',                    'Лапшин Виктор Романович',          '89180070523',
 (SELECT id FROM property_categories WHERE name='Частное домовладение'),
 (SELECT id FROM property_statuses    WHERE name='Занят')),

('Хвойная улица, дом 7',                    'Гусев Семен Петрович',             '89188601163',
 (SELECT id FROM property_categories WHERE name='Частное домовладение'),
 (SELECT id FROM property_statuses    WHERE name='Свободен')),

('Сабуровская улица, дом 3',                'Гладилина Вера Михайловна',        '89629659651',
 (SELECT id FROM property_categories WHERE name='Частное домовладение'),
 (SELECT id FROM property_statuses    WHERE name='Свободен')),

('Фестивальная улица, дом 17',              'Лукин Илья Федорович',             '89634568714',
 (SELECT id FROM property_categories WHERE name='Частное домовладение'),
 (SELECT id FROM property_statuses    WHERE name='Занят')),

('Юбилейная улица, дом 23, оф. 4',          'Петров Станислав Игоревич',        '89189187845',
 (SELECT id FROM property_categories WHERE name='Офис бюджет'),
 (SELECT id FROM property_statuses    WHERE name='Свободен')),

('Набережная улица, дом 19, оф. 3',         'Филь Марина Федоровна',            '89694545788',
 (SELECT id FROM property_categories WHERE name='Офис стандарт'),
 (SELECT id FROM property_statuses    WHERE name='Занят')),

('улица Максима Горького, дом 36, оф. 12',  'Михайлов Игорь Вадимович',         '879845755',
 (SELECT id FROM property_categories WHERE name='Офис стандарт'),
 (SELECT id FROM property_statuses    WHERE name='Занят')),

('улица Максима Горького, дом 36, оф. 5',   'Масюк Динара Викторовна',          '89567124523',
 (SELECT id FROM property_categories WHERE name='Офис стандарт'),
 (SELECT id FROM property_statuses    WHERE name='Занят')),

('улица Желобинского, дом 29, оф. 52',      'Мартыненко Александр Сергеевич',   '89183215428',
 (SELECT id FROM property_categories WHERE name='Офис стандарт'),
 (SELECT id FROM property_statuses    WHERE name='Свободен')),

('Вагоностроительная улица, дом 61',        'Устьянцева Анна Станиславовна',    '89387511119',
 (SELECT id FROM property_categories WHERE name='Офис стандарт'),
 (SELECT id FROM property_statuses    WHERE name='Занят')),

('улица Щорса, строение 12',                'Антоненко Дмитрий Игоревич',       '89014674141',
 (SELECT id FROM property_categories WHERE name='Офис премиум'),
 (SELECT id FROM property_statuses    WHERE name='Занят')),

('Фабричная улица, строение 22',            'Любяшева Галина Аркадьевна',       '89625674581',
 (SELECT id FROM property_categories WHERE name='Склад'),
 (SELECT id FROM property_statuses    WHERE name='Занят')),

('СНТ "Зоотехник", участок 66',             'Захарящев Денис Сергеевич',        '89282783331',
 (SELECT id FROM property_categories WHERE name='Садовый участок'),
 (SELECT id FROM property_statuses    WHERE name='Свободен')),

('Панфиловский проезд, дом 1',              'Третьяк Ярослава Викторовна',      '89186689458',
 (SELECT id FROM property_categories WHERE name='Загородный дом'),
 (SELECT id FROM property_statuses    WHERE name='Свободен'))

ON CONFLICT DO NOTHING;

-- ================================================================
-- ЗАПРОС: ПРОЦЕНТ ЗАГРУЗКИ ПОМЕЩЕНИЙ (Модуль 2)
-- Формула: сумма арендованных дней / (365 * кол-во всех объектов) * 100
-- ================================================================
/*
SELECT
    ROUND(
        100.0 *
        COALESCE(SUM(
            EXTRACT(DAY FROM (
                COALESCE(l.end_date, CURRENT_DATE) - l.start_date
            ))
        ), 0)
        /
        NULLIF((365.0 * (SELECT COUNT(*) FROM properties)), 0),
        2
    ) AS occupancy_percent
FROM leases l;
*/
