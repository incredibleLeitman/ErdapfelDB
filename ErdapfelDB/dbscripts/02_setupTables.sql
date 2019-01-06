use ErdapfelDB
go

-- deprecated
drop table if exists 
	REZEPTE,
	ERDAEPFELSORTEN_GERICHTE, 
	ERDAEPFELSORTEN_GESCHMAECKER,
	ERDAEPFELSORTEN_GEBIETE, 
	ERDAEPFELSORTEN_GESCHAEFTE,
	ERDAEPFELSORTEN_ANEKDOTEN, 
	GERICHTE_ANEKDOTEN,	GERICHTE, ERDAEPFELSORTEN,
	GESCHMAECKER, GEBIETE, GESCHAEFTE, ANEKDOTEN
go
	
-- deprecated	
drop trigger if exists MICRO_AGGRESSION_CHECK_VALUES
drop trigger if exists MICRO_AGGRESSION_CHECK_SCHWIERIGKEIT
drop trigger if exists MICRO_AGGRESSION_CHECK_ERTRAEGLICHKEIT
go

-- drop triggers
drop trigger if exists MIRAGE_CHECK_SCHWIERIGKEIT
drop trigger if exists MIRAGE_CHECK_ERTRAEGLICHKEIT
go

drop table if exists TAB_GERICHTE
if object_id(N'dbo.TAB_GERICHTE', N'U') is null
create table TAB_GERICHTE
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

drop table if exists TAB_GEBIETE
if object_id(N'dbo.TAB_GEBIETE', N'U') is null
create table TAB_GEBIETE
(
	ID int identity primary key,
	REGION varchar(50) not null,
	LAND varchar(50) not null,
	ZUGEHOERIGKEIT varchar(50) not null
)
go

drop table if exists TAB_ERDAEPFELSORTEN
if object_id(N'dbo.TAB_ERDAEPFELSORTEN', N'U') is null
create table TAB_ERDAEPFELSORTEN
(
	ID int identity primary key,
	NAME varchar(50) not null,
	KOCHEIGENSCHAFT varchar(50) not null,
	GEWICHT int not null,
	GROESSE int not null,
	FORK_HERKUNFTSORT int not null foreign key references TAB_GEBIETE(ID)
)
go

drop table if exists TAB_GESCHMAECKER
if object_id(N'dbo.TAB_GESCHMAECKER', N'U') is null
create table TAB_GESCHMAECKER
(
   ID int identity primary key,
   BEZEICHNUNG varchar(50) unique not null
)
go

drop table if exists TAB_GESCHAEFTE
if object_id(N'dbo.TAB_GESCHAEFTE', N'U') is null
create table TAB_GESCHAEFTE
(
   ID int identity primary key,
   NAME varchar(50) not null,
   ERTRAEGLICHKEIT int not null
)
go

drop table if exists TAB_ANEKDOTEN
if object_id(N'dbo.TAB_ANEKDOTEN', N'U') is null
create table TAB_ANEKDOTEN
(
   ID int identity primary key,
   TITEL varchar(100) not null,
   LORE text not null,
   --wenn unbekannt könnte man automatisch mit 'unbekannt' ausfüllen
   AUTOR varchar(50) not null,
   HERKUNFT varchar(50) not null
)
go

drop table if exists TAB_ERDAEPFELSORTEN_GERICHTE
if object_id(N'dbo.TAB_ERDAEPFELSORTEN_GERICHTE', N'U') is null
create table TAB_ERDAEPFELSORTEN_GERICHTE
(
	FORK_ERD int not null foreign key references TAB_ERDAEPFELSORTEN(ID),
	FORK_GER int not null foreign key references TAB_GERICHTE(ID)
)
go

drop table if exists TAB_ERDAEPFELSORTEN_GESCHMAECKER
if object_id(N'dbo.TAB_ERDAEPFELSORTEN_GESCHMAECKER', N'U') is null
create table TAB_ERDAEPFELSORTEN_GESCHMAECKER
(
	FORK_ERD int not null foreign key references TAB_ERDAEPFELSORTEN(ID),
	FORK_GESCHM int not null foreign key references TAB_GESCHMAECKER(ID)
)
go

--ANBAUGEBIETE
drop table if exists TAB_ERDAEPFELSORTEN_GEBIETE
if object_id(N'dbo.TAB_ERDAEPFELSORTEN_GEBIETE', N'U') is null
create table TAB_ERDAEPFELSORTEN_GEBIETE
(
	FORK_ERD int not null foreign key references TAB_ERDAEPFELSORTEN(ID),
	FORK_GEB int not null foreign key references TAB_GEBIETE(ID)
)
go

drop table if exists TAB_ERDAEPFELSORTEN_GESCHAEFTE
if object_id(N'dbo.TAB_ERDAEPFELSORTEN_GESCHAEFTE', N'U') is null
create table TAB_ERDAEPFELSORTEN_GESCHAEFTE
(
	FORK_ERD int not null foreign key references TAB_ERDAEPFELSORTEN(ID),
	FORK_GESCH int not null foreign key references TAB_GESCHAEFTE(ID)
)
go

drop table if exists TAB_ERDAEPFELSORTEN_ANEKDOTEN
if object_id(N'dbo.TAB_ERDAEPFELSORTEN_ANEKDOTEN', N'U') is null
create table TAB_ERDAEPFELSORTEN_ANEKDOTEN
(
	FORK_ERD int not null foreign key references TAB_ERDAEPFELSORTEN(ID),
	FORK_ANEK int not null foreign key references TAB_ANEKDOTEN(ID)
)
go

drop table if exists TAB_GERICHTE_ANEKDOTEN
if object_id(N'dbo.TAB_GERICHTE_ANEKDOTEN', N'U') is null
create table TAB_GERICHTE_ANEKDOTEN
(
	FORK_GER int not null foreign key references TAB_GERICHTE(ID),
	FORK_ANEK int not null foreign key references TAB_ANEKDOTEN(ID)
)
go