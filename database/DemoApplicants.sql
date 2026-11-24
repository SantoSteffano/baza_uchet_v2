USE [BazaUchetDev];
GO

SET NOCOUNT ON;
SET XACT_ABORT ON;

IF DB_NAME() <> N'BazaUchetDev'
    THROW 50400, N'Выберите базу BazaUchetDev.', 1;
IF @@TRANCOUNT <> 0 OR (2 & @@OPTIONS) = 2
    THROW 50400, N'Запустите скрипт в новом окне запроса SSMS.', 1;

DECLARE @People TABLE
(
    N int PRIMARY KEY, Surname nvarchar(100), FirstName nvarchar(100), Patronymic nvarchar(100),
    BirthDate date, Gender nvarchar(40), Phone nvarchar(40), Email nvarchar(254)
);
INSERT INTO @People VALUES
    (1, N'Иванов', N'Артём', N'Сергеевич', '20080514', N'М', N'+70000000001', N'demo.student1@example.test'),
    (2, N'Петрова', N'Мария', N'Андреевна', '20080221', N'Ж', N'+70000000002', N'demo.student2@example.test'),
    (3, N'Смирнов', N'Даниил', N'Олегович', '20071006', N'М', N'+70000000003', N'demo.student3@example.test'),
    (4, N'Кузнецова', N'Анастасия', N'Игоревна', '20081202', N'Ж', N'+70000000004', N'demo.student4@example.test');

DECLARE @Marker nvarchar(100) = N'Учебная запись DEMO4-20261124-',
    @TemplateId int, @Matches int, @DirectionId int, @DirectionName nvarchar(200),
    @Year int, @Code nvarchar(16), @Prefix nvarchar(64), @N int = 1,
    @StudentId int, @Note nvarchar(150), @Current bigint, @Highest bigint, @Next bigint;

