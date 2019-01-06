use Master
go

if exists(select * from sysdatabases where name = 'ErdapfelDB')
  drop DATABASE ErdapfelDB
go

create DATABASE ErdapfelDB

on primary (
  Name = 'Erdapfel_DATA',
  Filename='C:\Program Files\Microsoft SQL Server\MSSQL14.SQLEXPRESS\MSSQL\DATA\Erdapfel_DATA.mdf',
  Size = 10MB,
  Filegrowth = 10%
)
log on (
  Name = 'Erdapfel_Log',
  Filename='C:\Program Files\Microsoft SQL Server\MSSQL14.SQLEXPRESS\MSSQL\DATA\Erdapfel_LOG.ldf',
  Size = 10MB,
  Filegrowth = 10%
)
