-- Выберите BazaUchetDev в SSMS. Скрипт устанавливает схему в пустую базу
-- или добавляет модуль подготовительных курсов к существующей схеме проекта.
SET NOCOUNT ON;

IF DB_NAME() <> N'BazaUchetDev'
    THROW 50000, N'Выберите базу BazaUchetDev в списке баз данных окна запроса.', 1;

IF @@TRANCOUNT <> 0 OR (2 & @@OPTIONS) = 2
    THROW 50001, N'Запустите скрипт в новом окне запроса SSMS.', 1;

SET XACT_ABORT ON;

BEGIN TRY
    BEGIN TRANSACTION;

    IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE is_ms_shipped = 0)
    BEGIN
        CREATE TABLE dbo.[Подразделения]
        (
            ID int IDENTITY PRIMARY KEY,
            [Название] nvarchar(200) NOT NULL
        );

        CREATE TABLE dbo.[ГодыНабора]
        (
            ID int IDENTITY PRIMARY KEY,
            [Год] int NOT NULL,
            [Активен] bit NOT NULL
        );

        CREATE TABLE dbo.[Программы обучения]
        (
            ID int IDENTITY PRIMARY KEY,
            [Название] nvarchar(200) NOT NULL,
            [ПодразделениеId] int NOT NULL REFERENCES dbo.[Подразделения](ID),
            [ГодНабораId] int NOT NULL REFERENCES dbo.[ГодыНабора](ID)
        );

        CREATE TABLE dbo.[Профили]
        (
            ID int IDENTITY PRIMARY KEY,
            [Название] nvarchar(200) NOT NULL,
            [НаправлениеId] int NOT NULL REFERENCES dbo.[Программы обучения](ID)
        );

        CREATE TABLE dbo.[Конкурсы]
        (
            ID int IDENTITY PRIMARY KEY,
            [ГодНабораId] int NOT NULL REFERENCES dbo.[ГодыНабора](ID),
            [НаправлениеId] int NOT NULL REFERENCES dbo.[Программы обучения](ID),
            [ПрофильId] int NULL REFERENCES dbo.[Профили](ID),
            [ФормаОбучения] nvarchar(40) NOT NULL,
            [Основание] nvarchar(40) NOT NULL
        );

        CREATE TABLE dbo.[Гражданство]
        (
            ID int IDENTITY PRIMARY KEY,
            [Название] nvarchar(200) NOT NULL
        );

        CREATE TABLE dbo.[ЯзыкиИзучения]
        (
            ID int IDENTITY PRIMARY KEY,
            [Название] nvarchar(200) NOT NULL
        );

        CREATE TABLE dbo.[ТипыУчебныхЗаведений]
        (
            ID int IDENTITY PRIMARY KEY,
            [Название] nvarchar(200) NOT NULL
        );

        CREATE TABLE dbo.[ВидыОбразования]
        (
            ID int IDENTITY PRIMARY KEY,
            [Название] nvarchar(200) NOT NULL
        );

        -- Коды групп 1, 2 и 3 используются в формах выбора документов.
        CREATE TABLE dbo.[ТипДокументов]
        (
            ID int PRIMARY KEY,
            [Название] nvarchar(200) NOT NULL
        );

        CREATE TABLE dbo.[ВидыДокументов]
        (
            ID int IDENTITY PRIMARY KEY,
            [Название] nvarchar(200) NOT NULL,
            [ТипДокументаId] int NOT NULL REFERENCES dbo.[ТипДокументов](ID)
        );

        CREATE TABLE dbo.[КладрРегионы]
        (
            ID int IDENTITY PRIMARY KEY,
            [Название] nvarchar(200) NOT NULL
        );

        CREATE TABLE dbo.[КладрНаселенныеПункты]
        (
            ID int IDENTITY PRIMARY KEY,
            [Название] nvarchar(200) NOT NULL,
            [РегионId] int NOT NULL REFERENCES dbo.[КладрРегионы](ID)
        );

        CREATE TABLE dbo.[КладрУлицы]
        (
            ID int IDENTITY PRIMARY KEY,
            [Название] nvarchar(200) NOT NULL,
            [НаселенныйПунктId] int NOT NULL REFERENCES dbo.[КладрНаселенныеПункты](ID)
        );

        CREATE TABLE dbo.[Студенты]
        (
            ID int IDENTITY PRIMARY KEY,
            -- Карточку можно завести до выбора программы обучения.
            ProgramId int NULL REFERENCES dbo.[Программы обучения](ID),
            [Фамилия] nvarchar(100) NOT NULL,
            [Имя] nvarchar(100) NOT NULL,
            [Отчество] nvarchar(100) NULL,
            [Полное_имя] AS LTRIM(RTRIM(CONCAT([Фамилия], N' ', [Имя], N' ', [Отчество]))),
            [ДатаРождения] date NOT NULL,
            [Пол] nvarchar(40) NOT NULL,
            [Снилс] nvarchar(32) NULL,
            [Email] nvarchar(254) NULL,
            [EmailПодтвержден] bit NOT NULL DEFAULT (0),
            [ГражданствоId] int NOT NULL REFERENCES dbo.[Гражданство](ID),
            [НомерДела] nvarchar(50) NULL,
            [Телефон] nvarchar(40) NOT NULL,
            [МестоРождения] nvarchar(250) NOT NULL,
            [Заметки] nvarchar(max) NULL,
            [Иностранец] bit NOT NULL DEFAULT (0),
            [Регион] nvarchar(200) NULL,
            [Город] nvarchar(200) NULL,
            [Улица] nvarchar(200) NULL,
            [Дом] nvarchar(50) NULL,
            [Литера] nvarchar(20) NULL,
            [Квартира] nvarchar(50) NULL,
            [ВводАдресаЧерезКладр] bit NOT NULL DEFAULT (0),
            [СовпадаетСПропиской] bit NOT NULL DEFAULT (0),
            [РегионФакт] nvarchar(200) NULL,
            [ГородФакт] nvarchar(200) NULL,
            [УлицаФакт] nvarchar(200) NULL,
            [ДомФакт] nvarchar(50) NULL,
            [ЛитераФакт] nvarchar(20) NULL,
            [КвартираФакт] nvarchar(50) NULL,
            [ВводАдресаЧерезКладрФакт] bit NOT NULL DEFAULT (0)
        );

        CREATE TABLE dbo.[ДокументыЛичности]
        (
            ID int IDENTITY PRIMARY KEY,
            [СтудентId] int NOT NULL REFERENCES dbo.[Студенты](ID),
            [ВидДокументаId] int NOT NULL REFERENCES dbo.[ВидыДокументов](ID),
            [Серия] nvarchar(40) NULL,
            [Номер] nvarchar(60) NULL,
            [ДатаВыдачи] date NULL,
            [КемВыдан] nvarchar(250) NULL,
            [КодПодразделения] nvarchar(30) NULL,
            [МестоВыдачи] nvarchar(250) NULL,
            [Статус] tinyint NOT NULL CHECK ([Статус] BETWEEN 1 AND 3)
        );

        CREATE TABLE dbo.[ДокументыОбОбразовании]
        (
            ID int IDENTITY PRIMARY KEY,
            [СтудентId] int NOT NULL REFERENCES dbo.[Студенты](ID),
            [ВидДокументаId] int NULL REFERENCES dbo.[ВидыДокументов](ID),
            [Учреждение] nvarchar(250) NULL,
            [ТипУчебногоЗаведенияId] int NULL REFERENCES dbo.[ТипыУчебныхЗаведений](ID),
            [СтранаId] int NULL REFERENCES dbo.[Гражданство](ID),
            [ЯзыкId] int NULL REFERENCES dbo.[ЯзыкиИзучения](ID),
            [ВидОбразованияId] int NULL REFERENCES dbo.[ВидыОбразования](ID),
            [Серия] nvarchar(40) NULL,
            [Номер] nvarchar(60) NULL,
            [ДатаВыдачи] date NULL,
            [Статус] tinyint NOT NULL CHECK ([Статус] BETWEEN 1 AND 3)
        );

        CREATE TABLE dbo.[ДокументыАбитуриента]
        (
            ID int IDENTITY PRIMARY KEY,
            [СтудентId] int NOT NULL REFERENCES dbo.[Студенты](ID),
            [ВидДокументаId] int NOT NULL REFERENCES dbo.[ВидыДокументов](ID),
            [Серия] nvarchar(40) NULL,
            [Номер] nvarchar(60) NULL,
            [ДатаВыдачи] date NULL,
            [Статус] tinyint NOT NULL CHECK ([Статус] BETWEEN 1 AND 3)
        );

        CREATE TABLE dbo.[СемьяСтудента]
        (
            ID int IDENTITY PRIMARY KEY,
            [СтудентId] int NOT NULL REFERENCES dbo.[Студенты](ID),
            [Роль] nvarchar(40) NOT NULL,
            [Фамилия] nvarchar(100) NOT NULL,
            [Имя] nvarchar(100) NOT NULL,
            [Отчество] nvarchar(100) NULL,
            [Телефон] nvarchar(40) NULL,
            [ГражданствоId] int NULL REFERENCES dbo.[Гражданство](ID),
            [ВидДокументаId] int NULL REFERENCES dbo.[ВидыДокументов](ID),
            [Серия] nvarchar(40) NULL,
            [Номер] nvarchar(60) NULL,
            [КемВыдан] nvarchar(250) NULL,
            [ДатаВыдачи] date NULL,
            [КодПодразделения] nvarchar(30) NULL,
            [МестоРождения] nvarchar(250) NULL,
            [Снилс] nvarchar(32) NULL,
            [Инн] nvarchar(20) NULL,
            [Регион] nvarchar(200) NULL,
            [Город] nvarchar(200) NULL,
            [Улица] nvarchar(200) NULL,
            [Дом] nvarchar(50) NULL,
            [Литера] nvarchar(20) NULL,
            [Квартира] nvarchar(50) NULL,
            [ВводАдресаЧерезКладр] bit NOT NULL DEFAULT (0),
            [СовпадаетСПропиской] bit NOT NULL DEFAULT (0),
            [РегионФакт] nvarchar(200) NULL,
            [ГородФакт] nvarchar(200) NULL,
            [УлицаФакт] nvarchar(200) NULL,
            [ДомФакт] nvarchar(50) NULL,
            [ЛитераФакт] nvarchar(20) NULL,
            [КвартираФакт] nvarchar(50) NULL,
            [ВводАдресаЧерезКладрФакт] bit NOT NULL DEFAULT (0)
        );

        INSERT INTO dbo.[Гражданство] ([Название]) VALUES (N'Российская Федерация');
        INSERT INTO dbo.[ЯзыкиИзучения] ([Название]) VALUES (N'Английский');
        INSERT INTO dbo.[ТипыУчебныхЗаведений] ([Название]) VALUES (N'Школа'), (N'Колледж');
        INSERT INTO dbo.[ВидыОбразования] ([Название])
        VALUES (N'Среднее общее'), (N'Среднее профессиональное');

        INSERT INTO dbo.[ТипДокументов] (ID, [Название])
        VALUES
            (1, N'Документы, удостоверяющие личность'),
            (2, N'Документы об образовании'),
            (3, N'Документы абитуриента');

        INSERT INTO dbo.[ВидыДокументов] ([Название], [ТипДокументаId])
        VALUES
            (N'Паспорт', 1),
            (N'Аттестат', 2),
            (N'Диплом', 2),
            (N'Заявление о приёме', 3);
    END;

    IF OBJECT_ID(N'dbo.Студенты', N'U') IS NULL
        OR OBJECT_ID(N'dbo.Конкурсы', N'U') IS NULL
        OR OBJECT_ID(N'dbo.ВидыДокументов', N'U') IS NULL
        THROW 50002, N'Выбранная база не соответствует исходной схеме проекта.', 1;

    DECLARE @CourseTableCount int = (
        SELECT COUNT(*)
        FROM sys.tables
        WHERE schema_id = SCHEMA_ID(N'dbo')
            AND name IN (N'ПодготовительныеКурсы', N'ЗаявкиНаКурсы', N'КурсыЗаявки')
    );

    IF @CourseTableCount = 0
    BEGIN
        CREATE TABLE dbo.[ПодготовительныеКурсы]
        (
            ID int IDENTITY PRIMARY KEY,
            [Название] nvarchar(200) NOT NULL UNIQUE
        );

        CREATE TABLE dbo.[ЗаявкиНаКурсы]
        (
            ID int IDENTITY PRIMARY KEY,
            [СтудентId] int NOT NULL REFERENCES dbo.[Студенты](ID),
            [ДатаСоздания] datetime2(0) NOT NULL DEFAULT (SYSDATETIME()),
            [Статус] nvarchar(20) NOT NULL DEFAULT (N'Новая')
                CHECK ([Статус] IN (N'Новая', N'В обработке', N'Подтверждена'))
        );

        CREATE TABLE dbo.[КурсыЗаявки]
        (
            [ЗаявкаId] int NOT NULL REFERENCES dbo.[ЗаявкиНаКурсы](ID),
            [КурсId] int NOT NULL,
            PRIMARY KEY ([ЗаявкаId], [КурсId]),
            CONSTRAINT [FK_КурсыЗаявки_ПодготовительныеКурсы]
                FOREIGN KEY ([КурсId]) REFERENCES dbo.[ПодготовительныеКурсы](ID)
                ON DELETE NO ACTION
        );

        CREATE INDEX [IX_ЗаявкиНаКурсы_СтудентId] ON dbo.[ЗаявкиНаКурсы] ([СтудентId]);
        CREATE INDEX [IX_КурсыЗаявки_КурсId] ON dbo.[КурсыЗаявки] ([КурсId]);

        INSERT INTO dbo.[ПодготовительныеКурсы] ([Название])
        VALUES (N'Математика'), (N'Русский язык'), (N'Физика'), (N'Информатика'),
            (N'Химия'), (N'Обществознание'), (N'История');
    END
    ELSE IF @CourseTableCount <> 3
        THROW 50003, N'Обнаружены только некоторые таблицы модуля курсов. Проверьте схему базы.', 1;

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0
        ROLLBACK TRANSACTION;
    THROW;
END CATCH;

SELECT
    DB_NAME() AS [База данных],
    (SELECT COUNT(*) FROM sys.tables WHERE is_ms_shipped = 0) AS [Таблиц],
    (SELECT COUNT(*) FROM dbo.[Студенты]) AS [Карточек абитуриентов];