BEGIN TRY
    BEGIN TRANSACTION;

    SELECT @TemplateId = MIN(ID), @Matches = COUNT(*)
    FROM dbo.[Студенты] WITH (HOLDLOCK)
    WHERE [НомерДела] = N'ВШТЭ-1';
    IF @Matches <> 1
        THROW 50400, N'Нужна ровно одна карточка с номером дела ВШТЭ-1.', 1;

    SELECT TOP (1) @DirectionId = н.ID, @DirectionName = н.[Название],
        @Year = г.[Год], @Code = NULLIF(LTRIM(RTRIM(н.[Аббревиатура])), N'')
    FROM dbo.[Программы обучения] н WITH (HOLDLOCK)
    JOIN dbo.[ГодыНабора] г WITH (HOLDLOCK) ON г.ID = н.[ГодНабораId]
    JOIN dbo.[Подразделения] п ON п.ID = н.[ПодразделениеId]
    WHERE п.[Название] = N'ВШТЭ'
    ORDER BY г.[Активен] DESC, г.[Год] DESC,
        CASE WHEN н.[Название] = N'Математика' THEN 0 ELSE 1 END, н.ID;
    IF @DirectionId IS NULL
        THROW 50400, N'Сначала добавьте направление для подразделения ВШТЭ.', 1;

    IF @Code IS NULL
        SET @Code = CASE UPPER(LTRIM(RTRIM(@DirectionName)))
            WHEN N'МАТЕМАТИКА' THEN N'МАТ' WHEN N'РУССКИЙ ЯЗЫК' THEN N'РЯ'
            WHEN N'ФИЗИКА' THEN N'ФИЗ' WHEN N'ИНФОРМАТИКА' THEN N'ИНФ'
            WHEN N'ХИМИЯ' THEN N'ХИМ' WHEN N'ОБЩЕСТВОЗНАНИЕ' THEN N'ОБЩ'
            WHEN N'ИСТОРИЯ' THEN N'ИСТ' WHEN N'ЛИТЕРАТУРА' THEN N'ЛИТ' END;
    IF @Code IS NULL
    BEGIN
        DECLARE @Position int = 1, @Letter nvarchar(1);
        SET @Code = N'';
        WHILE @Position <= LEN(@DirectionName) AND LEN(@Code) < 3
        BEGIN
            SET @Letter = UPPER(SUBSTRING(@DirectionName, @Position, 1));
            IF @Letter COLLATE Cyrillic_General_100_BIN2 LIKE N'[A-ZА-ЯЁ]'
                SET @Code += @Letter;
            SET @Position += 1;
        END;
        SET @Code = COALESCE(NULLIF(@Code, N''), N'Н') + CONVERT(nvarchar(10), @DirectionId);
    END;
    SET @Prefix = N'ВШТЭ-' + CONVERT(nvarchar(4), @Year) + N'-' + @Code + N'-';

    WHILE @N <= 4
    BEGIN
        SET @StudentId = NULL;
        SET @Note = @Marker + CONVERT(nvarchar(1), @N);
        SELECT @StudentId = MIN(ID), @Matches = COUNT(*)
        FROM dbo.[Студенты] WITH (UPDLOCK, HOLDLOCK)
        WHERE [Заметки] = @Note;
        IF @Matches > 1
            THROW 50400, N'Найдены дубли учебной записи. Проверьте карточки перед повторным запуском.', 1;

        IF @StudentId IS NULL
        BEGIN
            INSERT INTO dbo.[Студенты]
                ([Фамилия], [Имя], [Отчество], [ДатаРождения], [Пол], [Телефон], [Email],
                 [ГражданствоId], [МестоРождения], [Иностранец], [Заметки],
                 [Регион], [Город], [Улица], [Дом], [Литера], [Квартира], [ВводАдресаЧерезКладр],
                 [СовпадаетСПропиской], [РегионФакт], [ГородФакт], [УлицаФакт], [ДомФакт],
                 [ЛитераФакт], [КвартираФакт], [ВводАдресаЧерезКладрФакт])
            SELECT л.Surname, л.FirstName, л.Patronymic, л.BirthDate, л.Gender, л.Phone, л.Email,
                о.[ГражданствоId], о.[МестоРождения], о.[Иностранец], @Note,
                о.[Регион], о.[Город], о.[Улица], о.[Дом], о.[Литера], о.[Квартира], о.[ВводАдресаЧерезКладр],
                о.[СовпадаетСПропиской], о.[РегионФакт], о.[ГородФакт], о.[УлицаФакт], о.[ДомФакт],
                о.[ЛитераФакт], о.[КвартираФакт], о.[ВводАдресаЧерезКладрФакт]
            FROM @People л CROSS JOIN dbo.[Студенты] о
            WHERE л.N = @N AND о.ID = @TemplateId;

            SET @StudentId = CONVERT(int, SCOPE_IDENTITY());
            UPDATE dbo.[Студенты] SET [НомерДела] = N'ВШТЭ-' + CONVERT(nvarchar(10), ID)
            WHERE ID = @StudentId;
        END;

        IF NOT EXISTS (SELECT 1 FROM dbo.[ЗаявкиНаКурсы] WHERE [СтудентId] = @StudentId)
        BEGIN
            SET @Current = NULL;
            SELECT @Current = [ПоследнийНомер]
            FROM dbo.[НумерацияЗаявлений] WITH (UPDLOCK, HOLDLOCK)
            WHERE [Год] = @Year AND [Аббревиатура] = @Code;
            SELECT @Highest = ISNULL(MAX(TRY_CONVERT(bigint,
                SUBSTRING([НомерРегистрации], LEN(@Prefix) + 1, 64))), 0)
            FROM dbo.[ЗаявкиНаКурсы]
            WHERE LEFT([НомерРегистрации], LEN(@Prefix)) = @Prefix;
            SET @Next = CASE WHEN ISNULL(@Current, 0) > @Highest
                THEN ISNULL(@Current, 0) ELSE @Highest END + 1;

            UPDATE dbo.[НумерацияЗаявлений] SET [ПоследнийНомер] = @Next
            WHERE [Год] = @Year AND [Аббревиатура] = @Code;
            IF @@ROWCOUNT = 0
                INSERT INTO dbo.[НумерацияЗаявлений] ([Год], [Аббревиатура], [ПоследнийНомер])
                VALUES (@Year, @Code, @Next);

            INSERT INTO dbo.[ЗаявкиНаКурсы]
                ([СтудентId], [НаправлениеId], [Статус], [Внебюджет], [НомерРегистрации])
            VALUES (@StudentId, @DirectionId, N'Новая', 1, @Prefix + CONVERT(nvarchar(20), @Next));
        END;
        SET @N += 1;
    END;

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;

SELECT с.[НомерДела], с.[Полное_имя] AS [ФИО], с.[ДатаРождения], с.[Телефон],
    з.[НомерРегистрации] AS [НомерЗаявления], н.[Название] AS [Направление], з.[Статус]
FROM dbo.[Студенты] с
JOIN @People л ON с.[Заметки] = @Marker + CONVERT(nvarchar(1), л.N)
JOIN dbo.[ЗаявкиНаКурсы] з ON з.[СтудентId] = с.ID
JOIN dbo.[Программы обучения] н ON н.ID = з.[НаправлениеId]
ORDER BY л.N, з.ID;
