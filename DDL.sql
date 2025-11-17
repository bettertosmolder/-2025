CREATE TABLE Материал
(
	МатериалНомер  integer  IDENTITY (1,1) ,
	Материал  varchar(40)  NULL ,
	Цена  integer  NULL ,
	 PRIMARY KEY   NONCLUSTERED (МатериалНомер  ASC)
)
go


CREATE TABLE Состояние
(
	СостояниеНомер  integer  IDENTITY (1,1) ,
	Состояние  varchar(40)  NULL ,
	 PRIMARY KEY   CLUSTERED (СостояниеНомер  ASC)
)
go


CREATE TABLE Сотрудник
(
	СотрудникНомер  integer  IDENTITY (1,1) ,
	ФИО  varchar(40)  NULL ,
	Телефон  varchar(40)  NULL ,
	ПраваДоступа  varchar(40)  NULL ,
	Логин  varchar(40)  NULL ,
	Пароль  varchar(40)  NULL ,
	 PRIMARY KEY   CLUSTERED (СотрудникНомер  ASC)
)
go


CREATE TABLE Клиент
(
	ФИО  varchar(40)  NULL ,
	Телефон  varchar(40)  NULL ,
	Адрес  varchar(40)  NULL ,
	КлиентНомер  integer  IDENTITY (1,1) ,
	Реквизиты  varchar(40)  NULL ,
	 PRIMARY KEY   NONCLUSTERED (КлиентНомер  ASC)
)
go


CREATE TABLE Оборудование
(
	ОборудованиеНомер  integer  IDENTITY (1,1) ,
	Модель  varchar(40)  NULL ,
	Описание  varchar(400)  NULL ,
	 PRIMARY KEY   NONCLUSTERED (ОборудованиеНомер  ASC)
)
go


CREATE TABLE Заявка
(
	ЗаявкаНомер  integer  IDENTITY (1,1) ,
	ДатаЗаявки  date  NULL ,
	Примечание  varchar(40)  NULL ,
	СостояниеНомер  integer  NOT NULL ,
	ДатаГотовности  date  NULL ,
	СотрудникНомер  integer  NOT NULL ,
	КлиентНомер  integer  NOT NULL ,
	ОборудованиеНомер  integer  NOT NULL ,
	 PRIMARY KEY   CLUSTERED (ЗаявкаНомер  ASC),
	 FOREIGN KEY (СостояниеНомер) REFERENCES Состояние(СостояниеНомер)
		ON DELETE CASCADE
		ON UPDATE CASCADE,
 FOREIGN KEY (СотрудникНомер) REFERENCES Сотрудник(СотрудникНомер)
		ON DELETE CASCADE
		ON UPDATE CASCADE,
 FOREIGN KEY (КлиентНомер) REFERENCES Клиент(КлиентНомер)
		ON DELETE CASCADE
		ON UPDATE CASCADE,
 FOREIGN KEY (ОборудованиеНомер) REFERENCES Оборудование(ОборудованиеНомер)
		ON DELETE CASCADE
		ON UPDATE CASCADE
)
go


CREATE TABLE МатериалыЗаявки
(
	МатериалыНомер  integer  IDENTITY (1,1) ,
	МатериалНомер  integer  NOT NULL ,
	ЗаявкаНомер  integer  NOT NULL ,
	Количество  integer  NULL ,
	 PRIMARY KEY   NONCLUSTERED (МатериалыНомер  ASC),
	 FOREIGN KEY (МатериалНомер) REFERENCES Материал(МатериалНомер)
		ON DELETE CASCADE
		ON UPDATE CASCADE,
 FOREIGN KEY (ЗаявкаНомер) REFERENCES Заявка(ЗаявкаНомер)
		ON DELETE CASCADE
		ON UPDATE CASCADE
)
go


CREATE TABLE Отметка
(
	ОтметкаНомер  integer  IDENTITY (1,1) ,
	Отметка  varchar(40)  NULL ,
	 PRIMARY KEY   CLUSTERED (ОтметкаНомер  ASC)
)
go


CREATE TABLE Услуга
(
	Наименование  varchar(40)  NULL ,
	УслугаНомер  integer  IDENTITY (1,1) ,
	Стоимость  integer  NULL ,
	 PRIMARY KEY   CLUSTERED (УслугаНомер  ASC)
)
go


CREATE TABLE Облуживание
(
	ЗаявкаНомер  integer  NOT NULL ,
	ОтметкаНомер  integer  NOT NULL ,
	УслугаНомер  integer  NOT NULL ,
	ОблуживаниеНомер  integer  IDENTITY (1,1) ,
	 PRIMARY KEY   CLUSTERED (ОблуживаниеНомер  ASC),
	 FOREIGN KEY (ЗаявкаНомер) REFERENCES Заявка(ЗаявкаНомер)
		ON DELETE CASCADE
		ON UPDATE CASCADE,
 FOREIGN KEY (ОтметкаНомер) REFERENCES Отметка(ОтметкаНомер)
		ON DELETE CASCADE
		ON UPDATE CASCADE,
 FOREIGN KEY (УслугаНомер) REFERENCES Услуга(УслугаНомер)
		ON DELETE CASCADE
		ON UPDATE CASCADE
)
go





