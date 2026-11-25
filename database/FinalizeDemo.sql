-- Дополнение учебного набора из пяти карточек: ВШТЭ-1 ... ВШТЭ-5.
-- Выполняется после BazaUchetDev.sql. Данные документов и реквизиты вымышлены.
-- Повторный запуск восстанавливает тот же демонстрационный набор без дублей.
SET NOCOUNT ON;
SET XACT_ABORT ON;
IF DB_NAME() <> N'BazaUchetDev'
    THROW 50500, N'Выберите базу BazaUchetDev.', 1;
IF @@TRANCOUNT <> 0 OR (2 & @@OPTIONS) = 2
    THROW 50500, N'Откройте новое окно запроса SSMS.', 1;
IF COL_LENGTH(N'dbo.ДокументыЛичности', N'Статус') IS NOT NULL
    THROW 50500, N'Сначала выполните обновлённый BazaUchetDev.sql.', 1;

BEGIN TRY
    BEGIN TRANSACTION;
    DECLARE @People TABLE (N int PRIMARY KEY, ID int NOT NULL UNIQUE, ApplicationId int NOT NULL UNIQUE);
    INSERT INTO @People (N, ID, ApplicationId)
        SELECT v.N, с.ID, з.ID
        FROM (VALUES (1), (2), (3), (4), (5)) v(N)
        JOIN dbo.[Студенты] с WITH (UPDLOCK, HOLDLOCK)
            ON с.[НомерДела] = N'ВШТЭ-' + CONVERT(nvarchar(10), v.N)
        JOIN dbo.[ЗаявкиНаКурсы] з WITH (UPDLOCK, HOLDLOCK) ON з.[СтудентId] = с.ID
        WHERE с.[Заметки] LIKE N'Учебная запись%';
    IF (SELECT COUNT(*) FROM @People) <> 5
        THROW 50501, N'Нужны пять учебных карточек ВШТЭ-1 ... ВШТЭ-5, по одному заявлению у каждой. Изменения отменены.', 1;

    DECLARE @Russian int = (SELECT MIN(ID) FROM dbo.[Гражданство] WHERE [Название] = N'Российская Федерация'),
        @Belarus int = (SELECT MIN(ID) FROM dbo.[Гражданство] WHERE [Название] = N'Беларусь'),
        @Kazakhstan int = (SELECT MIN(ID) FROM dbo.[Гражданство] WHERE [Название] = N'Казахстан'),
        @Passport int = (SELECT MIN(ID) FROM dbo.[ВидыДокументов] WHERE [Название] = N'Паспорт' AND [ТипДокументаId] = 1),
        @ForeignPassport int = (SELECT MIN(ID) FROM dbo.[ВидыДокументов] WHERE [Название] = N'Паспорт иностранного гражданина' AND [ТипДокументаId] = 1),
        @Certificate int = (SELECT MIN(ID) FROM dbo.[ВидыДокументов] WHERE [Название] = N'Аттестат' AND [ТипДокументаId] = 2),
        @School int = (SELECT MIN(ID) FROM dbo.[ТипыУчебныхЗаведений] WHERE [Название] = N'Школа'),
        @English int = (SELECT MIN(ID) FROM dbo.[ЯзыкиИзучения] WHERE [Название] = N'Английский'),
        @Education int = (SELECT MIN(ID) FROM dbo.[ВидыОбразования] WHERE [Название] = N'Среднее общее'),
        @Estimate int = (SELECT MIN(ID) FROM dbo.[Сметы] WHERE [Код] = N'01'),
        @Intensive int = (SELECT MIN(ID) FROM dbo.[Сметы] WHERE [Код] = N'03');
    IF @Russian IS NULL OR @Belarus IS NULL OR @Kazakhstan IS NULL OR @Passport IS NULL
        OR @Certificate IS NULL OR @School IS NULL OR @English IS NULL OR @Education IS NULL
        OR @Estimate IS NULL OR @Intensive IS NULL
        THROW 50502, N'Не найдены справочные записи из переданной учебной базы. Изменения отменены.', 1;
    IF @ForeignPassport IS NULL
    BEGIN
        INSERT INTO dbo.[ВидыДокументов] ([Название], [ТипДокументаId]) VALUES (N'Паспорт иностранного гражданина', 1);
        SET @ForeignPassport = CONVERT(int, SCOPE_IDENTITY());
    END;

    -- Используются направления из переданной базы; их названия и предметы сохраняются.
    DECLARE @Codes TABLE ([Название] nvarchar(200), Code nvarchar(16));
    INSERT INTO @Codes VALUES
        (N'01.03.02 Прикладная математика и информатика', N'МАТИНФ'),
        (N'09.03.02 Информационные системы и технологии', N'ИСТ'),
        (N'09.03.03 Прикладная информатика', N'ПРИ'),
        (N'13.03.01 Теплоэнергетика и теплотехника', N'ТЕП'),
        (N'13.03.02 Электроэнергетика и электротехника', N'ЭЛ'),
        (N'38.03.01 Экономика', N'ЭКОН'),
        (N'54.03.01 Дизайн', N'ДИЗ');
    UPDATE н SET [Аббревиатура] = к.Code
        FROM dbo.[Программы обучения] н
        JOIN @Codes к ON к.[Название] = н.[Название]
        JOIN dbo.[Подразделения] п ON п.ID = н.[ПодразделениеId] AND п.[Название] = N'ВШТЭ';
    IF EXISTS (SELECT 1 FROM @People л JOIN dbo.[ЗаявкиНаКурсы] з ON з.ID = л.ApplicationId
        JOIN dbo.[Программы обучения] н ON н.ID = з.[НаправлениеId]
        LEFT JOIN @Codes к ON к.[Название] = н.[Название] WHERE к.Code IS NULL)
        THROW 50502, N'Направления учебных карточек отличаются от переданной базы. Изменения отменены.', 1;
    IF NOT EXISTS (SELECT 1 FROM @People а JOIN @People б ON а.N = 1 AND б.N = 5
        JOIN dbo.[ЗаявкиНаКурсы] з1 ON з1.ID = а.ApplicationId
        JOIN dbo.[ЗаявкиНаКурсы] з5 ON з5.ID = б.ApplicationId
        WHERE з1.[НаправлениеId] = з5.[НаправлениеId])
        THROW 50502, N'Для общего рейтинга ВШТЭ-1 и ВШТЭ-5 должны иметь одно направление. Изменения отменены.', 1;

    -- Существующие ФИО, даты рождения, контакты и введённые баллы ВШТЭ-1 ... ВШТЭ-3 сохраняются.
    UPDATE с SET [Заметки] = N'Учебная запись №' + CONVERT(nvarchar(10), л.N)
            + N'. Демонстрационные документы и реквизиты вымышлены.'
        FROM dbo.[Студенты] с JOIN @People л ON л.ID = с.ID;
    UPDATE с SET [Снилс] = v.Snils
        FROM dbo.[Студенты] с JOIN @People л ON л.ID = с.ID
        JOIN (VALUES (1, N'901-000-001 89'), (2, N'901-000-002 90'), (4, N'901-000-004 92')) v(N, Snils) ON v.N = л.N;
    UPDATE с SET [Регион] = N'Курская обл', [Город] = N'г Курск', [Улица] = N'ул Союзная'
        FROM dbo.[Студенты] с JOIN @People л ON л.ID = с.ID WHERE л.N = 1;

    UPDATE с SET [ГражданствоId] = @Russian, [Иностранец] = 0,
        [Регион] = N'Санкт-Петербург г', [Город] = N'г. Санкт-Петербург', [Улица] = N'пр-кт Энгельса',
        [Дом] = N'47', [Литера] = N'А', [Квартира] = N'12', [ВводАдресаЧерезКладр] = 1,
        [СовпадаетСПропиской] = 1, [РегионФакт] = NULL, [ГородФакт] = NULL, [УлицаФакт] = NULL,
        [ДомФакт] = NULL, [ЛитераФакт] = NULL, [КвартираФакт] = NULL, [ВводАдресаЧерезКладрФакт] = 1
        FROM dbo.[Студенты] с JOIN @People л ON л.ID = с.ID WHERE л.N = 4;
    UPDATE с SET [ГражданствоId] = @Belarus, [Иностранец] = 1, [Снилс] = NULL,
        [Регион] = N'Гомельская область', [Город] = N'Гомель', [Улица] = N'Советская',
        [Дом] = N'24', [Литера] = NULL, [Квартира] = N'9', [ВводАдресаЧерезКладр] = 0,
        [СовпадаетСПропиской] = 0, [РегионФакт] = N'Санкт-Петербург г', [ГородФакт] = N'г. Санкт-Петербург',
        [УлицаФакт] = N'пр-кт Науки', [ДомФакт] = N'18', [ЛитераФакт] = NULL, [КвартираФакт] = N'36',
        [ВводАдресаЧерезКладрФакт] = 1
        FROM dbo.[Студенты] с JOIN @People л ON л.ID = с.ID WHERE л.N = 5;

    DECLARE @Identity TABLE (N int PRIMARY KEY, Kind int, Series nvarchar(40), Number nvarchar(60),
        Issued date, Issuer nvarchar(250), Dept nvarchar(30), Place nvarchar(250));
    INSERT INTO @Identity
        SELECT 1, @Passport, N'4021', N'700001', DATEADD(day, 1, DATEADD(year, 20, с.[ДатаРождения])), N'Учебный образец: МВД по Курской области', N'460-001', N'Курск'
        FROM dbo.[Студенты] с JOIN @People л ON л.ID = с.ID WHERE л.N = 1;
    INSERT INTO @Identity
        SELECT 2, @Passport, N'4022', N'700002', DATEADD(day, 1, DATEADD(year, 14, с.[ДатаРождения])), N'Учебный образец: МВД по Мурманской области', N'510-001', N'Мурманск'
        FROM dbo.[Студенты] с JOIN @People л ON л.ID = с.ID WHERE л.N = 2;
    INSERT INTO @Identity VALUES
        (3, @ForeignPassport, NULL, N'N12345678', '20241125', N'Учебный образец: МВД Республики Казахстан', NULL, N'Астана'),
        (4, @Passport, N'4021', N'700004', '20211007', N'Учебный образец: МВД по Санкт-Петербургу и Ленинградской области', N'780-101', N'Санкт-Петербург'),
        (5, @ForeignPassport, N'HB', N'7000005', '20241203', N'Учебный образец: отдел по гражданству и миграции г. Гомеля', NULL, N'Гомель');
    IF EXISTS (SELECT 1 FROM @People л JOIN dbo.[ДокументыЛичности] д ON д.[СтудентId] = л.ID
        GROUP BY л.N HAVING COUNT(*) > 1)
        THROW 50503, N'В учебной карточке больше одного документа личности. Изменения отменены для сохранения документов.', 1;
    UPDATE д SET [ВидДокументаId] = v.Kind, [Серия] = v.Series, [Номер] = v.Number,
        [ДатаВыдачи] = v.Issued, [КемВыдан] = v.Issuer, [КодПодразделения] = v.Dept, [МестоВыдачи] = v.Place
        FROM dbo.[ДокументыЛичности] д JOIN @People л ON л.ID = д.[СтудентId] JOIN @Identity v ON v.N = л.N;
    INSERT INTO dbo.[ДокументыЛичности] ([СтудентId], [ВидДокументаId], [Серия], [Номер], [ДатаВыдачи], [КемВыдан], [КодПодразделения], [МестоВыдачи])
        SELECT л.ID, v.Kind, v.Series, v.Number, v.Issued, v.Issuer, v.Dept, v.Place
        FROM @People л JOIN @Identity v ON v.N = л.N
        WHERE NOT EXISTS (SELECT 1 FROM dbo.[ДокументыЛичности] д WHERE д.[СтудентId] = л.ID);

    DECLARE @Schools TABLE (N int PRIMARY KEY, School nvarchar(250), Country int, Issued date);
    INSERT INTO @Schools VALUES (4, N'Средняя школа № 404 (учебный пример)', @Russian, '20250627'),
        (5, N'Средняя школа № 55 г. Гомеля (учебный пример)', @Belarus, '20260619');
    IF EXISTS (SELECT 1 FROM @People л JOIN dbo.[ДокументыОбОбразовании] д ON д.[СтудентId] = л.ID
        GROUP BY л.N HAVING COUNT(*) > 1)
        THROW 50503, N'В учебной карточке больше одного документа об образовании. Изменения отменены для сохранения документов.', 1;
    UPDATE д SET [Серия] = NULL, [Номер] = N'078240100000' + CONVERT(nvarchar(1), л.N),
        [ДатаВыдачи] = CASE л.N WHEN 1 THEN CONVERT(date, '20190628') WHEN 2 THEN CONVERT(date, '20260626') ELSE д.[ДатаВыдачи] END
        FROM dbo.[ДокументыОбОбразовании] д JOIN @People л ON л.ID = д.[СтудентId] WHERE л.N <= 3;
    UPDATE д SET [ВидДокументаId] = @Certificate, [Учреждение] = v.School, [ТипУчебногоЗаведенияId] = @School,
        [СтранаId] = v.Country, [ЯзыкId] = @English, [ВидОбразованияId] = @Education,
        [Серия] = NULL, [Номер] = N'078240100000' + CONVERT(nvarchar(1), л.N), [ДатаВыдачи] = v.Issued
        FROM dbo.[ДокументыОбОбразовании] д JOIN @People л ON л.ID = д.[СтудентId] JOIN @Schools v ON v.N = л.N;
    INSERT INTO dbo.[ДокументыОбОбразовании] ([СтудентId], [ВидДокументаId], [Учреждение], [ТипУчебногоЗаведенияId], [СтранаId], [ЯзыкId], [ВидОбразованияId], [Серия], [Номер], [ДатаВыдачи])
        SELECT л.ID, @Certificate, v.School, @School, v.Country, @English, @Education, NULL,
            N'078240100000' + CONVERT(nvarchar(1), л.N), v.Issued
        FROM @People л JOIN @Schools v ON v.N = л.N
        WHERE NOT EXISTS (SELECT 1 FROM dbo.[ДокументыОбОбразовании] д WHERE д.[СтудентId] = л.ID);

    -- Существующая мать ВШТЭ-1 остаётся заказчиком; исправляются учебные реквизиты.
    UPDATE р SET [Телефон] = N'+70000000101', [Серия] = N'4019', [Номер] = N'600001',
        [ДатаВыдачи] = '20190315', [КодПодразделения] = N'460-001', [Снилс] = N'901-000-101 92', [Инн] = N'781200000190'
        FROM dbo.[СемьяСтудента] р
        JOIN dbo.[ДоговорыНаКурсы] д ON д.[РодительId] = р.ID AND д.[СтудентId] = р.[СтудентId]
        JOIN @People л ON л.ID = д.[СтудентId] WHERE л.N = 1 AND д.[ТипЗаказчика] = 1;
    DECLARE @Relatives TABLE (N int PRIMARY KEY, Role nvarchar(40), Surname nvarchar(100), Name nvarchar(100), Patronymic nvarchar(100),
        Phone nvarchar(40), Country int, Kind int, Series nvarchar(40), Number nvarchar(60), Issued date, Issuer nvarchar(250), Dept nvarchar(30),
        Birthplace nvarchar(250), Snils nvarchar(40), Inn nvarchar(20), Region nvarchar(200), City nvarchar(200), Street nvarchar(200), House nvarchar(50), Apartment nvarchar(50), Kladr bit);
    INSERT INTO @Relatives VALUES
        (4, N'Отец', N'Смирнов', N'Олег', N'Викторович', N'+70000000104', @Russian, @Passport, N'4019', N'600004', '20190418',
            N'Учебный образец: МВД по Санкт-Петербургу и Ленинградской области', N'780-101', N'Санкт-Петербург', N'901-000-104 95', NULL,
            N'Санкт-Петербург г', N'г. Санкт-Петербург', N'пр-кт Энгельса', N'47', N'12', 1),
        (5, N'Мать', N'Кузнецова', N'Ольга', N'Викторовна', N'+70000000105', @Belarus, @ForeignPassport, N'HB', N'6000005', '20220615',
            N'Учебный образец: отдел по гражданству и миграции г. Гомеля', NULL, N'Гомель', NULL, NULL,
            N'Гомельская область', N'Гомель', N'Советская', N'24', N'9', 0);
    IF EXISTS (SELECT 1 FROM @People л JOIN @Relatives v ON v.N = л.N
        JOIN dbo.[СемьяСтудента] р ON р.[СтудентId] = л.ID AND р.[Роль] = v.Role
        WHERE р.[Фамилия] <> v.Surname OR р.[Имя] <> v.Name OR ISNULL(р.[Отчество], N'') <> v.Patronymic)
        THROW 50503, N'Родственник в ВШТЭ-4 или ВШТЭ-5 уже заполнен иначе. Изменения отменены для сохранения данных.', 1;
    INSERT INTO dbo.[СемьяСтудента] ([СтудентId], [Роль], [Фамилия], [Имя], [Отчество], [Телефон], [ГражданствоId], [ВидДокументаId], [Серия], [Номер],
        [КемВыдан], [ДатаВыдачи], [КодПодразделения], [МестоРождения], [Снилс], [Инн], [Регион], [Город], [Улица], [Дом], [Квартира], [ВводАдресаЧерезКладр], [СовпадаетСПропиской], [ВводАдресаЧерезКладрФакт])
        SELECT л.ID, v.Role, v.Surname, v.Name, v.Patronymic, v.Phone, v.Country, v.Kind, v.Series, v.Number,
            v.Issuer, v.Issued, v.Dept, v.Birthplace, v.Snils, v.Inn, v.Region, v.City, v.Street, v.House, v.Apartment, v.Kladr, 1, v.Kladr
        FROM @People л JOIN @Relatives v ON v.N = л.N
        WHERE NOT EXISTS (SELECT 1 FROM dbo.[СемьяСтудента] р WHERE р.[СтудентId] = л.ID AND р.[Роль] = v.Role);
    DECLARE @Mother int = (SELECT MIN(р.ID) FROM dbo.[СемьяСтудента] р JOIN @People л ON л.ID = р.[СтудентId]
        WHERE л.N = 5 AND р.[Роль] = N'Мать' AND р.[Фамилия] = N'Кузнецова' AND р.[Имя] = N'Ольга');
    IF @Mother IS NULL THROW 50503, N'Не найден родитель-заказчик ВШТЭ-5.', 1;

    -- Бюджетная карточка уже имеется; существующие основания оплаты не меняются.
    IF EXISTS (SELECT 1 FROM @People л JOIN dbo.[ЗаявкиНаКурсы] з ON з.ID = л.ApplicationId
        WHERE (л.N = 2 AND з.[Внебюджет] <> 0) OR (л.N <> 2 AND з.[Внебюджет] <> 1))
        THROW 50504, N'Основания оплаты отличаются от согласованного учебного набора. Изменения отменены.', 1;
    UPDATE д SET [Дата] = CONVERT(date, з.[ДатаСоздания])
        FROM dbo.[ДоговорыНаКурсы] д JOIN @People л ON л.ID = д.[СтудентId]
        JOIN dbo.[ЗаявкиНаКурсы] з ON з.ID = л.ApplicationId
        WHERE л.N = 3 AND д.[ЗаявкаId] = л.ApplicationId AND д.[Дата] < CONVERT(date, з.[ДатаСоздания]);
    DECLARE @Contracts TABLE (N int PRIMARY KEY, Number nvarchar(50), Estimate int, Payer tinyint, Relative int,
        Company nvarchar(250), Inn nvarchar(12), Kpp nvarchar(9), Ogrn nvarchar(13), LegalAddress nvarchar(300), Account nvarchar(20), Bik nvarchar(9), Tuition decimal(12,2));
    INSERT INTO @Contracts VALUES
        (4, N'ВШТЭ-Д-2026-4', @Intensive, 2, NULL, N'ООО «Демо Подготовка» (вымышленная организация)', N'7812000014', N'781201001', N'1267800000016',
            N'Учебный пример: г. Санкт-Петербург, Учебная улица, д. 1', N'40702810500000000004', N'044030999', 24000),
        (5, N'ВШТЭ-Д-2026-5', @Estimate, 1, @Mother, NULL, NULL, NULL, NULL, NULL, NULL, NULL, 18000);
    UPDATE д SET [Номер] = v.Number, [Дата] = CONVERT(date, з.[ДатаСоздания]), [СметаId] = v.Estimate,
        [ТипЗаказчика] = v.Payer, [РодительId] = v.Relative, [Наименование] = v.Company,
        [ИНН] = v.Inn, [КПП] = v.Kpp, [ОГРН] = v.Ogrn, [ЮридическийАдрес] = v.LegalAddress,
        [РасчётныйСчёт] = v.Account, [БИК] = v.Bik, [СуммаОбучения] = v.Tuition, [Заключён] = 1
        FROM dbo.[ДоговорыНаКурсы] д JOIN @People л ON л.ApplicationId = д.[ЗаявкаId]
        JOIN @Contracts v ON v.N = л.N JOIN dbo.[ЗаявкиНаКурсы] з ON з.ID = л.ApplicationId;
    INSERT INTO dbo.[ДоговорыНаКурсы] ([ЗаявкаId], [СтудентId], [Номер], [Дата], [СметаId], [ТипЗаказчика], [РодительId], [Наименование], [ИНН], [КПП], [ОГРН], [ЮридическийАдрес], [РасчётныйСчёт], [БИК], [СуммаОбучения], [Заключён])
        SELECT л.ApplicationId, л.ID, v.Number, CONVERT(date, з.[ДатаСоздания]), v.Estimate, v.Payer, v.Relative,
            v.Company, v.Inn, v.Kpp, v.Ogrn, v.LegalAddress, v.Account, v.Bik, v.Tuition, 1
        FROM @People л JOIN @Contracts v ON v.N = л.N JOIN dbo.[ЗаявкиНаКурсы] з ON з.ID = л.ApplicationId
        WHERE NOT EXISTS (SELECT 1 FROM dbo.[ДоговорыНаКурсы] д WHERE д.[ЗаявкаId] = л.ApplicationId);

    DECLARE @Marks TABLE (N int, Subject nvarchar(100), Score tinyint);
    INSERT INTO @Marks VALUES (4, N'Русский язык', 82), (4, N'Математика', 78), (4, N'Физика', 84),
        (5, N'Русский язык', 94), (5, N'Математика', 89), (5, N'Обществознание', 85);
    IF (SELECT COUNT(*) FROM @Marks v JOIN @People л ON л.N = v.N
        JOIN dbo.[ЗаявкиНаКурсы] з ON з.ID = л.ApplicationId
        JOIN dbo.[ПредметыНаправлений] пн ON пн.[НаправлениеId] = з.[НаправлениеId]
        JOIN dbo.[Предметы] п ON п.ID = пн.[ПредметId] AND п.[Название] = v.Subject) <> 6
        THROW 50504, N'Предметы направлений ВШТЭ-4 и ВШТЭ-5 отличаются от исходной учебной базы.', 1;
    UPDATE б SET [Балл] = v.Score
        FROM dbo.[БаллыИспытаний] б JOIN @People л ON л.ApplicationId = б.[ЗаявкаId]
        JOIN dbo.[Предметы] п ON п.ID = б.[ПредметId] JOIN @Marks v ON v.N = л.N AND v.Subject = п.[Название];
    INSERT INTO dbo.[БаллыИспытаний] ([ЗаявкаId], [НаправлениеId], [ПредметId], [Балл])
        SELECT л.ApplicationId, з.[НаправлениеId], п.ID, v.Score
        FROM @Marks v JOIN @People л ON л.N = v.N JOIN dbo.[ЗаявкиНаКурсы] з ON з.ID = л.ApplicationId
        JOIN dbo.[ПредметыНаправлений] пн ON пн.[НаправлениеId] = з.[НаправлениеId]
        JOIN dbo.[Предметы] п ON п.ID = пн.[ПредметId] AND п.[Название] = v.Subject
        WHERE NOT EXISTS (SELECT 1 FROM dbo.[БаллыИспытаний] б WHERE б.[ЗаявкаId] = л.ApplicationId AND б.[ПредметId] = п.ID);

    -- Номер приводится к текущему направлению. Уже корректные номера не меняются.
    -- Старые значения счётчиков сохраняются, чтобы номера не использовались повторно.
    DECLARE @App int, @Year int, @Code nvarchar(16), @Prefix nvarchar(64), @Current bigint, @Highest bigint, @Next bigint;
    DECLARE DemoNumbers CURSOR LOCAL STATIC READ_ONLY FOR
        SELECT з.ID, г.[Год], н.[Аббревиатура]
        FROM @People л JOIN dbo.[ЗаявкиНаКурсы] з ON з.ID = л.ApplicationId
        JOIN dbo.[Программы обучения] н ON н.ID = з.[НаправлениеId]
        JOIN dbo.[ГодыНабора] г ON г.ID = н.[ГодНабораId] ORDER BY л.N;
    OPEN DemoNumbers;
    FETCH NEXT FROM DemoNumbers INTO @App, @Year, @Code;
    WHILE @@FETCH_STATUS = 0
    BEGIN
        SET @Prefix = N'ВШТЭ-' + CONVERT(nvarchar(4), @Year) + N'-' + @Code + N'-';
        IF NOT EXISTS (SELECT 1 FROM dbo.[ЗаявкиНаКурсы] WHERE ID = @App
            AND LEFT([НомерРегистрации], LEN(@Prefix)) = @Prefix
            AND TRY_CONVERT(bigint, SUBSTRING([НомерРегистрации], LEN(@Prefix) + 1, 64)) > 0)
        BEGIN
            SET @Current = NULL;
            SELECT @Current = [ПоследнийНомер] FROM dbo.[НумерацияЗаявлений] WITH (UPDLOCK, HOLDLOCK)
                WHERE [Год] = @Year AND [Аббревиатура] = @Code;
            SELECT @Highest = ISNULL(MAX(TRY_CONVERT(bigint, SUBSTRING([НомерРегистрации], LEN(@Prefix) + 1, 64))), 0)
                FROM dbo.[ЗаявкиНаКурсы] WITH (UPDLOCK, HOLDLOCK) WHERE LEFT([НомерРегистрации], LEN(@Prefix)) = @Prefix;
            SET @Next = CASE WHEN ISNULL(@Current, 0) > @Highest THEN ISNULL(@Current, 0) ELSE @Highest END + 1;
            UPDATE dbo.[НумерацияЗаявлений] SET [ПоследнийНомер] = @Next WHERE [Год] = @Year AND [Аббревиатура] = @Code;
            IF @@ROWCOUNT = 0 INSERT INTO dbo.[НумерацияЗаявлений] ([Год], [Аббревиатура], [ПоследнийНомер]) VALUES (@Year, @Code, @Next);
            UPDATE dbo.[ЗаявкиНаКурсы] SET [НомерРегистрации] = @Prefix + CONVERT(nvarchar(20), @Next) WHERE ID = @App;
        END;
        FETCH NEXT FROM DemoNumbers INTO @App, @Year, @Code;
    END;
    CLOSE DemoNumbers;
    DEALLOCATE DemoNumbers;

    IF EXISTS (SELECT 1 FROM @People л JOIN dbo.[Студенты] с ON с.ID = л.ID
        JOIN dbo.[ДокументыЛичности] д ON д.[СтудентId] = с.ID
        WHERE д.[ДатаВыдачи] < с.[ДатаРождения] OR д.[ДатаВыдачи] > CONVERT(date, SYSDATETIME())
            OR (д.[ВидДокументаId] = @Passport AND д.[ДатаВыдачи] < DATEADD(year, 14, с.[ДатаРождения])))
        THROW 50505, N'Нарушена хронология выдачи документа личности. Изменения отменены.', 1;
    IF EXISTS (SELECT 1 FROM @People л JOIN dbo.[Студенты] с ON с.ID = л.ID
        JOIN dbo.[ДокументыОбОбразовании] д ON д.[СтудентId] = с.ID
        WHERE д.[ДатаВыдачи] < с.[ДатаРождения] OR д.[ДатаВыдачи] > CONVERT(date, SYSDATETIME()))
        THROW 50505, N'Нарушена хронология документа об образовании. Изменения отменены.', 1;
    IF EXISTS (SELECT 1 FROM @People л JOIN dbo.[ДоговорыНаКурсы] д ON д.[ЗаявкаId] = л.ApplicationId
        JOIN dbo.[ЗаявкиНаКурсы] з ON з.ID = д.[ЗаявкаId] JOIN dbo.[Студенты] с ON с.ID = л.ID
        LEFT JOIN dbo.[СемьяСтудента] р ON р.ID = д.[РодительId] AND р.[СтудентId] = с.ID
        WHERE д.[Заключён] <> 1 OR д.[СуммаОбучения] <= 0 OR д.[Дата] < CONVERT(date, з.[ДатаСоздания])
            OR д.[Дата] > CONVERT(date, SYSDATETIME())
            OR (д.[ТипЗаказчика] = 1 AND р.ID IS NULL)
            OR (д.[ТипЗаказчика] = 0 AND д.[Дата] < DATEADD(year, 18, с.[ДатаРождения])))
        THROW 50505, N'Нарушены условия учебного договора. Изменения отменены.', 1;
    IF (SELECT COUNT(*) FROM dbo.[ДоговорыНаКурсы] д JOIN @People л ON л.ApplicationId = д.[ЗаявкаId]) <> 4
        THROW 50505, N'В учебном наборе должны быть четыре договора и одно бюджетное заявление.', 1;

    -- Проверяются связи адреса со справочником, а не только заполненность строк.
    IF EXISTS (
        SELECT 1 FROM @People л JOIN dbo.[Студенты] с ON с.ID = л.ID
        CROSS APPLY (VALUES
            (с.[ВводАдресаЧерезКладр], с.[Регион], с.[Город], с.[Улица]),
            (IIF(с.[СовпадаетСПропиской] = 0, с.[ВводАдресаЧерезКладрФакт], 0), с.[РегионФакт], с.[ГородФакт], с.[УлицаФакт])
        ) а(UseKladr, Region, City, Street)
        WHERE а.UseKladr = 1 AND NOT EXISTS (
            SELECT 1 FROM dbo.[КладрРегионы] р
            JOIN dbo.[КладрНаселенныеПункты] г ON г.[РегионId] = р.ID
            JOIN dbo.[КладрУлицы] у ON у.[НаселенныйПунктId] = г.ID
            WHERE р.[Название] = а.Region AND у.[Название] = а.Street
                AND (г.[Название] = а.City OR (а.Region = N'Санкт-Петербург г'
                    AND а.City = N'г. Санкт-Петербург' AND г.[Название] IN (N'г Ленинград', N'г Санкт-Петербург', N'г. Санкт-Петербург')))
        )
    ) THROW 50506, N'Адрес не найден в текущем КЛАДР. Изменения отменены; проверьте полноту адресного справочника.', 1;

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;

