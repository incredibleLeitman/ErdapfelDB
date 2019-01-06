use ErdapfelDB

drop table if exists REZEPTE

drop table if exists 
	ERDAEPFELSORTEN_GERICHTE, 
	ERDAEPFELSORTEN_GESCHMAECKER,
	ERDAEPFELSORTEN_GEBIETE, 
	ERDAEPFELSORTEN_GESCHAEFTE,
	ERDAEPFELSORTEN_ANEKDOTEN, 
	GERICHTE_ANEKDOTEN,	GERICHTE, ERDAEPFELSORTEN,
	GESCHMAECKER, GEBIETE, GESCHAEFTE, ANEKDOTEN
go

drop trigger if exists MICRO_AGGRESSION_CHECK_VALUES
drop trigger if exists MICRO_AGGRESSION_CHECK_SCHWIERIGKEIT
drop trigger if exists MICRO_AGGRESSION_CHECK_ERTRAEGLICHKEIT
go

if object_id(N'dbo.GERICHTE', N'U') IS NULL
create table GERICHTE
(
   ID int identity primary key,
   NAME varchar(50) not null,
   DAUER int not null,
   --man könnte Schwierigkeit in einer neuen Tabelle (ID, Bezeichnung) speichern, 
   --weil die Beschreibung aussagekräftiger ist aber die Zahlen erlauben eine Sortierung
   SCHWIERIGKEIT int not null,
   ANLEITUNG text not null
)
go	

if object_id(N'dbo.GEBIETE', N'U') IS NULL
create table GEBIETE
(
	ID int identity primary key,
	REGION varchar(50) not null,
	LAND varchar(50) not null,
	ZUGEHOERIGKEIT varchar(50) not null
)
go

if object_id(N'dbo.ERDAEPFELSORTEN', N'U') IS NULL
create table ERDAEPFELSORTEN
(
	ID int identity primary key,
	NAME varchar(50) not null,
	KOCHEIGENSCHAFT varchar(50) not null,
	GEWICHT int not null,
	GROESSE int not null,
	HERKUNFTSORT int not null foreign key references GEBIETE(ID)
)
go

if object_id(N'dbo.GESCHMAECKER', N'U') IS NULL
create table GESCHMAECKER
(
   ID int identity primary key,
   BEZEICHNUNG varchar(50) unique not null
)
go

if object_id(N'dbo.GESCHAEFTE', N'U') IS NULL
create table GESCHAEFTE
(
   ID int identity primary key,
   NAME varchar(50) not null,
   ERTRAEGLICHKEIT int not null
)
go

if object_id(N'dbo.ANEKDOTEN', N'U') IS NULL
create table ANEKDOTEN
(
   ID int identity primary key,
   TITEL varchar(100) not null,
   LORE text not null,
   --wenn unbekannt könnte man automatisch mit 'unbekannt' ausfüllen
   AUTOR varchar(50) not null,
   HERKUNFT varchar(50) not null
)
go

if object_id(N'dbo.ERDAEPFELSORTEN_GERICHTE', N'U') IS NULL
create table ERDAEPFELSORTEN_GERICHTE
(
	ID_ERD int not null foreign key references ERDAEPFELSORTEN(ID),
	ID_GER int not null foreign key references GERICHTE(ID)
)
go

if object_id(N'dbo.ERDAEPFELSORTEN_GESCHMAECKER', N'U') IS NULL
create table ERDAEPFELSORTEN_GESCHMAECKER
(
	ID_ERD int not null foreign key references ERDAEPFELSORTEN(ID),
	ID_GESCHM int not null foreign key references GESCHMAECKER(ID)
)
go

--ANBAUGEBIETE
if object_id(N'dbo.ERDAEPFELSORTEN_GEBIETE', N'U') IS NULL
create table ERDAEPFELSORTEN_GEBIETE
(
	ID_ERD int not null foreign key references ERDAEPFELSORTEN(ID),
	ID_GEB int not null foreign key references GEBIETE(ID)
)
go

if object_id(N'dbo.ERDAEPFELSORTEN_GESCHAEFTE', N'U') IS NULL
create table ERDAEPFELSORTEN_GESCHAEFTE
(
	ID_ERD int not null foreign key references ERDAEPFELSORTEN(ID),
	ID_GESCH int not null foreign key references GESCHAEFTE(ID)
)
go

if object_id(N'dbo.ERDAEPFELSORTEN_ANEKDOTEN', N'U') IS NULL
create table ERDAEPFELSORTEN_ANEKDOTEN
(
	ID_ERD int not null foreign key references ERDAEPFELSORTEN(ID),
	ID_ANEK int not null foreign key references ANEKDOTEN(ID)
)
go

if object_id(N'dbo.GERICHTE_ANEKDOTEN', N'U') IS NULL
create table GERICHTE_ANEKDOTEN
(
	ID_GER int not null foreign key references GERICHTE(ID),
	ID_ANEK int not null foreign key references ANEKDOTEN(ID)
)
go