-- Запускайте в новом окне SSMS на локальном SQL Server с выбранной базой BazaUchetDev.
-- Исходная база Учет_Студентов на том же экземпляре служит только источником.
-- Сначала запустите с @Apply = 0, затем установите @Apply = 1 для переноса.
-- Перед фактическим переносом сохраните резервную копию локальной BazaUchetDev.
DECLARE @Apply bit = 0;

SET NOCOUNT ON;
SET XACT_ABORT ON;
SET ANSI_WARNINGS ON;

IF DB_NAME() <> N'BazaUchetDev'
    THROW 50200, N'Выберите локальную базу BazaUchetDev.', 1;
IF @@TRANCOUNT <> 0 OR (2 & @@OPTIONS) = 2
    THROW 50201, N'Откройте новое окно запроса с обычным режимом транзакций.', 1;

IF DB_ID(N'Учет_Студентов') IS NULL
    THROW 50208, N'На локальном SQL Server должна быть восстановлена старая база Учет_Студентов.', 1;
IF CONVERT(int, COLLATIONPROPERTY(CONVERT(sysname,
    DATABASEPROPERTYEX(N'Учет_Студентов', N'Collation')), N'CodePage')) NOT IN (1251, 65001)
    THROW 50216, N'Для исходной базы нужна кодировка с кириллицей: часть её колонок имеет тип varchar.', 1;
IF OBJECT_ID(N'dbo.ЗаявкиНаКурсы', N'U') IS NULL
    THROW 50209, N'Выполните актуальный BazaUchetDev.sql.', 1;

IF OBJECT_ID(N'tempdb..#SnapshotCounts') IS NOT NULL
    DROP TABLE #SnapshotCounts;

SELECT c.* INTO #SnapshotCounts
FROM (
    SELECT N'Подразделения' AS [Таблица], 2 AS [Ожидалось], COUNT_BIG(*) AS [Выгружено] FROM [Учет_Студентов].dbo.[Подразделения]
    UNION ALL
    SELECT N'ГодыНабора' AS [Таблица], 1 AS [Ожидалось], COUNT_BIG(*) AS [Выгружено] FROM [Учет_Студентов].dbo.[ГодыНабора]
    UNION ALL
    SELECT N'Программы обучения' AS [Таблица], 4 AS [Ожидалось], COUNT_BIG(*) AS [Выгружено] FROM [Учет_Студентов].dbo.[Программы обучения]
    UNION ALL
    SELECT N'Профили' AS [Таблица], 0 AS [Ожидалось], COUNT_BIG(*) AS [Выгружено] FROM [Учет_Студентов].dbo.[Профили]
    UNION ALL
    SELECT N'Гражданство' AS [Таблица], 255 AS [Ожидалось], COUNT_BIG(*) AS [Выгружено] FROM [Учет_Студентов].dbo.[Гражданство]
    UNION ALL
    SELECT N'ЯзыкиИзучения' AS [Таблица], 8 AS [Ожидалось], COUNT_BIG(*) AS [Выгружено] FROM [Учет_Студентов].dbo.[ЯзыкиИзучения]
    UNION ALL
    SELECT N'ТипыУчебныхЗаведений' AS [Таблица], 5 AS [Ожидалось], COUNT_BIG(*) AS [Выгружено] FROM [Учет_Студентов].dbo.[ТипыУчебныхЗаведений]
    UNION ALL
    SELECT N'ВидыОбразования' AS [Таблица], 6 AS [Ожидалось], COUNT_BIG(*) AS [Выгружено] FROM [Учет_Студентов].dbo.[ВидыОбразования]
    UNION ALL
    SELECT N'ТипДокументов' AS [Таблица], 3 AS [Ожидалось], COUNT_BIG(*) AS [Выгружено] FROM [Учет_Студентов].dbo.[ТипДокументов]
    UNION ALL
    SELECT N'ВидыДокументов' AS [Таблица], 16 AS [Ожидалось], COUNT_BIG(*) AS [Выгружено] FROM [Учет_Студентов].dbo.[ВидыДокументов]
    UNION ALL
    SELECT N'КладрРегионы' AS [Таблица], 90 AS [Ожидалось], COUNT_BIG(*) AS [Выгружено] FROM [Учет_Студентов].dbo.[КладрРегионы]
    UNION ALL
    SELECT N'КладрНаселенныеПункты' AS [Таблица], 239670 AS [Ожидалось], COUNT_BIG(*) AS [Выгружено] FROM [Учет_Студентов].dbo.[КладрНаселенныеПункты]
    UNION ALL
    SELECT N'КладрУлицы' AS [Таблица], 1970508 AS [Ожидалось], COUNT_BIG(*) AS [Выгружено] FROM [Учет_Студентов].dbo.[КладрУлицы]
    UNION ALL
    SELECT N'Студенты' AS [Таблица], 1 AS [Ожидалось], COUNT_BIG(*) AS [Выгружено] FROM [Учет_Студентов].dbo.[Студенты]
    UNION ALL
    SELECT N'ДокументыЛичности' AS [Таблица], 1 AS [Ожидалось], COUNT_BIG(*) AS [Выгружено] FROM [Учет_Студентов].dbo.[ДокументыЛичности]
    UNION ALL
    SELECT N'ДокументыОбОбразовании' AS [Таблица], 2 AS [Ожидалось], COUNT_BIG(*) AS [Выгружено] FROM [Учет_Студентов].dbo.[ДокументыОбОбразовании]
    UNION ALL
    SELECT N'ДокументыАбитуриента' AS [Таблица], 0 AS [Ожидалось], COUNT_BIG(*) AS [Выгружено] FROM [Учет_Студентов].dbo.[ДокументыАбитуриента]
    UNION ALL
    SELECT N'СемьяСтудента' AS [Таблица], 1 AS [Ожидалось], COUNT_BIG(*) AS [Выгружено] FROM [Учет_Студентов].dbo.[СемьяСтудента]
    UNION ALL
    SELECT N'Конкурсы' AS [Таблица], 1 AS [Ожидалось], COUNT_BIG(*) AS [Выгружено] FROM [Учет_Студентов].dbo.[Конкурсы]
) c;