SELECT с.[НомерДела], с.[Полное_имя] AS [ФИО], н.[Название] AS [Направление],
    з.[НомерРегистрации] AS [Номер заявления], CASE WHEN з.[Внебюджет] = 0 THEN N'Бюджет' ELSE N'Внебюджет' END AS [Основание],
    CASE д.[ТипЗаказчика] WHEN 0 THEN N'Сам за себя' WHEN 1 THEN N'Родитель' WHEN 2 THEN N'Юридическое лицо' END AS [Заказчик],
    д.[Номер] AS [Договор], д.[СуммаОбучения] AS [Сумма], д.[Заключён],
    (SELECT SUM(CONVERT(int, б.[Балл])) FROM dbo.[БаллыИспытаний] б WHERE б.[ЗаявкаId] = з.ID) AS [Сумма внесённых баллов]
FROM dbo.[Студенты] с JOIN dbo.[ЗаявкиНаКурсы] з ON з.[СтудентId] = с.ID
JOIN dbo.[Программы обучения] н ON н.ID = з.[НаправлениеId]
LEFT JOIN dbo.[ДоговорыНаКурсы] д ON д.[ЗаявкаId] = з.ID
WHERE с.[НомерДела] IN (N'ВШТЭ-1', N'ВШТЭ-2', N'ВШТЭ-3', N'ВШТЭ-4', N'ВШТЭ-5') ORDER BY с.ID;
