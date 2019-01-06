use Master
go

if exists(select * from sysdatabases where name = 'ErdapfelDB')
  drop DATABASE ErdapfelDB
go

create DATABASE ErdapfelDB

on primary (
  Name = 'Erdapfel_DATA',
  Filename='/var/opt/mssql/data/Erdapfel_DATA.mdf',
  Size = 10MB,
  Filegrowth = 10%
)
log on (
  Name = 'Erdapfel_Log',
  Filename='/var/opt/mssql/data/Erdapfel_LOG.ldf',
  Size = 10MB,
  Filegrowth = 10%
)