IF EXISTS (SELECT 1 FROM #SnapshotCounts WHERE [Выгружено] <> [Ожидалось])
BEGIN
    SELECT [Таблица], [Ожидалось], [Выгружено]
    FROM #SnapshotCounts WHERE [Выгружено] <> [Ожидалось];
    THROW 50210, N'Старая база не совпадает с проверенной выгрузкой. Сначала проверьте её восстановление.', 1;
END;

IF EXISTS (SELECT 1 FROM [Учет_Студентов].dbo.[ДокументыОбОбразовании] WHERE [Специальность] IS NOT NULL)
    THROW 50211, N'В выгрузке появились значения специальности. Согласуйте перенос этого поля.', 1;

IF EXISTS (SELECT 1 FROM [Учет_Студентов].dbo.[Студенты]
    WHERE [Фамилия] IS NULL OR [Имя] IS NULL OR [ДатаРождения] IS NULL
        OR [Пол] IS NULL OR [ГражданствоId] IS NULL OR [Телефон] IS NULL OR [МестоРождения] IS NULL)
    THROW 50212, N'В выгрузке не заполнены обязательные поля карточки.', 1;

IF (SELECT COUNT(*) FROM dbo.[ТипДокументов] WHERE ID IN (1, 2, 3)) <> 3
    THROW 50213, N'В BazaUchetDev отсутствует один из системных типов документов.', 1;

IF @Apply = 0
BEGIN
    SELECT [Таблица], [Выгружено],
           CASE WHEN [Таблица] = N'Конкурсы' THEN N'Исключено'
                WHEN [Таблица] = N'ТипДокументов' THEN N'Сопоставление по системным кодам 1–3'
                ELSE N'Перенос' END AS [Действие]
    FROM #SnapshotCounts;
    SELECT (
    SELECT COUNT(DISTINCT d.ID)
    FROM [Учет_Студентов].dbo.[Студенты] s
    JOIN dbo.[Студенты] d
        ON (d.[Фамилия] = s.[Фамилия] COLLATE DATABASE_DEFAULT
            AND d.[Имя] = s.[Имя] COLLATE DATABASE_DEFAULT
            AND d.[ДатаРождения] = s.[ДатаРождения])
        OR (NULLIF(REPLACE(REPLACE(LTRIM(RTRIM(s.[Снилс])), N'-', N''), N' ', N''), N'') =
            REPLACE(REPLACE(LTRIM(RTRIM(d.[Снилс])), N'-', N''), N' ', N''))
        OR EXISTS (
            SELECT 1
            FROM [Учет_Студентов].dbo.[ДокументыЛичности] oldDoc
            JOIN dbo.[ДокументыЛичности] newDoc
                ON newDoc.[СтудентId] = d.ID
                AND ISNULL(LTRIM(RTRIM(newDoc.[Серия])), N'') =
                    ISNULL(LTRIM(RTRIM(oldDoc.[Серия])), N'') COLLATE DATABASE_DEFAULT
                AND LTRIM(RTRIM(newDoc.[Номер])) = NULLIF(LTRIM(RTRIM(oldDoc.[Номер])), N'') COLLATE DATABASE_DEFAULT
            WHERE oldDoc.[СтудентId] = s.ID
        )
    ) AS [Возможные совпадения карточек];
    RETURN;
END;

DECLARE @IdentityTable sysname;
DECLARE @RegionsAdded int = 0, @LocalitiesAdded int = 0, @StreetsAdded int = 0;
DECLARE @NewStudentId int;
BEGIN TRY
    BEGIN TRANSACTION;

    IF (
    SELECT COUNT(DISTINCT d.ID)
    FROM [Учет_Студентов].dbo.[Студенты] s
    JOIN dbo.[Студенты] d WITH (TABLOCKX, HOLDLOCK)
        ON (d.[Фамилия] = s.[Фамилия] COLLATE DATABASE_DEFAULT
            AND d.[Имя] = s.[Имя] COLLATE DATABASE_DEFAULT
            AND d.[ДатаРождения] = s.[ДатаРождения])
        OR (NULLIF(REPLACE(REPLACE(LTRIM(RTRIM(s.[Снилс])), N'-', N''), N' ', N''), N'') =
            REPLACE(REPLACE(LTRIM(RTRIM(d.[Снилс])), N'-', N''), N' ', N''))
        OR EXISTS (
            SELECT 1
            FROM [Учет_Студентов].dbo.[ДокументыЛичности] oldDoc
            JOIN dbo.[ДокументыЛичности] newDoc WITH (HOLDLOCK)
                ON newDoc.[СтудентId] = d.ID
                AND ISNULL(LTRIM(RTRIM(newDoc.[Серия])), N'') =
                    ISNULL(LTRIM(RTRIM(oldDoc.[Серия])), N'') COLLATE DATABASE_DEFAULT
                AND LTRIM(RTRIM(newDoc.[Номер])) = NULLIF(LTRIM(RTRIM(oldDoc.[Номер])), N'') COLLATE DATABASE_DEFAULT
            WHERE oldDoc.[СтудентId] = s.ID
        )
    ) <> 0
        THROW 50214, N'Найдена возможная существующая карточка. Перенос отменён, чтобы избежать дублирования.', 1;

    SELECT s.ID AS OldId, s.[Название] AS [Название]
    INTO #CitizenshipSource
    FROM [Учет_Студентов].dbo.[Гражданство] s;
    IF EXISTS (
        SELECT p.OldId FROM #CitizenshipSource p
        JOIN dbo.[Гражданство] d WITH (TABLOCKX, HOLDLOCK) ON d.[Название] = p.[Название] COLLATE DATABASE_DEFAULT
        GROUP BY p.OldId HAVING COUNT(*) > 1
    )
        THROW 50205, N'Неоднозначное совпадение в справочнике «Гражданство».', 1;

    INSERT INTO dbo.[Гражданство] ([Название])
    SELECT DISTINCT p.[Название] COLLATE DATABASE_DEFAULT
    FROM #CitizenshipSource p
    WHERE NOT EXISTS (SELECT 1 FROM dbo.[Гражданство] d WITH (TABLOCKX, HOLDLOCK) WHERE d.[Название] = p.[Название] COLLATE DATABASE_DEFAULT);

    SELECT p.OldId, d.ID AS NewId INTO #Citizenship
    FROM #CitizenshipSource p JOIN dbo.[Гражданство] d ON d.[Название] = p.[Название] COLLATE DATABASE_DEFAULT;

    IF (SELECT COUNT(*) FROM #Citizenship) <> (SELECT COUNT(*) FROM #CitizenshipSource)
        THROW 50206, N'Не удалось сопоставить справочник «Гражданство».', 1;


    SELECT s.ID AS OldId, s.[Название] AS [Название]
    INTO #LanguageSource
    FROM [Учет_Студентов].dbo.[ЯзыкиИзучения] s;
    IF EXISTS (
        SELECT p.OldId FROM #LanguageSource p
        JOIN dbo.[ЯзыкиИзучения] d WITH (TABLOCKX, HOLDLOCK) ON d.[Название] = p.[Название] COLLATE DATABASE_DEFAULT
        GROUP BY p.OldId HAVING COUNT(*) > 1
    )
        THROW 50205, N'Неоднозначное совпадение в справочнике «ЯзыкиИзучения».', 1;

    INSERT INTO dbo.[ЯзыкиИзучения] ([Название])
    SELECT DISTINCT p.[Название] COLLATE DATABASE_DEFAULT
    FROM #LanguageSource p
    WHERE NOT EXISTS (SELECT 1 FROM dbo.[ЯзыкиИзучения] d WITH (TABLOCKX, HOLDLOCK) WHERE d.[Название] = p.[Название] COLLATE DATABASE_DEFAULT);

    SELECT p.OldId, d.ID AS NewId INTO #Language
    FROM #LanguageSource p JOIN dbo.[ЯзыкиИзучения] d ON d.[Название] = p.[Название] COLLATE DATABASE_DEFAULT;

    IF (SELECT COUNT(*) FROM #Language) <> (SELECT COUNT(*) FROM #LanguageSource)
        THROW 50206, N'Не удалось сопоставить справочник «ЯзыкиИзучения».', 1;


    SELECT s.ID AS OldId, s.[Название] AS [Название]
    INTO #SchoolKindSource
    FROM [Учет_Студентов].dbo.[ТипыУчебныхЗаведений] s;
    IF EXISTS (
        SELECT p.OldId FROM #SchoolKindSource p
        JOIN dbo.[ТипыУчебныхЗаведений] d WITH (TABLOCKX, HOLDLOCK) ON d.[Название] = p.[Название] COLLATE DATABASE_DEFAULT
        GROUP BY p.OldId HAVING COUNT(*) > 1
    )
        THROW 50205, N'Неоднозначное совпадение в справочнике «ТипыУчебныхЗаведений».', 1;

    INSERT INTO dbo.[ТипыУчебныхЗаведений] ([Название])
    SELECT DISTINCT p.[Название] COLLATE DATABASE_DEFAULT
    FROM #SchoolKindSource p
    WHERE NOT EXISTS (SELECT 1 FROM dbo.[ТипыУчебныхЗаведений] d WITH (TABLOCKX, HOLDLOCK) WHERE d.[Название] = p.[Название] COLLATE DATABASE_DEFAULT);

    SELECT p.OldId, d.ID AS NewId INTO #SchoolKind
    FROM #SchoolKindSource p JOIN dbo.[ТипыУчебныхЗаведений] d ON d.[Название] = p.[Название] COLLATE DATABASE_DEFAULT;

    IF (SELECT COUNT(*) FROM #SchoolKind) <> (SELECT COUNT(*) FROM #SchoolKindSource)
        THROW 50206, N'Не удалось сопоставить справочник «ТипыУчебныхЗаведений».', 1;


    SELECT s.ID AS OldId, s.[Название] AS [Название]
    INTO #EducationKindSource
    FROM [Учет_Студентов].dbo.[ВидыОбразования] s;
    IF EXISTS (
        SELECT p.OldId FROM #EducationKindSource p
        JOIN dbo.[ВидыОбразования] d WITH (TABLOCKX, HOLDLOCK) ON d.[Название] = p.[Название] COLLATE DATABASE_DEFAULT
        GROUP BY p.OldId HAVING COUNT(*) > 1
    )
        THROW 50205, N'Неоднозначное совпадение в справочнике «ВидыОбразования».', 1;

    INSERT INTO dbo.[ВидыОбразования] ([Название])
    SELECT DISTINCT p.[Название] COLLATE DATABASE_DEFAULT
    FROM #EducationKindSource p
    WHERE NOT EXISTS (SELECT 1 FROM dbo.[ВидыОбразования] d WITH (TABLOCKX, HOLDLOCK) WHERE d.[Название] = p.[Название] COLLATE DATABASE_DEFAULT);

    SELECT p.OldId, d.ID AS NewId INTO #EducationKind
    FROM #EducationKindSource p JOIN dbo.[ВидыОбразования] d ON d.[Название] = p.[Название] COLLATE DATABASE_DEFAULT;

    IF (SELECT COUNT(*) FROM #EducationKind) <> (SELECT COUNT(*) FROM #EducationKindSource)
        THROW 50206, N'Не удалось сопоставить справочник «ВидыОбразования».', 1;


    SELECT s.ID AS OldId, s.[Год] AS [Год], s.[Активен] AS [Активен]
    INTO #YearSource
    FROM [Учет_Студентов].dbo.[ГодыНабора] s;
    IF EXISTS (SELECT 1 FROM #YearSource GROUP BY [Год] HAVING COUNT(DISTINCT CONVERT(int, [Активен])) > 1)
        THROW 50204, N'В старой базе есть годы набора с разными признаками активности.', 1;
    IF EXISTS (
        SELECT p.OldId FROM #YearSource p
        JOIN dbo.[ГодыНабора] d WITH (TABLOCKX, HOLDLOCK) ON d.[Год] = p.[Год]
        GROUP BY p.OldId HAVING COUNT(*) > 1
    )
        THROW 50205, N'Неоднозначное совпадение в справочнике «ГодыНабора».', 1;

    INSERT INTO dbo.[ГодыНабора] ([Год], [Активен])
    SELECT DISTINCT p.[Год], p.[Активен]
    FROM #YearSource p
    WHERE NOT EXISTS (SELECT 1 FROM dbo.[ГодыНабора] d WITH (TABLOCKX, HOLDLOCK) WHERE d.[Год] = p.[Год]);

    SELECT p.OldId, d.ID AS NewId INTO #Year
    FROM #YearSource p JOIN dbo.[ГодыНабора] d ON d.[Год] = p.[Год];

    IF (SELECT COUNT(*) FROM #Year) <> (SELECT COUNT(*) FROM #YearSource)
        THROW 50206, N'Не удалось сопоставить справочник «ГодыНабора».', 1;


    SELECT s.ID AS OldId, s.[Название] AS [Название]
    INTO #DepartmentSource
    FROM [Учет_Студентов].dbo.[Подразделения] s;
    IF EXISTS (
        SELECT p.OldId FROM #DepartmentSource p
        JOIN dbo.[Подразделения] d WITH (TABLOCKX, HOLDLOCK) ON d.[Название] = p.[Название] COLLATE DATABASE_DEFAULT
        GROUP BY p.OldId HAVING COUNT(*) > 1
    )
        THROW 50205, N'Неоднозначное совпадение в справочнике «Подразделения».', 1;

    INSERT INTO dbo.[Подразделения] ([Название])
    SELECT DISTINCT p.[Название] COLLATE DATABASE_DEFAULT
    FROM #DepartmentSource p
    WHERE NOT EXISTS (SELECT 1 FROM dbo.[Подразделения] d WITH (TABLOCKX, HOLDLOCK) WHERE d.[Название] = p.[Название] COLLATE DATABASE_DEFAULT);

    SELECT p.OldId, d.ID AS NewId INTO #Department
    FROM #DepartmentSource p JOIN dbo.[Подразделения] d ON d.[Название] = p.[Название] COLLATE DATABASE_DEFAULT;

    IF (SELECT COUNT(*) FROM #Department) <> (SELECT COUNT(*) FROM #DepartmentSource)
        THROW 50206, N'Не удалось сопоставить справочник «Подразделения».', 1;


    DECLARE @UnknownDepartmentId int;
    IF EXISTS (SELECT 1 FROM [Учет_Студентов].dbo.[Программы обучения] WHERE [ПодразделениеId] IS NULL)
    BEGIN
        IF (SELECT COUNT(*) FROM dbo.[Подразделения] WHERE [Название] = N'Не указано (старая база)') > 1
            THROW 50203, N'В справочнике подразделений несколько записей «Не указано (старая база)».', 1;
        SELECT @UnknownDepartmentId = ID FROM dbo.[Подразделения] WHERE [Название] = N'Не указано (старая база)';
        IF @UnknownDepartmentId IS NULL
        BEGIN
            INSERT INTO dbo.[Подразделения] ([Название]) VALUES (N'Не указано (старая база)');
            SET @UnknownDepartmentId = CONVERT(int, SCOPE_IDENTITY());
        END;
    END;

    SELECT s.ID AS OldId, s.[Название] AS [Название], COALESCE(dep.NewId, @UnknownDepartmentId) AS [ПодразделениеId], yr.NewId AS [ГодНабораId]
    INTO #ProgramSource
    FROM [Учет_Студентов].dbo.[Программы обучения] s
    LEFT JOIN #Department dep ON dep.OldId = s.[ПодразделениеId]
    LEFT JOIN #Year yr ON yr.OldId = s.[ГодНабораId];
    IF EXISTS (
        SELECT p.OldId FROM #ProgramSource p
        JOIN dbo.[Программы обучения] d WITH (TABLOCKX, HOLDLOCK) ON d.[Название] = p.[Название] COLLATE DATABASE_DEFAULT AND d.[ПодразделениеId] = p.[ПодразделениеId] AND d.[ГодНабораId] = p.[ГодНабораId]
        GROUP BY p.OldId HAVING COUNT(*) > 1
    )
        THROW 50205, N'Неоднозначное совпадение в справочнике «Программы обучения».', 1;

    INSERT INTO dbo.[Программы обучения] ([Название], [ПодразделениеId], [ГодНабораId])
    SELECT DISTINCT p.[Название] COLLATE DATABASE_DEFAULT, p.[ПодразделениеId], p.[ГодНабораId]
    FROM #ProgramSource p
    WHERE NOT EXISTS (SELECT 1 FROM dbo.[Программы обучения] d WITH (TABLOCKX, HOLDLOCK) WHERE d.[Название] = p.[Название] COLLATE DATABASE_DEFAULT AND d.[ПодразделениеId] = p.[ПодразделениеId] AND d.[ГодНабораId] = p.[ГодНабораId]);

    SELECT p.OldId, d.ID AS NewId INTO #Program
    FROM #ProgramSource p JOIN dbo.[Программы обучения] d ON d.[Название] = p.[Название] COLLATE DATABASE_DEFAULT AND d.[ПодразделениеId] = p.[ПодразделениеId] AND d.[ГодНабораId] = p.[ГодНабораId];

    IF (SELECT COUNT(*) FROM #Program) <> (SELECT COUNT(*) FROM #ProgramSource)
        THROW 50206, N'Не удалось сопоставить справочник «Программы обучения».', 1;


    SELECT s.ID AS OldId, s.[Название] AS [Название], pr.NewId AS [НаправлениеId]
    INTO #ProfileSource
    FROM [Учет_Студентов].dbo.[Профили] s
    LEFT JOIN #Program pr ON pr.OldId = s.[НаправлениеId];
    IF EXISTS (
        SELECT p.OldId FROM #ProfileSource p
        JOIN dbo.[Профили] d WITH (TABLOCKX, HOLDLOCK) ON d.[Название] = p.[Название] COLLATE DATABASE_DEFAULT AND d.[НаправлениеId] = p.[НаправлениеId]
        GROUP BY p.OldId HAVING COUNT(*) > 1
    )
        THROW 50205, N'Неоднозначное совпадение в справочнике «Профили».', 1;

    INSERT INTO dbo.[Профили] ([Название], [НаправлениеId])
    SELECT DISTINCT p.[Название] COLLATE DATABASE_DEFAULT, p.[НаправлениеId]
    FROM #ProfileSource p
    WHERE NOT EXISTS (SELECT 1 FROM dbo.[Профили] d WITH (TABLOCKX, HOLDLOCK) WHERE d.[Название] = p.[Название] COLLATE DATABASE_DEFAULT AND d.[НаправлениеId] = p.[НаправлениеId]);

    SELECT p.OldId, d.ID AS NewId INTO #Profile
    FROM #ProfileSource p JOIN dbo.[Профили] d ON d.[Название] = p.[Название] COLLATE DATABASE_DEFAULT AND d.[НаправлениеId] = p.[НаправлениеId];

    IF (SELECT COUNT(*) FROM #Profile) <> (SELECT COUNT(*) FROM #ProfileSource)
        THROW 50206, N'Не удалось сопоставить справочник «Профили».', 1;


    SELECT s.ID AS OldId, s.[Название] AS [Название], s.[ТипДокументаId] AS [ТипДокументаId]
    INTO #DocumentKindSource
    FROM [Учет_Студентов].dbo.[ВидыДокументов] s;
    IF EXISTS (
        SELECT p.OldId FROM #DocumentKindSource p
        JOIN dbo.[ВидыДокументов] d WITH (TABLOCKX, HOLDLOCK) ON d.[Название] = p.[Название] COLLATE DATABASE_DEFAULT AND d.[ТипДокументаId] = p.[ТипДокументаId]
        GROUP BY p.OldId HAVING COUNT(*) > 1
    )
        THROW 50205, N'Неоднозначное совпадение в справочнике «ВидыДокументов».', 1;

    INSERT INTO dbo.[ВидыДокументов] ([Название], [ТипДокументаId])
    SELECT DISTINCT p.[Название] COLLATE DATABASE_DEFAULT, p.[ТипДокументаId]
    FROM #DocumentKindSource p
    WHERE NOT EXISTS (SELECT 1 FROM dbo.[ВидыДокументов] d WITH (TABLOCKX, HOLDLOCK) WHERE d.[Название] = p.[Название] COLLATE DATABASE_DEFAULT AND d.[ТипДокументаId] = p.[ТипДокументаId]);

    SELECT p.OldId, d.ID AS NewId INTO #DocumentKind
    FROM #DocumentKindSource p JOIN dbo.[ВидыДокументов] d ON d.[Название] = p.[Название] COLLATE DATABASE_DEFAULT AND d.[ТипДокументаId] = p.[ТипДокументаId];

    IF (SELECT COUNT(*) FROM #DocumentKind) <> (SELECT COUNT(*) FROM #DocumentKindSource)
        THROW 50206, N'Не удалось сопоставить справочник «ВидыДокументов».', 1;


    IF EXISTS (
        SELECT 1
        FROM [Учет_Студентов].dbo.[КладрРегионы] s
        JOIN dbo.[КладрРегионы] d WITH (TABLOCKX, HOLDLOCK) ON s.ID = d.ID
        WHERE s.[Название] COLLATE Latin1_General_100_BIN2 <> d.[Название] COLLATE Latin1_General_100_BIN2
              OR DATALENGTH(s.[Название]) <> DATALENGTH(d.[Название])
    )
        THROW 50202, N'Конфликт ID в таблице КладрРегионы. Проверьте происхождение текущего КЛАДР.', 1;

    SET @IdentityTable = N'КладрРегионы';
    SET IDENTITY_INSERT dbo.[КладрРегионы] ON;
    INSERT INTO dbo.[КладрРегионы] (ID, [Название])
    SELECT s.ID, s.[Название]
    FROM [Учет_Студентов].dbo.[КладрРегионы] s
    WHERE NOT EXISTS (SELECT 1 FROM dbo.[КладрРегионы] d WITH (TABLOCKX, HOLDLOCK) WHERE d.ID = s.ID);
    SET @RegionsAdded = @@ROWCOUNT;
    SET IDENTITY_INSERT dbo.[КладрРегионы] OFF;
    SET @IdentityTable = NULL;

    IF EXISTS (
        SELECT 1
        FROM [Учет_Студентов].dbo.[КладрНаселенныеПункты] s
        JOIN dbo.[КладрНаселенныеПункты] d WITH (TABLOCKX, HOLDLOCK) ON s.ID = d.ID
        WHERE s.[Название] COLLATE Latin1_General_100_BIN2 <> d.[Название] COLLATE Latin1_General_100_BIN2
              OR DATALENGTH(s.[Название]) <> DATALENGTH(d.[Название])
              OR s.[РегионId] <> d.[РегионId]
    )
        THROW 50202, N'Конфликт ID в таблице КладрНаселенныеПункты. Проверьте происхождение текущего КЛАДР.', 1;

    SET @IdentityTable = N'КладрНаселенныеПункты';
    SET IDENTITY_INSERT dbo.[КладрНаселенныеПункты] ON;
    INSERT INTO dbo.[КладрНаселенныеПункты] (ID, [Название], [РегионId])
    SELECT s.ID, s.[Название], s.[РегионId]
    FROM [Учет_Студентов].dbo.[КладрНаселенныеПункты] s
    WHERE NOT EXISTS (SELECT 1 FROM dbo.[КладрНаселенныеПункты] d WITH (TABLOCKX, HOLDLOCK) WHERE d.ID = s.ID);
    SET @LocalitiesAdded = @@ROWCOUNT;
    SET IDENTITY_INSERT dbo.[КладрНаселенныеПункты] OFF;
    SET @IdentityTable = NULL;

    IF EXISTS (
        SELECT 1
        FROM [Учет_Студентов].dbo.[КладрУлицы] s
        JOIN dbo.[КладрУлицы] d WITH (TABLOCKX, HOLDLOCK) ON s.ID = d.ID
        WHERE s.[Название] COLLATE Latin1_General_100_BIN2 <> d.[Название] COLLATE Latin1_General_100_BIN2
              OR DATALENGTH(s.[Название]) <> DATALENGTH(d.[Название])
              OR s.[НаселенныйПунктId] <> d.[НаселенныйПунктId]
    )
        THROW 50202, N'Конфликт ID в таблице КладрУлицы. Проверьте происхождение текущего КЛАДР.', 1;

    SET @IdentityTable = N'КладрУлицы';
    SET IDENTITY_INSERT dbo.[КладрУлицы] ON;
    INSERT INTO dbo.[КладрУлицы] (ID, [Название], [НаселенныйПунктId])
    SELECT s.ID, s.[Название], s.[НаселенныйПунктId]
    FROM [Учет_Студентов].dbo.[КладрУлицы] s
    WHERE NOT EXISTS (SELECT 1 FROM dbo.[КладрУлицы] d WITH (TABLOCKX, HOLDLOCK) WHERE d.ID = s.ID);
    SET @StreetsAdded = @@ROWCOUNT;
    SET IDENTITY_INSERT dbo.[КладрУлицы] OFF;
    SET @IdentityTable = NULL;

    IF EXISTS (
        SELECT 1 FROM [Учет_Студентов].dbo.[Студенты] s
    LEFT JOIN #Program pr ON pr.OldId = s.[ProgramId]
    LEFT JOIN #Citizenship ct ON ct.OldId = s.[ГражданствоId]
        WHERE (s.[ProgramId] IS NOT NULL AND pr.NewId IS NULL) OR (s.[ГражданствоId] IS NOT NULL AND ct.NewId IS NULL)
    )
        THROW 50207, N'Обнаружены несопоставленные ссылки в таблице «Студенты».', 1;
    INSERT INTO dbo.[Студенты] (
        [ProgramId], [Фамилия], [Имя], [Отчество], [ДатаРождения],
        [Пол], [Снилс], [Email], [EmailПодтвержден], [ГражданствоId],
        [НомерДела], [Телефон], [МестоРождения], [Заметки], [Иностранец],
        [Регион], [Город], [Улица], [Дом], [Литера],
        [Квартира], [ВводАдресаЧерезКладр], [СовпадаетСПропиской], [РегионФакт], [ГородФакт],
        [УлицаФакт], [ДомФакт], [ЛитераФакт], [КвартираФакт], [ВводАдресаЧерезКладрФакт]
    )
    SELECT
        pr.NewId, s.[Фамилия], s.[Имя], s.[Отчество], s.[ДатаРождения],
        s.[Пол], s.[Снилс], s.[Email], s.[EmailПодтвержден], ct.NewId,
        s.[НомерДела], s.[Телефон], s.[МестоРождения], s.[Заметки], s.[Иностранец],
        s.[Регион], s.[Город], s.[Улица], s.[Дом], s.[Литера],
        s.[Квартира], s.[ВводАдресаЧерезКладр], s.[СовпадаетСПропиской], s.[РегионФакт], s.[ГородФакт],
        s.[УлицаФакт], s.[ДомФакт], s.[ЛитераФакт], s.[КвартираФакт], s.[ВводАдресаЧерезКладрФакт]
    FROM [Учет_Студентов].dbo.[Студенты] s
    LEFT JOIN #Program pr ON pr.OldId = s.[ProgramId]
    LEFT JOIN #Citizenship ct ON ct.OldId = s.[ГражданствоId];
    SET @NewStudentId = CONVERT(int, SCOPE_IDENTITY());

    IF EXISTS (
        SELECT 1 FROM [Учет_Студентов].dbo.[СемьяСтудента] s
    LEFT JOIN #Citizenship ct ON ct.OldId = s.[ГражданствоId]
    LEFT JOIN #DocumentKind dk ON dk.OldId = s.[ВидДокументаId]
        WHERE (s.[ГражданствоId] IS NOT NULL AND ct.NewId IS NULL) OR (s.[ВидДокументаId] IS NOT NULL AND dk.NewId IS NULL)
    )
        THROW 50207, N'Обнаружены несопоставленные ссылки в таблице «СемьяСтудента».', 1;
    INSERT INTO dbo.[СемьяСтудента] (
        [СтудентId], [Роль], [Фамилия], [Имя], [Отчество],
        [Телефон], [ГражданствоId], [ВидДокументаId], [Серия], [Номер],
        [КемВыдан], [ДатаВыдачи], [КодПодразделения], [МестоРождения], [Снилс],
        [Инн], [Регион], [Город], [Улица], [Дом],
        [Литера], [Квартира], [ВводАдресаЧерезКладр], [СовпадаетСПропиской], [РегионФакт],
        [ГородФакт], [УлицаФакт], [ДомФакт], [ЛитераФакт], [КвартираФакт],
        [ВводАдресаЧерезКладрФакт]
    )
    SELECT
        @NewStudentId, s.[Роль], s.[Фамилия], s.[Имя], s.[Отчество],
        s.[Телефон], ct.NewId, dk.NewId, s.[Серия], s.[Номер],
        s.[КемВыдан], s.[ДатаВыдачи], s.[КодПодразделения], s.[МестоРождения], s.[Снилс],
        s.[Инн], s.[Регион], s.[Город], s.[Улица], s.[Дом],
        s.[Литера], s.[Квартира], s.[ВводАдресаЧерезКладр], s.[СовпадаетСПропиской], s.[РегионФакт],
        s.[ГородФакт], s.[УлицаФакт], s.[ДомФакт], s.[ЛитераФакт], s.[КвартираФакт],
        s.[ВводАдресаЧерезКладрФакт]
    FROM [Учет_Студентов].dbo.[СемьяСтудента] s
    LEFT JOIN #Citizenship ct ON ct.OldId = s.[ГражданствоId]
    LEFT JOIN #DocumentKind dk ON dk.OldId = s.[ВидДокументаId];

    IF EXISTS (
        SELECT 1 FROM [Учет_Студентов].dbo.[ДокументыЛичности] s
    LEFT JOIN #DocumentKind dk ON dk.OldId = s.[ВидДокументаId]
        WHERE (s.[ВидДокументаId] IS NOT NULL AND dk.NewId IS NULL)
    )
        THROW 50207, N'Обнаружены несопоставленные ссылки в таблице «ДокументыЛичности».', 1;
    INSERT INTO dbo.[ДокументыЛичности] (
        [СтудентId], [ВидДокументаId], [Серия], [Номер], [ДатаВыдачи],
        [КемВыдан], [КодПодразделения], [МестоВыдачи], [Статус]
    )
    SELECT
        @NewStudentId, dk.NewId, s.[Серия], s.[Номер], s.[ДатаВыдачи],
        s.[КемВыдан], s.[КодПодразделения], s.[МестоВыдачи], s.[Статус]
    FROM [Учет_Студентов].dbo.[ДокументыЛичности] s
    LEFT JOIN #DocumentKind dk ON dk.OldId = s.[ВидДокументаId];

    IF EXISTS (
        SELECT 1 FROM [Учет_Студентов].dbo.[ДокументыОбОбразовании] s
    LEFT JOIN #DocumentKind dk ON dk.OldId = s.[ВидДокументаId]
    LEFT JOIN #SchoolKind sk ON sk.OldId = s.[ТипУчебногоЗаведенияId]
    LEFT JOIN #Citizenship ct ON ct.OldId = s.[СтранаId]
    LEFT JOIN #Language ln ON ln.OldId = s.[ЯзыкId]
    LEFT JOIN #EducationKind ek ON ek.OldId = s.[ВидОбразованияId]
        WHERE (s.[ВидДокументаId] IS NOT NULL AND dk.NewId IS NULL) OR (s.[ТипУчебногоЗаведенияId] IS NOT NULL AND sk.NewId IS NULL) OR (s.[СтранаId] IS NOT NULL AND ct.NewId IS NULL) OR (s.[ЯзыкId] IS NOT NULL AND ln.NewId IS NULL) OR (s.[ВидОбразованияId] IS NOT NULL AND ek.NewId IS NULL)
    )
        THROW 50207, N'Обнаружены несопоставленные ссылки в таблице «ДокументыОбОбразовании».', 1;
    INSERT INTO dbo.[ДокументыОбОбразовании] (
        [СтудентId], [ВидДокументаId], [Учреждение], [ТипУчебногоЗаведенияId], [СтранаId],
        [ЯзыкId], [ВидОбразованияId], [Серия], [Номер], [ДатаВыдачи],
        [Статус]
    )
    SELECT
        @NewStudentId, dk.NewId, s.[Учреждение], sk.NewId, ct.NewId,
        ln.NewId, ek.NewId, s.[Серия], s.[Номер], s.[ДатаВыдачи],
        s.[Статус]
    FROM [Учет_Студентов].dbo.[ДокументыОбОбразовании] s
    LEFT JOIN #DocumentKind dk ON dk.OldId = s.[ВидДокументаId]
    LEFT JOIN #SchoolKind sk ON sk.OldId = s.[ТипУчебногоЗаведенияId]
    LEFT JOIN #Citizenship ct ON ct.OldId = s.[СтранаId]
    LEFT JOIN #Language ln ON ln.OldId = s.[ЯзыкId]
    LEFT JOIN #EducationKind ek ON ek.OldId = s.[ВидОбразованияId];

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0
        ROLLBACK TRANSACTION;
    IF @IdentityTable IS NOT NULL
    BEGIN
        DECLARE @Off nvarchar(300) = N'SET IDENTITY_INSERT dbo.' + QUOTENAME(@IdentityTable) + N' OFF;';
        EXEC sys.sp_executesql @Off;
    END;
    THROW;
END CATCH;

SELECT @RegionsAdded AS [Добавлено регионов],
       @LocalitiesAdded AS [Добавлено населённых пунктов],
       @StreetsAdded AS [Добавлено улиц];
SELECT @NewStudentId AS [ID перенесённой карточки];
