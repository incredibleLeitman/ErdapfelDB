use ErdapfelDB

drop table if exists [REZEPTE]
go

create table [REZEPTE]
(
   [ID] int not null identity primary key,
   [NAME] varchar(50) not null
)
go