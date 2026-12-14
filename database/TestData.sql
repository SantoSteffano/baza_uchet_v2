-- Тестовые данные подготовительного отделения ВШТЭ.
-- Выполняется после BazaUchetDev.sql на базе BazaUchetDev.
-- Если карточки абитуриентов уже есть, скрипт ничего не меняет и просто выходит.
-- Все данные вымышлены.
USE [BazaUchetDev];
GO

SET NOCOUNT ON;
SET XACT_ABORT ON;

IF NOT EXISTS (SELECT 1 FROM dbo.[Студенты])
BEGIN
    BEGIN TRY
        BEGIN TRANSACTION;

        /* ---------- Страховка: справочные значения должны существовать ---------- */
        INSERT INTO dbo.[Гражданство] ([Название])
        SELECT v.[Название]
        FROM (VALUES (N'Российская Федерация'), (N'Беларусь'), (N'Казахстан'), (N'Узбекистан')) AS v([Название])
        WHERE NOT EXISTS (SELECT 1 FROM dbo.[Гражданство] г WHERE г.[Название] = v.[Название]);

        INSERT INTO dbo.[ЯзыкиИзучения] ([Название])
        SELECT v.[Название]
        FROM (VALUES (N'Английский'), (N'Немецкий')) AS v([Название])
        WHERE NOT EXISTS (SELECT 1 FROM dbo.[ЯзыкиИзучения] я WHERE я.[Название] = v.[Название]);

        INSERT INTO dbo.[ТипыУчебныхЗаведений] ([Название])
        SELECT v.[Название]
        FROM (VALUES (N'Школа')) AS v([Название])
        WHERE NOT EXISTS (SELECT 1 FROM dbo.[ТипыУчебныхЗаведений] т WHERE т.[Название] = v.[Название]);

        INSERT INTO dbo.[ВидыОбразования] ([Название])
        SELECT v.[Название]
        FROM (VALUES (N'Среднее общее')) AS v([Название])
        WHERE NOT EXISTS (SELECT 1 FROM dbo.[ВидыОбразования] в WHERE в.[Название] = v.[Название]);

        INSERT INTO dbo.[ВидыДокументов] ([Название], [ТипДокументаId])
        SELECT v.[Название], v.[ТипДокументаId]
        FROM (VALUES
            (N'Паспорт', 1),
            (N'Паспорт иностранного гражданина', 1),
            (N'Аттестат', 2),
            (N'Заявление о приёме', 3)) AS v([Название], [ТипДокументаId])
        WHERE NOT EXISTS (
            SELECT 1 FROM dbo.[ВидыДокументов] д
            WHERE д.[Название] = v.[Название] AND д.[ТипДокументаId] = v.[ТипДокументаId]);

        INSERT INTO dbo.[Сметы] ([Код], [Название])
        SELECT v.[Код], v.[Название]
        FROM (VALUES
            (N'01', N'Оплата учёбы'),
            (N'02', N'Подготовительные курсы'),
            (N'03', N'Интенсивная подготовка')) AS v([Код], [Название])
        WHERE NOT EXISTS (SELECT 1 FROM dbo.[Сметы] с WHERE с.[Код] = v.[Код]);

        /* ---------- Направления и год набора ---------- */
        DECLARE @YearId int = (
            SELECT TOP (1) г.ID
            FROM dbo.[ГодыНабора] г
            JOIN dbo.[Программы обучения] н ON н.[ГодНабораId] = г.ID
            JOIN dbo.[Подразделения] п ON п.ID = н.[ПодразделениеId]
            WHERE п.[Название] = N'ВШТЭ'
            ORDER BY г.[Активен] DESC, г.[Год] DESC, г.ID
        );
        IF @YearId IS NULL
            THROW 50700, N'Нет ни одного направления подразделения ВШТЭ. Сначала выполните BazaUchetDev.sql.', 1;

        DECLARE @Year int = (SELECT [Год] FROM dbo.[ГодыНабора] WHERE ID = @YearId);

        /* Русский язык входит в перечень испытаний каждого направления. */
        INSERT INTO dbo.[ПредметыНаправлений] ([НаправлениеId], [ПредметId])
        SELECT н.ID, п.ID
        FROM dbo.[Программы обучения] н
        JOIN dbo.[ГодыНабора] г ON г.ID = н.[ГодНабораId]
        JOIN dbo.[Предметы] п ON п.[Название] = N'Русский язык'
        WHERE г.ID = @YearId
          AND NOT EXISTS (
              SELECT 1 FROM dbo.[ПредметыНаправлений] х
              WHERE х.[НаправлениеId] = н.ID AND х.[ПредметId] = п.ID);

        /* ---------- Люди ---------- */
        DECLARE @People TABLE
        (
            N int PRIMARY KEY,
            Surname nvarchar(100) NOT NULL,
            FirstName nvarchar(100) NOT NULL,
            Patronymic nvarchar(100) NULL,
            BirthDate date NOT NULL,
            Gender nvarchar(40) NOT NULL,
            Snils nvarchar(32) NULL,
            Email nvarchar(254) NULL,
            Citizenship nvarchar(200) NOT NULL,
            Phone nvarchar(40) NOT NULL,
            BirthPlace nvarchar(250) NOT NULL,
            Foreigner bit NOT NULL,
            Direction nvarchar(200) NOT NULL,
            Paid bit NOT NULL,
            Note nvarchar(150) NOT NULL
        );

        INSERT INTO @People VALUES
            (1, N'Соколов', N'Артём', N'Сергеевич', '2008-03-11', N'М',
             N'123-456-789 01', N'artyom.sokolov@example.test', N'Российская Федерация',
             N'+7 911 000-00-01', N'г. Санкт-Петербург', 0, N'Математика', 1, N'ВШТЭ-1'),
            (2, N'Петрова', N'Мария', N'Андреевна', '2008-02-21', N'Ж',
             N'123-456-789 02', N'maria.petrova@example.test', N'Российская Федерация',
             N'+7 911 000-00-02', N'г. Мурманск', 0, N'Математика', 1, N'ВШТЭ-2'),
            (3, N'Смирнов', N'Даниил', N'Олегович', '2007-10-06', N'М',
             NULL, N'daniil.smirnov@example.test', N'Беларусь',
             N'+375 29 000-00-03', N'г. Гомель', 1, N'Информатика', 1, N'ВШТЭ-3'),
            (4, N'Кузнецова', N'Анастасия', N'Игоревна', '2008-12-02', N'Ж',
             N'123-456-789 04', N'anastasia.kuznetsova@example.test', N'Российская Федерация',
             N'+7 911 000-00-04', N'г. Курск', 0, N'Русский язык', 1, N'ВШТЭ-4'),
            (5, N'Ахметова', N'Алия', N'Ринатовна', '2008-05-19', N'Ж',
             NULL, N'aliya.akhmetova@example.test', N'Казахстан',
             N'+7 701 000-00-05', N'г. Астана', 1, N'Математика', 0, N'ВШТЭ-5'),
            (6, N'Юсупов', N'Тимур', N'Бахтиёрович', '2007-09-14', N'М',
             NULL, N'timur.yusupov@example.test', N'Узбекистан',
             N'+998 90 000-00-06', N'г. Ташкент', 1, N'Информатика', 1, N'ВШТЭ-6');

        /* ---------- Адреса: прописка и фактическое проживание ---------- */
        DECLARE @Addr TABLE
        (
            N int PRIMARY KEY,
            Region nvarchar(200) NOT NULL,
            City nvarchar(200) NOT NULL,
            Street nvarchar(200) NOT NULL,
            House nvarchar(50) NOT NULL,
            Liter nvarchar(20) NULL,
            Flat nvarchar(50) NULL,
            SameAddress bit NOT NULL,
            RegionF nvarchar(200) NULL,
            CityF nvarchar(200) NULL,
            StreetF nvarchar(200) NULL,
            HouseF nvarchar(50) NULL,
            LiterF nvarchar(20) NULL,
            FlatF nvarchar(50) NULL
        );

        INSERT INTO @Addr VALUES
            (1, N'г. Санкт-Петербург', N'г. Санкт-Петербург', N'ул. Большая Морская', N'18', N'А', N'12', 1, NULL, NULL, NULL, NULL, NULL, NULL),
            (2, N'Мурманская область', N'г. Мурманск', N'ул. Ленина', N'7', NULL, N'34', 0, N'г. Санкт-Петербург', N'г. Санкт-Петербург', N'наб. реки Фонтанки', N'45', N'Б', N'8'),
            (3, N'Гомельская область', N'г. Гомель', N'ул. Советская', N'12', NULL, N'5', 0, N'г. Санкт-Петербург', N'г. Санкт-Петербург', N'ул. Садовая', N'21', N'А', N'117'),
            (4, N'Курская область', N'г. Курск', N'ул. Союзная', N'1', N'В', N'61', 1, NULL, NULL, NULL, NULL, NULL, NULL),
            (5, N'Карагандинская область', N'г. Астана', N'ул. Абая', N'5', NULL, N'9', 0, N'г. Санкт-Петербург', N'г. Санкт-Петербург', N'ул. Политехническая', N'29', NULL, N'302'),
            (6, N'Ташкентская область', N'г. Ташкент', N'ул. Навои', N'31', NULL, N'44', 0, N'г. Санкт-Петербург', N'г. Санкт-Петербург', N'ул. Бутлерова', N'15', N'К', N'76');

        INSERT INTO dbo.[Студенты]
            ([Фамилия], [Имя], [Отчество], [ДатаРождения], [Пол], [Снилс], [Email], [EmailПодтвержден],
             [ГражданствоId], [Телефон], [МестоРождения], [Заметки], [Иностранец],
             [Регион], [Город], [Улица], [Дом], [Литера], [Квартира], [ВводАдресаЧерезКладр],
             [СовпадаетСПропиской], [РегионФакт], [ГородФакт], [УлицаФакт], [ДомФакт],
             [ЛитераФакт], [КвартираФакт], [ВводАдресаЧерезКладрФакт])
        SELECT п.Surname, п.FirstName, п.Patronymic, п.BirthDate, п.Gender, п.Snils, п.Email, 1,
            г.ID, п.Phone, п.BirthPlace, п.Note, п.Foreigner,
            а.Region, а.City, а.Street, а.House, а.Liter, а.Flat, 0,
            а.SameAddress, а.RegionF, а.CityF, а.StreetF, а.HouseF, а.LiterF, а.FlatF, 0
        FROM @People п
        JOIN @Addr а ON а.N = п.N
        JOIN dbo.[Гражданство] г ON г.[Название] = п.Citizenship;

        /* ---------- Паспорта ---------- */
        DECLARE @Docs TABLE
        (
            N int PRIMARY KEY,
            Kind nvarchar(60) NOT NULL,
            Series nvarchar(40) NULL,
            Number nvarchar(60) NULL,
            IssuedBy nvarchar(250) NULL,
            DeptCode nvarchar(30) NULL,
            IssueDate date NULL,
            Place nvarchar(250) NULL
        );

        INSERT INTO @Docs VALUES
            (1, N'Паспорт', N'4006', N'123456', N'ГУ МВД России по Санкт-Петербургу и Ленинградской области', N'780-001', '2022-09-15', N'г. Санкт-Петербург'),
            (2, N'Паспорт', N'4708', N'234567', N'УМВД России по Мурманской области', N'510-002', '2022-10-04', N'г. Мурманск'),
            (3, N'Паспорт иностранного гражданина', N'AB', N'345678', N'Паспортно-визовая служба Республики Беларусь', N'000', '2021-06-11', N'г. Гомель'),
            (4, N'Паспорт', N'3810', N'456789', N'УМВД России по Курской области', N'460-003', '2023-01-20', N'г. Курск'),
            (5, N'Паспорт иностранного гражданина', N'KZ', N'567890', N'Министерство иностранных дел Республики Казахстан', N'000', '2022-03-08', N'г. Астана'),
            (6, N'Паспорт иностранного гражданина', N'UZ', N'678901', N'Министерство иностранных дел Республики Узбекистан', N'000', '2021-11-30', N'г. Ташкент');

        INSERT INTO dbo.[ДокументыЛичности]
            ([СтудентId], [ВидДокументаId], [Серия], [Номер], [ДатаВыдачи], [КемВыдан], [КодПодразделения], [МестоВыдачи])
        SELECT с.ID, в.ID, д.Series, д.Number, д.IssueDate, д.IssuedBy, д.DeptCode, д.Place
        FROM @Docs д
        JOIN @People п ON п.N = д.N
        JOIN dbo.[Студенты] с ON с.[Заметки] = п.Note
        JOIN dbo.[ВидыДокументов] в ON в.[Название] = д.Kind;

        /* ---------- Документы об образовании ---------- */
        DECLARE @Edu TABLE
        (
            N int PRIMARY KEY,
            Series nvarchar(40) NULL,
            Number nvarchar(60) NULL,
            Institution nvarchar(250) NULL,
            InstitutionType nvarchar(200) NOT NULL,
            Country nvarchar(200) NULL,
            Language nvarchar(200) NOT NULL,
            EducationType nvarchar(200) NOT NULL,
            DocKind nvarchar(60) NOT NULL,
            IssueDate date NULL
        );

        INSERT INTO @Edu VALUES
            (1, N'78АО', N'0001122', N'ГБОУ «Средняя школа № 12 г. Санкт-Петербурга»', N'Школа', N'Российская Федерация', N'Английский', N'Среднее общее', N'Аттестат', '2026-06-25'),
            (2, N'51АА', N'0002233', N'МБОУ «Лицей № 3 г. Мурманска»', N'Школа', N'Российская Федерация', N'Английский', N'Среднее общее', N'Аттестат', '2026-06-22'),
            (3, N'НБ', N'0003344', N'ГУО «Средняя школа № 8 г. Гомеля»', N'Школа', N'Беларусь', N'Английский', N'Среднее общее', N'Аттестат', '2026-06-20'),
            (4, N'46АБ', N'0004455', N'МБОУ «Средняя школа № 21 г. Курска»', N'Школа', N'Российская Федерация', N'Немецкий', N'Среднее общее', N'Аттестат', '2026-06-24'),
            (5, N'КЗ', N'0005566', N'ГУ «Школа-лицей № 5 г. Астаны»', N'Школа', N'Казахстан', N'Английский', N'Среднее общее', N'Аттестат', '2026-06-19'),
            (6, N'УЗ', N'0006677', N'ГУ «Средняя школа № 47 г. Ташкента»', N'Школа', N'Узбекистан', N'Английский', N'Среднее общее', N'Аттестат', '2026-06-21');

        INSERT INTO dbo.[ДокументыОбОбразовании]
            ([СтудентId], [ВидДокументаId], [Учреждение], [ТипУчебногоЗаведенияId], [СтранаId],
             [ЯзыкId], [ВидОбразованияId], [Серия], [Номер], [ДатаВыдачи])
        SELECT с.ID, вд.ID, о.Institution, ту.ID, стр.ID, яз.ID, во.ID, о.Series, о.Number, о.IssueDate
        FROM @Edu о
        JOIN @People п ON п.N = о.N
        JOIN dbo.[Студенты] с ON с.[Заметки] = п.Note
        JOIN dbo.[ВидыДокументов] вд ON вд.[Название] = о.DocKind
        JOIN dbo.[ТипыУчебныхЗаведений] ту ON ту.[Название] = о.InstitutionType
        JOIN dbo.[Гражданство] стр ON стр.[Название] = о.Country
        JOIN dbo.[ЯзыкиИзучения] яз ON яз.[Название] = о.Language
        JOIN dbo.[ВидыОбразования] во ON во.[Название] = о.EducationType;

        /* ---------- Заявления о приёме ---------- */
        INSERT INTO dbo.[ДокументыАбитуриента] ([СтудентId], [ВидДокументаId], [Серия], [Номер], [ДатаВыдачи])
        SELECT с.ID, вд.ID, N'', N'ВШТЭ-З-' + CONVERT(nvarchar(10), п.N), CAST('2026-06-28' AS date)
        FROM @People п
        JOIN dbo.[Студенты] с ON с.[Заметки] = п.Note
        JOIN dbo.[ВидыДокументов] вд ON вд.[Название] = N'Заявление о приёме';

        /* ---------- Семья: плательщики-родственники ---------- */
        DECLARE @Rel TABLE
        (
            N int PRIMARY KEY,
            Role nvarchar(40) NOT NULL,
            Surname nvarchar(100) NOT NULL,
            FirstName nvarchar(100) NOT NULL,
            Patronymic nvarchar(100) NULL,
            Phone nvarchar(40) NULL,
            Citizenship nvarchar(200) NOT NULL,
            DocKind nvarchar(60) NOT NULL,
            Series nvarchar(40) NULL,
            Number nvarchar(60) NULL,
            IssuedBy nvarchar(250) NULL,
            IssueDate date NULL,
            BirthPlace nvarchar(250) NULL,
            Region nvarchar(200) NULL,
            City nvarchar(200) NULL,
            Street nvarchar(200) NULL,
            House nvarchar(50) NULL,
            Flat nvarchar(50) NULL
        );

        INSERT INTO @Rel VALUES
            (2, N'Мать', N'Петрова', N'Ольга', N'Николаевна', N'+7 911 000-00-12', N'Российская Федерация',
             N'Паспорт', N'4708', N'765432', N'УМВД России по Мурманской области', '2015-04-20',
             N'г. Мурманск', N'Мурманская область', N'г. Мурманск', N'ул. Ленина', N'7', N'34'),
            (1, N'Отец', N'Соколов', N'Сергей', N'Викторович', N'+7 911 000-00-11', N'Российская Федерация',
             N'Паспорт', N'4006', N'654321', N'ГУ МВД России по Санкт-Петербургу и Ленинградской области', '2014-02-11',
             N'г. Санкт-Петербург', N'г. Санкт-Петербург', N'г. Санкт-Петербург', N'ул. Большая Морская', N'18', N'12'),
            (6, N'Отец', N'Юсупов', N'Бахтиёр', N'Ахмадович', N'+998 90 000-00-16', N'Узбекистан',
             N'Паспорт иностранного гражданина', N'UZ', N'112233', N'Министерство иностранных дел Республики Узбекистан', '2019-08-05',
             N'г. Ташкент', N'Ташкентская область', N'г. Ташкент', N'ул. Навои', N'31', N'44');

        INSERT INTO dbo.[СемьяСтудента]
            ([СтудентId], [Роль], [Фамилия], [Имя], [Отчество], [Телефон], [ГражданствоId], [ВидДокументаId],
             [Серия], [Номер], [КемВыдан], [ДатаВыдачи], [МестоРождения],
             [Регион], [Город], [Улица], [Дом], [Квартира], [СовпадаетСПропиской], [ВводАдресаЧерезКладр])
        SELECT с.ID, р.Role, р.Surname, р.FirstName, р.Patronymic, р.Phone, гр.ID, вд.ID,
            р.Series, р.Number, р.IssuedBy, р.IssueDate, р.BirthPlace,
            р.Region, р.City, р.Street, р.House, р.Flat, 0, 0
        FROM @Rel р
        JOIN @People п ON п.N = р.N
        JOIN dbo.[Студенты] с ON с.[Заметки] = п.Note
        JOIN dbo.[Гражданство] гр ON гр.[Название] = р.Citizenship
        JOIN dbo.[ВидыДокументов] вд ON вд.[Название] = р.DocKind;

        /* ---------- Заявления на курсы ---------- */
        DECLARE @Apps TABLE
        (
            N int PRIMARY KEY,
            StudentId int NOT NULL,
            DirectionId int NOT NULL,
            Paid bit NOT NULL,
            Code nvarchar(16) NOT NULL,
            Seq int NOT NULL
        );

        INSERT INTO @Apps (N, StudentId, DirectionId, Paid, Code, Seq)
        SELECT п.N, с.ID, н.ID, п.Paid,
            CASE н.[Название]
                WHEN N'Математика' THEN N'МАТ'
                WHEN N'Русский язык' THEN N'РУС'
                WHEN N'Информатика' THEN N'ИНФ'
                WHEN N'Физика' THEN N'ФИЗ'
                WHEN N'Химия' THEN N'ХИМ'
                WHEN N'История' THEN N'ИСТ'
                WHEN N'Обществознание' THEN N'ОБЩ'
                ELSE N'НАП'
            END,
            ROW_NUMBER() OVER (PARTITION BY н.[Название] ORDER BY п.N)
        FROM @People п
        JOIN dbo.[Студенты] с ON с.[Заметки] = п.Note
        JOIN dbo.[Программы обучения] н ON н.[Название] = п.Direction AND н.[ГодНабораId] = @YearId;

        INSERT INTO dbo.[ЗаявкиНаКурсы] ([СтудентId], [НаправлениеId], [Внебюджет], [НомерРегистрации])
        SELECT StudentId, DirectionId, Paid,
            N'ВШТЭ-' + CONVERT(nvarchar(4), @Year) + N'-' + Code + N'-' + CONVERT(nvarchar(10), Seq)
        FROM @Apps;

        INSERT INTO dbo.[НумерацияЗаявлений] ([Год], [Аббревиатура], [ПоследнийНомер])
        SELECT @Year, Code, MAX(Seq)
        FROM @Apps
        GROUP BY Code;

        /* ---------- Баллы вступительных испытаний ---------- */
        INSERT INTO dbo.[БаллыИспытаний] ([ЗаявкаId], [НаправлениеId], [ПредметId], [Балл])
        SELECT з.ID, з.[НаправлениеId], б.[ПредметId],
            CONVERT(tinyint, 56 + ((з.[СтудентId] * 13 + б.[ПредметId] * 7) % 40))
        FROM dbo.[ЗаявкиНаКурсы] з
        JOIN (
            SELECT [НаправлениеId], [ПредметId],
                ROW_NUMBER() OVER (PARTITION BY [НаправлениеId] ORDER BY [ПредметId]) AS rn
            FROM dbo.[ПредметыНаправлений]
        ) б ON б.[НаправлениеId] = з.[НаправлениеId] AND б.rn <= 2;

        /* ---------- Договоры ---------- */
        DECLARE @Deals TABLE
        (
            N int PRIMARY KEY,
            CustomerType tinyint NOT NULL,
            Estimate nvarchar(20) NOT NULL,
            Amount decimal(12, 2) NOT NULL,
            Number nvarchar(50) NOT NULL,
            DealDate date NOT NULL
        );

        INSERT INTO @Deals VALUES
            (1, 0, N'01', 24000.00, N'ВШТЭ-Д-2026-01', '2026-09-01'),
            (2, 1, N'03', 30000.00, N'ВШТЭ-Д-2026-02', '2026-09-03'),
            (3, 2, N'01', 27000.00, N'ВШТЭ-Д-2026-03', '2026-09-05'),
            (4, 0, N'02', 21000.00, N'ВШТЭ-Д-2026-04', '2026-09-07'),
            (6, 1, N'03', 30000.00, N'ВШТЭ-Д-2026-06', '2026-09-09');

        INSERT INTO dbo.[ДоговорыНаКурсы]
            ([ЗаявкаId], [СтудентId], [Внебюджет], [Номер], [Дата], [СметаId], [ТипЗаказчика],
             [РодительId], [Наименование], [ИНН], [КПП], [ОГРН], [ЮридическийАдрес],
             [РасчётныйСчёт], [БИК], [СуммаОбучения], [Заключён])
        SELECT з.ID, з.[СтудентId], з.[Внебюджет], д.Number, д.DealDate, см.ID, д.CustomerType,
            род.ID,
            CASE WHEN д.CustomerType = 2 THEN N'ООО «Учебный партнёр»' END,
            CASE WHEN д.CustomerType = 2 THEN N'7801234567' END,
            CASE WHEN д.CustomerType = 2 THEN N'780101001' END,
            CASE WHEN д.CustomerType = 2 THEN N'1157847000001' END,
            CASE WHEN д.CustomerType = 2 THEN N'191186, г. Санкт-Петербург, ул. Большая Морская, д. 18, лит. А' END,
            CASE WHEN д.CustomerType = 2 THEN N'40702810500000000004' END,
            CASE WHEN д.CustomerType = 2 THEN N'044030999' END,
            д.Amount, 1
        FROM @Deals д
        JOIN @Apps а ON а.N = д.N
        JOIN dbo.[ЗаявкиНаКурсы] з ON з.[СтудентId] = а.StudentId AND з.[НаправлениеId] = а.DirectionId
        JOIN dbo.[Сметы] см ON см.[Код] = д.Estimate
        LEFT JOIN dbo.[СемьяСтудента] род
            ON род.[СтудентId] = з.[СтудентId]
           AND д.CustomerType = 1
           AND род.[Роль] = (SELECT r.Role FROM @Rel r WHERE r.N = д.N);

        /* Маркер в «Заметках» был нужен только для соединений — теперь это номер дела. */
        UPDATE dbo.[Студенты]
        SET [НомерДела] = [Заметки],
            [Заметки] = N'Тестовая запись'
        WHERE [Заметки] LIKE N'ВШТЭ-%';

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH;
END
ELSE
    PRINT N'Тестовые данные уже загружены — шаг пропущен.';