SET IDENTITY_INSERT [dbo].[Материал] ON 

GO
INSERT [dbo].[Материал] ([МатериалНомер], [Материал], [Цена]) VALUES (1, N'Жгут PHIHLIPS 211', 400)
GO
INSERT [dbo].[Материал] ([МатериалНомер], [Материал], [Цена]) VALUES (2, N'Светодиод 221', 600)
GO
INSERT [dbo].[Материал] ([МатериалНомер], [Материал], [Цена]) VALUES (3, N'Экран HW1122', 1600)
GO
INSERT [dbo].[Материал] ([МатериалНомер], [Материал], [Цена]) VALUES (4, N'Экран HW122', 1500)
GO
SET IDENTITY_INSERT [dbo].[Материал] OFF
GO
SET IDENTITY_INSERT [dbo].[Состояние] ON 

GO
INSERT [dbo].[Состояние] ([СостояниеНомер], [Состояние]) VALUES (1, N'Состояние')
GO
INSERT [dbo].[Состояние] ([СостояниеНомер], [Состояние]) VALUES (2, N'В обработке')
GO
INSERT [dbo].[Состояние] ([СостояниеНомер], [Состояние]) VALUES (3, N'На выполнении')
GO
INSERT [dbo].[Состояние] ([СостояниеНомер], [Состояние]) VALUES (4, N'Завершен')
GO
INSERT [dbo].[Состояние] ([СостояниеНомер], [Состояние]) VALUES (5, N'Отменен')
GO
SET IDENTITY_INSERT [dbo].[Состояние] OFF
GO
SET IDENTITY_INSERT [dbo].[Сотрудник] ON 

GO
INSERT [dbo].[Сотрудник] ([СотрудникНомер], [ФИО], [Телефон], [ПраваДоступа], [Логин], [Пароль]) VALUES (1, N'Матвеев ИА', N'895345', N'Администратор', N'admin', N'master')
GO
INSERT [dbo].[Сотрудник] ([СотрудникНомер], [ФИО], [Телефон], [ПраваДоступа], [Логин], [Пароль]) VALUES (2, N'Макаров ИВ', N'344223', N'Менеджер', N'qwe', N'rty')
GO
INSERT [dbo].[Сотрудник] ([СотрудникНомер], [ФИО], [Телефон], [ПраваДоступа], [Логин], [Пароль]) VALUES (3, N'Селезнев АА', N'523342', N'Менеджер', N'asd', N'zxc')
GO
INSERT [dbo].[Сотрудник] ([СотрудникНомер], [ФИО], [Телефон], [ПраваДоступа], [Логин], [Пароль]) VALUES (4, N'Маркин АА', N'553322', N'Исполнитель', N'dfg', N'cvb')
GO
INSERT [dbo].[Сотрудник] ([СотрудникНомер], [ФИО], [Телефон], [ПраваДоступа], [Логин], [Пароль]) VALUES (5, N'Сорокин АА', N'432112', N'Исполнитель', N'cvb', N'dfg')
GO
SET IDENTITY_INSERT [dbo].[Сотрудник] OFF
GO
SET IDENTITY_INSERT [dbo].[Клиент] ON 

GO
INSERT [dbo].[Клиент] ([ФИО], [Телефон], [Адрес], [КлиентНомер], [Реквизиты]) VALUES (N'Малахов АВ', N'344211', N'ул. Правды 33', 1, N'2344 42344 3222')
GO
INSERT [dbo].[Клиент] ([ФИО], [Телефон], [Адрес], [КлиентНомер], [Реквизиты]) VALUES (N'Старков АВ', N'643321', N'ул. Колокольная 34', 2, N'5344 67456 1234')
GO
INSERT [dbo].[Клиент] ([ФИО], [Телефон], [Адрес], [КлиентНомер], [Реквизиты]) VALUES (N'Семенов ПА', N'653345', N'ул. Московская 45', 3, N'3456 36234 3734')
GO
SET IDENTITY_INSERT [dbo].[Клиент] OFF
GO
SET IDENTITY_INSERT [dbo].[Оборудование] ON 

