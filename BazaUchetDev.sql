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
            [МестоВыдачи] nvarchar(250) NULL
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
            [ДатаВыдачи] date NULL
        );

        CREATE TABLE dbo.[ДокументыАбитуриента]
        (
            ID int IDENTITY PRIMARY KEY,
            [СтудентId] int NOT NULL REFERENCES dbo.[Студенты](ID),
            [ВидДокументаId] int NOT NULL REFERENCES dbo.[ВидыДокументов](ID),
            [Серия] nvarchar(40) NULL,
            [Номер] nvarchar(60) NULL,
            [ДатаВыдачи] date NULL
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

        INSERT INTO dbo.[Гражданство] ([Название])
        VALUES
            (N'Российская Федерация'), (N'Беларусь'), (N'Казахстан'), (N'Узбекистан'),
            (N'Таджикистан'), (N'Киргизия'), (N'Армения'), (N'Азербайджан'), (N'Молдова');
        INSERT INTO dbo.[ЯзыкиИзучения] ([Название])
        VALUES (N'Английский'), (N'Немецкий'), (N'Французский'), (N'Русский');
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
            (N'Паспорт иностранного гражданина', 1),
            (N'Свидетельство о рождении', 1),
            (N'Аттестат', 2),
            (N'Диплом', 2),
            (N'Заявление о приёме', 3);
    END;

    IF OBJECT_ID(N'dbo.Студенты', N'U') IS NULL
        OR OBJECT_ID(N'dbo.ВидыДокументов', N'U') IS NULL
        THROW 50002, N'Выбранная база не соответствует исходной схеме проекта.', 1;

    DECLARE @LegacyCourses bit = IIF(OBJECT_ID(N'dbo.ПодготовительныеКурсы', N'U') IS NULL, 0, 1);
    DECLARE @NewApplications bit = IIF(OBJECT_ID(N'dbo.ЗаявкиНаКурсы', N'U') IS NULL, 1, 0);
    IF (@LegacyCourses = 1 AND (@NewApplications = 1 OR COL_LENGTH(N'dbo.ЗаявкиНаКурсы', N'НаправлениеId') IS NOT NULL))
        OR (@LegacyCourses = 0 AND @NewApplications = 0 AND COL_LENGTH(N'dbo.ЗаявкиНаКурсы', N'НаправлениеId') IS NULL)
        THROW 50003, N'Обнаружена неполная схема заявлений. Проверьте выбранную базу.', 1;

    DECLARE @VshteId int = (
        SELECT MIN(ID) FROM dbo.[Подразделения] WITH (UPDLOCK, HOLDLOCK) WHERE [Название] = N'ВШТЭ'
    );
    IF @VshteId IS NULL
    BEGIN
        INSERT INTO dbo.[Подразделения] ([Название]) VALUES (N'ВШТЭ');
        SET @VshteId = CONVERT(int, SCOPE_IDENTITY());
    END;

    IF OBJECT_ID(N'dbo.Предметы', N'U') IS NULL
    BEGIN
        CREATE TABLE dbo.[Предметы]
        (
            ID int IDENTITY PRIMARY KEY,
            [Название] nvarchar(200) NOT NULL UNIQUE
        );

        INSERT INTO dbo.[Предметы] ([Название])
        VALUES (N'Математика'), (N'Русский язык'), (N'Физика'), (N'Информатика'),
            (N'Химия'), (N'Обществознание'), (N'История'), (N'Литература');
    END;

    IF OBJECT_ID(N'dbo.ПредметыНаправлений', N'U') IS NULL
    BEGIN
        CREATE TABLE dbo.[ПредметыНаправлений]
        (
            [НаправлениеId] int NOT NULL REFERENCES dbo.[Программы обучения](ID) ON DELETE CASCADE,
            [ПредметId] int NOT NULL REFERENCES dbo.[Предметы](ID),
            PRIMARY KEY ([НаправлениеId], [ПредметId])
        );
    END;

    IF @LegacyCourses = 1 OR @NewApplications = 1
    BEGIN
        DECLARE @YearId int = (
            SELECT TOP (1) ID FROM dbo.[ГодыНабора] ORDER BY [Активен] DESC, [Год] DESC, ID
        );
        IF @YearId IS NULL
        BEGIN
            INSERT INTO dbo.[ГодыНабора] ([Год], [Активен]) VALUES (YEAR(SYSDATETIME()), 1);
            SET @YearId = CONVERT(int, SCOPE_IDENTITY());
        END;

        CREATE TABLE #CourseDirections
        (
            [КурсId] int PRIMARY KEY,
            [НаправлениеId] int NOT NULL UNIQUE
        );
        CREATE TABLE #CourseScores
        (
            [ЗаявкаId] int NOT NULL,
            [НаправлениеId] int NOT NULL,
            [ПредметId] int NOT NULL,
            [Балл] tinyint NOT NULL,
            PRIMARY KEY ([ЗаявкаId], [ПредметId])
        );

        IF @LegacyCourses = 1
        BEGIN
            EXEC sys.sp_executesql N'
                INSERT INTO dbo.[Программы обучения] ([Название], [ПодразделениеId], [ГодНабораId])
                SELECT к.[Название], @department, @year
                FROM dbo.[ПодготовительныеКурсы] к WITH (TABLOCKX, HOLDLOCK)
                WHERE NOT EXISTS (
                    SELECT 1 FROM dbo.[Программы обучения] н WITH (UPDLOCK, HOLDLOCK)
                    WHERE н.[Название] = к.[Название] AND н.[ПодразделениеId] = @department
                        AND н.[ГодНабораId] = @year
                );

                INSERT INTO #CourseDirections ([КурсId], [НаправлениеId])
                SELECT к.ID, н.ID
                FROM dbo.[ПодготовительныеКурсы] к
                JOIN dbo.[Программы обучения] н ON н.[Название] = к.[Название]
                    AND н.[ПодразделениеId] = @department AND н.[ГодНабораId] = @year;',
                N'@department int, @year int', @VshteId, @YearId;

            IF OBJECT_ID(N'dbo.ПредметыКурсов', N'U') IS NOT NULL
                EXEC sys.sp_executesql N'
                    INSERT INTO dbo.[ПредметыНаправлений] ([НаправлениеId], [ПредметId])
                    SELECT н.[НаправлениеId], п.[ПредметId]
                    FROM dbo.[ПредметыКурсов] п WITH (TABLOCKX, HOLDLOCK)
                    JOIN #CourseDirections н ON н.[КурсId] = п.[КурсId]
                    WHERE NOT EXISTS (
                        SELECT 1 FROM dbo.[ПредметыНаправлений] нп
                        WHERE нп.[НаправлениеId] = н.[НаправлениеId] AND нп.[ПредметId] = п.[ПредметId]
                    );';
            ELSE
                EXEC sys.sp_executesql N'
                    INSERT INTO dbo.[ПредметыНаправлений] ([НаправлениеId], [ПредметId])
                    SELECT н.[НаправлениеId], п.ID
                    FROM #CourseDirections н
                    JOIN dbo.[ПодготовительныеКурсы] к ON к.ID = н.[КурсId]
                    JOIN dbo.[Предметы] п ON п.[Название] = к.[Название]
                    WHERE NOT EXISTS (
                        SELECT 1 FROM dbo.[ПредметыНаправлений] нп
                        WHERE нп.[НаправлениеId] = н.[НаправлениеId] AND нп.[ПредметId] = п.ID
                    );';

            IF OBJECT_ID(N'dbo.БаллыИспытаний', N'U') IS NOT NULL
                EXEC sys.sp_executesql N'
                    INSERT INTO #CourseScores ([ЗаявкаId], [НаправлениеId], [ПредметId], [Балл])
                    SELECT б.[ЗаявкаId], н.[НаправлениеId], б.[ПредметId], б.[Балл]
                    FROM dbo.[БаллыИспытаний] б WITH (TABLOCKX, HOLDLOCK)
                    LEFT JOIN #CourseDirections н ON н.[КурсId] = б.[КурсId];';

            ALTER TABLE dbo.[ЗаявкиНаКурсы] ADD [НаправлениеId] int NULL;
            IF COL_LENGTH(N'dbo.ЗаявкиНаКурсы', N'КурсId') IS NOT NULL
            BEGIN
                EXEC sys.sp_executesql N'
                    UPDATE з SET [НаправлениеId] = н.[НаправлениеId]
                    FROM dbo.[ЗаявкиНаКурсы] з
                    JOIN #CourseDirections н ON н.[КурсId] = з.[КурсId];

                    DROP TABLE IF EXISTS dbo.[БаллыИспытаний];
                    ALTER TABLE dbo.[ЗаявкиНаКурсы] DROP CONSTRAINT
                        [FK_ЗаявкиНаКурсы_ПодготовительныеКурсы], [UQ_ЗаявкиНаКурсы_Курс];
                    DROP INDEX [IX_ЗаявкиНаКурсы_КурсId] ON dbo.[ЗаявкиНаКурсы];
                    ALTER TABLE dbo.[ЗаявкиНаКурсы] DROP COLUMN [КурсId];';
            END
            ELSE IF OBJECT_ID(N'dbo.КурсыЗаявки', N'U') IS NOT NULL
            BEGIN
                ALTER TABLE dbo.[ЗаявкиНаКурсы] ADD
                    [Внебюджет] bit NOT NULL CONSTRAINT [DF_ЗаявкиНаКурсы_Внебюджет] DEFAULT (1);

                EXEC sys.sp_executesql N'
                    -- В старой схеме у заявления могло быть несколько курсов.
                    UPDATE з SET [НаправлениеId] = н.[НаправлениеId]
                    FROM dbo.[ЗаявкиНаКурсы] з
                    CROSS APPLY (
                        SELECT MIN(с.[КурсId]) AS [КурсId]
                        FROM dbo.[КурсыЗаявки] с WITH (TABLOCKX, HOLDLOCK) WHERE с.[ЗаявкаId] = з.ID
                    ) первый
                    JOIN #CourseDirections н ON н.[КурсId] = первый.[КурсId];

                    INSERT INTO dbo.[ЗаявкиНаКурсы] ([СтудентId], [ДатаСоздания], [Статус], [НаправлениеId])
                    SELECT з.[СтудентId], з.[ДатаСоздания], з.[Статус], н.[НаправлениеId]
                    FROM dbo.[КурсыЗаявки] с
                    JOIN dbo.[ЗаявкиНаКурсы] з ON з.ID = с.[ЗаявкаId]
                    JOIN #CourseDirections н ON н.[КурсId] = с.[КурсId]
                    WHERE н.[НаправлениеId] <> з.[НаправлениеId];

                    DROP TABLE dbo.[КурсыЗаявки];';
                EXEC sys.sp_executesql N'
                    ALTER TABLE dbo.[ЗаявкиНаКурсы] ADD CONSTRAINT [UQ_ЗаявкиНаКурсы_Договор]
                        UNIQUE (ID, [СтудентId], [Внебюджет]);';
            END
            ELSE
                THROW 50004, N'Не найдены прежние связи заявлений с курсами.', 1;

            EXEC sys.sp_executesql N'
                IF EXISTS (SELECT 1 FROM dbo.[ЗаявкиНаКурсы] WHERE [НаправлениеId] IS NULL)
                    THROW 50005, N''Есть заявление без соответствующего направления. Обновление отменено.'', 1;

                ALTER TABLE dbo.[ЗаявкиНаКурсы] ALTER COLUMN [НаправлениеId] int NOT NULL;
                ALTER TABLE dbo.[ЗаявкиНаКурсы] ADD
                    CONSTRAINT [FK_ЗаявкиНаКурсы_Направления]
                        FOREIGN KEY ([НаправлениеId]) REFERENCES dbo.[Программы обучения](ID) ON DELETE NO ACTION,
                    CONSTRAINT [UQ_ЗаявкиНаКурсы_Направление] UNIQUE (ID, [НаправлениеId]);

                DROP TABLE IF EXISTS dbo.[ПредметыКурсов];
                DROP TABLE dbo.[ПодготовительныеКурсы];';
        END
        ELSE
        BEGIN
            CREATE TABLE dbo.[ЗаявкиНаКурсы]
            (
                ID int IDENTITY PRIMARY KEY,
                [СтудентId] int NOT NULL REFERENCES dbo.[Студенты](ID),
                [ДатаСоздания] datetime2(0) NOT NULL DEFAULT (SYSDATETIME()),
                [НаправлениеId] int NOT NULL,
                [Внебюджет] bit NOT NULL CONSTRAINT [DF_ЗаявкиНаКурсы_Внебюджет] DEFAULT (1),
                CONSTRAINT [FK_ЗаявкиНаКурсы_Направления]
                    FOREIGN KEY ([НаправлениеId]) REFERENCES dbo.[Программы обучения](ID) ON DELETE NO ACTION,
                CONSTRAINT [UQ_ЗаявкиНаКурсы_Договор] UNIQUE (ID, [СтудентId], [Внебюджет]),
                CONSTRAINT [UQ_ЗаявкиНаКурсы_Направление] UNIQUE (ID, [НаправлениеId])
            );

            CREATE INDEX [IX_ЗаявкиНаКурсы_СтудентId] ON dbo.[ЗаявкиНаКурсы] ([СтудентId]);

            INSERT INTO dbo.[Программы обучения] ([Название], [ПодразделениеId], [ГодНабораId])
            SELECT п.[Название], @VshteId, @YearId
            FROM dbo.[Предметы] п
            WHERE п.[Название] IN (N'Математика', N'Русский язык', N'Физика', N'Информатика',
                N'Химия', N'Обществознание', N'История')
                AND NOT EXISTS (
                    SELECT 1 FROM dbo.[Программы обучения] н
                    WHERE н.[Название] = п.[Название] AND н.[ПодразделениеId] = @VshteId
                        AND н.[ГодНабораId] = @YearId
                );

            INSERT INTO dbo.[ПредметыНаправлений] ([НаправлениеId], [ПредметId])
            SELECT н.ID, п.ID
            FROM dbo.[Программы обучения] н
            JOIN dbo.[Предметы] п ON п.[Название] = н.[Название]
            WHERE н.[ПодразделениеId] = @VshteId AND н.[ГодНабораId] = @YearId
                AND NOT EXISTS (
                    SELECT 1 FROM dbo.[ПредметыНаправлений] нп
                    WHERE нп.[НаправлениеId] = н.ID AND нп.[ПредметId] = п.ID
                );
        END;

        EXEC sys.sp_executesql N'
            CREATE INDEX [IX_ЗаявкиНаКурсы_НаправлениеId] ON dbo.[ЗаявкиНаКурсы] ([НаправлениеId]);

            CREATE TABLE dbo.[БаллыИспытаний]
            (
                [ЗаявкаId] int NOT NULL,
                [НаправлениеId] int NOT NULL,
                [ПредметId] int NOT NULL,
                [Балл] tinyint NOT NULL CHECK ([Балл] BETWEEN 0 AND 100),
                PRIMARY KEY ([ЗаявкаId], [ПредметId]),
                CONSTRAINT [FK_БаллыИспытаний_Заявки]
                    FOREIGN KEY ([ЗаявкаId], [НаправлениеId]) REFERENCES dbo.[ЗаявкиНаКурсы](ID, [НаправлениеId]),
                CONSTRAINT [FK_БаллыИспытаний_ПредметыНаправлений]
                    FOREIGN KEY ([НаправлениеId], [ПредметId]) REFERENCES dbo.[ПредметыНаправлений]([НаправлениеId], [ПредметId])
            );

            INSERT INTO dbo.[БаллыИспытаний] ([ЗаявкаId], [НаправлениеId], [ПредметId], [Балл])
            SELECT [ЗаявкаId], [НаправлениеId], [ПредметId], [Балл] FROM #CourseScores;';

        DROP TABLE #CourseScores, #CourseDirections;
    END;

    IF OBJECT_ID(N'dbo.Сметы', N'U') IS NULL
    BEGIN
        CREATE TABLE dbo.[Сметы]
        (
            ID int IDENTITY PRIMARY KEY,
            [Код] nvarchar(20) NOT NULL UNIQUE,
            [Название] nvarchar(200) NOT NULL
        );

        INSERT INTO dbo.[Сметы] ([Код], [Название])
        VALUES (N'01', N'Оплата учёбы'), (N'02', N'Подготовительные курсы'), (N'03', N'Интенсивная подготовка');
    END;

    IF OBJECT_ID(N'dbo.ДоговорыНаКурсы', N'U') IS NULL
    BEGIN
        ALTER TABLE dbo.[СемьяСтудента] ADD
            CONSTRAINT [UQ_СемьяСтудента_Карточка] UNIQUE ([СтудентId], ID);

        EXEC sys.sp_executesql N'
            CREATE TABLE dbo.[ДоговорыНаКурсы]
            (
                [ЗаявкаId] int PRIMARY KEY,
                [СтудентId] int NOT NULL,
                [Внебюджет] bit NOT NULL DEFAULT (1) CHECK ([Внебюджет] = 1),
                [Номер] nvarchar(50) NULL,
                [Дата] date NULL,
                [СметаId] int NULL REFERENCES dbo.[Сметы](ID),
                [ТипЗаказчика] tinyint NOT NULL CHECK ([ТипЗаказчика] BETWEEN 0 AND 2),
                [РодительId] int NULL,
                [Наименование] nvarchar(250) NULL,
                [ИНН] nvarchar(12) NULL,
                [КПП] nvarchar(9) NULL,
                [ОГРН] nvarchar(13) NULL,
                [ЮридическийАдрес] nvarchar(300) NULL,
                [РасчётныйСчёт] nvarchar(20) NULL,
                [БИК] nvarchar(9) NULL,
                CONSTRAINT [FK_ДоговорыНаКурсы_Заявки]
                    FOREIGN KEY ([ЗаявкаId], [СтудентId], [Внебюджет])
                    REFERENCES dbo.[ЗаявкиНаКурсы](ID, [СтудентId], [Внебюджет]),
                CONSTRAINT [FK_ДоговорыНаКурсы_Семья]
                    FOREIGN KEY ([СтудентId], [РодительId])
                    REFERENCES dbo.[СемьяСтудента]([СтудентId], ID),
                CONSTRAINT [CK_ДоговорыНаКурсы_Родитель]
                    CHECK (([ТипЗаказчика] = 1 AND [РодительId] IS NOT NULL)
                        OR ([ТипЗаказчика] <> 1 AND [РодительId] IS NULL))
            );';
    END;

    IF COL_LENGTH(N'dbo.ДоговорыНаКурсы', N'СуммаОбучения') IS NULL
        EXEC sys.sp_executesql N'
            ALTER TABLE dbo.[ДоговорыНаКурсы] ADD [СуммаОбучения] decimal(12, 2) NULL
                CONSTRAINT [CK_ДоговорыНаКурсы_СуммаОбучения] CHECK ([СуммаОбучения] > 0);';

    IF COL_LENGTH(N'dbo.ДоговорыНаКурсы', N'Заключён') IS NULL
    BEGIN
        ALTER TABLE dbo.[ДоговорыНаКурсы] ADD [Заключён] bit NOT NULL
            CONSTRAINT [DF_ДоговорыНаКурсы_Заключён] DEFAULT (0);
        EXEC sys.sp_executesql N'
            UPDATE dbo.[ДоговорыНаКурсы] SET [Заключён] = 1
            WHERE [Дата] IS NOT NULL AND NULLIF(LTRIM(RTRIM([Номер])), N'''') IS NOT NULL;
            ALTER TABLE dbo.[ДоговорыНаКурсы] ADD CONSTRAINT [CK_ДоговорыНаКурсы_Заключён]
                CHECK ([Заключён] = 0 OR ([Дата] IS NOT NULL AND NULLIF(LTRIM(RTRIM([Номер])), N'''') IS NOT NULL));';
    END;

    IF COL_LENGTH(N'dbo.ЗаявкиНаКурсы', N'Номер') IS NULL
    BEGIN
        -- Нечётный множитель переставляет 32-битные значения ID без повторов.
        ALTER TABLE dbo.[ЗаявкиНаКурсы] ADD [Номер] AS CONVERT(nvarchar(18),
            N'ВШТЭ-' + CONVERT(nchar(4), DATEPART(year, [ДатаСоздания])) + N'-' +
            CONVERT(varchar(8), CONVERT(binary(4),
                (CONVERT(bigint, ID) * 982451653 + 2096093937) % CONVERT(bigint, 4294967296)), 2));
    END;

    IF COL_LENGTH(N'dbo.Программы обучения', N'Аббревиатура') IS NULL
        ALTER TABLE dbo.[Программы обучения] ADD [Аббревиатура] nvarchar(16) NULL;

    IF OBJECT_ID(N'dbo.НумерацияЗаявлений', N'U') IS NULL
        CREATE TABLE dbo.[НумерацияЗаявлений]
        (
            [Год] int NOT NULL,
            [Аббревиатура] nvarchar(16) NOT NULL,
            [ПоследнийНомер] bigint NOT NULL CHECK ([ПоследнийНомер] > 0),
            PRIMARY KEY ([Год], [Аббревиатура])
        );

    IF COL_LENGTH(N'dbo.ЗаявкиНаКурсы', N'НомерРегистрации') IS NULL
    BEGIN
        ALTER TABLE dbo.[ЗаявкиНаКурсы] ADD [НомерРегистрации] nvarchar(64) NULL;
        EXEC sys.sp_executesql N'
            SET ANSI_NULLS, ANSI_PADDING, ANSI_WARNINGS, ARITHABORT, CONCAT_NULL_YIELDS_NULL, QUOTED_IDENTIFIER ON;
            SET NUMERIC_ROUNDABORT OFF;
            CREATE UNIQUE INDEX [UX_ЗаявкиНаКурсы_НомерРегистрации]
            ON dbo.[ЗаявкиНаКурсы] ([НомерРегистрации]) WHERE [НомерРегистрации] IS NOT NULL;';
    END;

    IF NOT EXISTS (SELECT 1 FROM sys.indexes
        WHERE object_id = OBJECT_ID(N'dbo.КладрНаселенныеПункты') AND name = N'IX_КладрНаселенныеПункты_Регион')
        CREATE INDEX [IX_КладрНаселенныеПункты_Регион]
            ON dbo.[КладрНаселенныеПункты] ([РегионId], [Название]);

    IF NOT EXISTS (SELECT 1 FROM sys.indexes
        WHERE object_id = OBJECT_ID(N'dbo.КладрУлицы') AND name = N'IX_КладрУлицы_НаселенныйПункт')
        CREATE INDEX [IX_КладрУлицы_НаселенныйПункт]
            ON dbo.[КладрУлицы] ([НаселенныйПунктId], [Название]);

    IF NOT EXISTS (SELECT 1 FROM sys.indexes
        WHERE object_id = OBJECT_ID(N'dbo.ДокументыЛичности') AND name = N'IX_ДокументыЛичности_Студент')
        CREATE INDEX [IX_ДокументыЛичности_Студент] ON dbo.[ДокументыЛичности] ([СтудентId]);

    IF NOT EXISTS (SELECT 1 FROM sys.indexes
        WHERE object_id = OBJECT_ID(N'dbo.ДокументыОбОбразовании') AND name = N'IX_ДокументыОбОбразовании_Студент')
        CREATE INDEX [IX_ДокументыОбОбразовании_Студент] ON dbo.[ДокументыОбОбразовании] ([СтудентId]);

    IF NOT EXISTS (SELECT 1 FROM sys.indexes
        WHERE object_id = OBJECT_ID(N'dbo.ДокументыАбитуриента') AND name = N'IX_ДокументыАбитуриента_Студент')
        CREATE INDEX [IX_ДокументыАбитуриента_Студент] ON dbo.[ДокументыАбитуриента] ([СтудентId]);

    -- Статусы документов и заявлений больше не участвуют в работе отделения.
    -- Убираются только сами поля и их одиночные CHECK/DEFAULT, строки сохраняются.
    DECLARE @StatusTable sysname, @StatusObject int, @StatusColumn int, @StatusSql nvarchar(max);
    DECLARE ObsoleteStatuses CURSOR LOCAL STATIC READ_ONLY FOR
        SELECT t.[name], t.object_id, c.column_id
        FROM sys.tables t
        JOIN sys.schemas s ON s.schema_id = t.schema_id
        JOIN sys.columns c ON c.object_id = t.object_id
        WHERE s.[name] = N'dbo' AND c.[name] = N'Статус'
            AND t.[name] IN (N'ДокументыЛичности', N'ДокументыОбОбразовании',
                N'ДокументыАбитуриента', N'ЗаявкиНаКурсы');
    OPEN ObsoleteStatuses;
    FETCH NEXT FROM ObsoleteStatuses INTO @StatusTable, @StatusObject, @StatusColumn;
    WHILE @@FETCH_STATUS = 0
    BEGIN
        -- Незнакомые индексы, ключи и составные проверки не удаляются автоматически.
        -- Если они зависят от поля, SQL Server отменит обновление целиком.
        SET @StatusSql = N'';
        SELECT @StatusSql = @StatusSql + N'ALTER TABLE dbo.' + QUOTENAME(@StatusTable)
            + N' DROP CONSTRAINT ' + QUOTENAME(d.[name]) + N';'
        FROM sys.default_constraints d
        WHERE d.parent_object_id = @StatusObject AND d.parent_column_id = @StatusColumn;
        SELECT @StatusSql = @StatusSql + N'ALTER TABLE dbo.' + QUOTENAME(@StatusTable)
            + N' DROP CONSTRAINT ' + QUOTENAME(c.[name]) + N';'
        FROM sys.check_constraints c
        WHERE c.parent_object_id = @StatusObject
            AND (c.parent_column_id = @StatusColumn OR (
                EXISTS (SELECT 1 FROM sys.sql_expression_dependencies d
                    WHERE d.referencing_id = c.object_id AND d.referenced_id = @StatusObject
                        AND d.referenced_minor_id = @StatusColumn)
                AND NOT EXISTS (SELECT 1 FROM sys.sql_expression_dependencies d
                    WHERE d.referencing_id = c.object_id AND d.referenced_id = @StatusObject
                        AND d.referenced_minor_id <> @StatusColumn)));
        SET @StatusSql = @StatusSql + N'ALTER TABLE dbo.' + QUOTENAME(@StatusTable)
            + N' DROP COLUMN [Статус];';
        EXEC sys.sp_executesql @StatusSql;
        FETCH NEXT FROM ObsoleteStatuses INTO @StatusTable, @StatusObject, @StatusColumn;
    END;
    CLOSE ObsoleteStatuses;
    DEALLOCATE ObsoleteStatuses;

    -- В приёме на подготовительное отделение отдельный справочник профилей не используется.
    -- В старых базах на него могут ссылаться поля других таблиц.
    -- Снимаются только эти связи; таблицы, строки и прежние значения полей сохраняются.
    IF OBJECT_ID(N'dbo.Профили', N'U') IS NOT NULL
    BEGIN
        DECLARE @ProfileReferenceSchema sysname, @ProfileReferenceTable sysname,
            @ProfileReferenceConstraint sysname, @DropProfileReference nvarchar(max);
        DECLARE ProfileReferences CURSOR LOCAL STATIC READ_ONLY FOR
            SELECT OBJECT_SCHEMA_NAME(f.parent_object_id), OBJECT_NAME(f.parent_object_id), f.[name]
            FROM sys.foreign_keys f
            WHERE f.referenced_object_id = OBJECT_ID(N'dbo.Профили', N'U');

        OPEN ProfileReferences;
        FETCH NEXT FROM ProfileReferences
            INTO @ProfileReferenceSchema, @ProfileReferenceTable, @ProfileReferenceConstraint;
        WHILE @@FETCH_STATUS = 0
        BEGIN
            SET @DropProfileReference = N'ALTER TABLE ' + QUOTENAME(@ProfileReferenceSchema) + N'.' +
                QUOTENAME(@ProfileReferenceTable) + N' DROP CONSTRAINT ' + QUOTENAME(@ProfileReferenceConstraint) + N';';
            EXEC sys.sp_executesql @DropProfileReference;
            FETCH NEXT FROM ProfileReferences
                INTO @ProfileReferenceSchema, @ProfileReferenceTable, @ProfileReferenceConstraint;
        END;
        CLOSE ProfileReferences;
        DEALLOCATE ProfileReferences;

        DROP TABLE dbo.[Профили];
    END;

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