SELECT с.[НомерДела] AS [Дело], с.[Полное_имя] AS [ФИО], гр.[Название] AS [Гражданство],
    с.[Город] AS [Город], з.[НомерРегистрации] AS [Заявление],
    н.[Название] AS [Направление],
    CASE WHEN з.[Внебюджет] = 1 THEN N'внебюджет' ELSE N'бюджет' END AS [Основание],
    ISNULL((SELECT SUM(б.[Балл]) FROM dbo.[БаллыИспытаний] б WHERE б.[ЗаявкаId] = з.ID), 0) AS [Баллы],
    COALESCE(до.[Номер], N'—') AS [Договор],
    (SELECT COUNT(*) FROM dbo.[ДокументыЛичности] дл WHERE дл.[СтудентId] = с.ID) AS [Докум. личности],
    (SELECT COUNT(*) FROM dbo.[ДокументыОбОбразовании] дэ WHERE дэ.[СтудентId] = с.ID) AS [Докум. образ.],
    (SELECT COUNT(*) FROM dbo.[СемьяСтудента] см2 WHERE см2.[СтудентId] = с.ID) AS [Родственники]
FROM dbo.[Студенты] с
JOIN dbo.[Гражданство] гр ON гр.ID = с.[ГражданствоId]
JOIN dbo.[ЗаявкиНаКурсы] з ON з.[СтудентId] = с.ID
JOIN dbo.[Программы обучения] н ON н.ID = з.[НаправлениеId]
LEFT JOIN dbo.[ДоговорыНаКурсы] до ON до.[ЗаявкаId] = з.ID
ORDER BY с.ID;