GO
INSERT [dbo].[Оборудование] ([ОборудованиеНомер], [Модель], [Описание]) VALUES (1, N'SAMSUNG s10', N'Мобильный телефон')
GO
INSERT [dbo].[Оборудование] ([ОборудованиеНомер], [Модель], [Описание]) VALUES (2, N'SAMSUNG s12', N'Мобильный телефон')
GO
INSERT [dbo].[Оборудование] ([ОборудованиеНомер], [Модель], [Описание]) VALUES (3, N'SAMSUNG j5', N'Мобильный телефон')
GO
INSERT [dbo].[Оборудование] ([ОборудованиеНомер], [Модель], [Описание]) VALUES (4, N'ASUS X32SD', N'Планшет')
GO
INSERT [dbo].[Оборудование] ([ОборудованиеНомер], [Модель], [Описание]) VALUES (5, N'ASUS X311SD', N'Планшет')
GO
SET IDENTITY_INSERT [dbo].[Оборудование] OFF
GO
SET IDENTITY_INSERT [dbo].[Заявка] ON 

GO
INSERT [dbo].[Заявка] ([ЗаявкаНомер], [ДатаЗаявки], [Примечание], [СостояниеНомер], [ДатаГотовности], [СотрудникНомер], [КлиентНомер], [ОборудованиеНомер]) VALUES (1, CAST(N'2025-05-12' AS Date), N'', 3, CAST(N'2025-05-17' AS Date), 4, 1, 1)
GO
INSERT [dbo].[Заявка] ([ЗаявкаНомер], [ДатаЗаявки], [Примечание], [СостояниеНомер], [ДатаГотовности], [СотрудникНомер], [КлиентНомер], [ОборудованиеНомер]) VALUES (2, CAST(N'2025-05-12' AS Date), N'', 3, CAST(N'2025-05-17' AS Date), 5, 2, 2)
GO
INSERT [dbo].[Заявка] ([ЗаявкаНомер], [ДатаЗаявки], [Примечание], [СостояниеНомер], [ДатаГотовности], [СотрудникНомер], [КлиентНомер], [ОборудованиеНомер]) VALUES (3, CAST(N'2025-05-13' AS Date), N'', 3, CAST(N'2025-05-18' AS Date), 5, 2, 1)
GO
SET IDENTITY_INSERT [dbo].[Заявка] OFF
GO
SET IDENTITY_INSERT [dbo].[МатериалыЗаявки] ON 

GO
INSERT [dbo].[МатериалыЗаявки] ([МатериалыНомер], [МатериалНомер], [ЗаявкаНомер], [Количество]) VALUES (1, 2, 1, 2)
GO
INSERT [dbo].[МатериалыЗаявки] ([МатериалыНомер], [МатериалНомер], [ЗаявкаНомер], [Количество]) VALUES (2, 3, 2, 1)
GO
SET IDENTITY_INSERT [dbo].[МатериалыЗаявки] OFF
GO
SET IDENTITY_INSERT [dbo].[Отметка] ON 

GO
INSERT [dbo].[Отметка] ([ОтметкаНомер], [Отметка]) VALUES (1, N'Открыто')
GO
INSERT [dbo].[Отметка] ([ОтметкаНомер], [Отметка]) VALUES (2, N'В работе')
GO
INSERT [dbo].[Отметка] ([ОтметкаНомер], [Отметка]) VALUES (3, N'Завершено')
GO
SET IDENTITY_INSERT [dbo].[Отметка] OFF
GO
SET IDENTITY_INSERT [dbo].[Услуга] ON 

GO
INSERT [dbo].[Услуга] ([Наименование], [УслугаНомер], [Стоимость]) VALUES (N'Замена экрана', 1, 1000)
GO
INSERT [dbo].[Услуга] ([Наименование], [УслугаНомер], [Стоимость]) VALUES (N'Замена шлейфа', 2, 1000)
GO
INSERT [dbo].[Услуга] ([Наименование], [УслугаНомер], [Стоимость]) VALUES (N'Диагностика', 3, 1500)
GO
INSERT [dbo].[Услуга] ([Наименование], [УслугаНомер], [Стоимость]) VALUES (N'Замена аккумулятора', 4, 500)
GO
SET IDENTITY_INSERT [dbo].[Услуга] OFF
GO
SET IDENTITY_INSERT [dbo].[Облуживание] ON 

GO
INSERT [dbo].[Облуживание] ([ЗаявкаНомер], [ОтметкаНомер], [УслугаНомер], [ОблуживаниеНомер]) VALUES (1, 1, 3, 1)
GO
INSERT [dbo].[Облуживание] ([ЗаявкаНомер], [ОтметкаНомер], [УслугаНомер], [ОблуживаниеНомер]) VALUES (2, 2, 3, 2)
GO
INSERT [dbo].[Облуживание] ([ЗаявкаНомер], [ОтметкаНомер], [УслугаНомер], [ОблуживаниеНомер]) VALUES (1, 2, 2, 3)
GO
INSERT [dbo].[Облуживание] ([ЗаявкаНомер], [ОтметкаНомер], [УслугаНомер], [ОблуживаниеНомер]) VALUES (2, 2, 1, 4)
GO
SET IDENTITY_INSERT [dbo].[Облуживание] OFF
GO
