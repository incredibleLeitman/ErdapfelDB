USE Master

IF EXISTS(SELECT * FROM sysdatabases WHERE name = 'ErdapfelDB')
  DROP DATABASE ErdapfelDB
GO

CREATE DATABASE ErdapfelDB

ON PRIMARY (
  Name = 'Erdapfel_DATA',
  Filename='C:\Program Files\Microsoft SQL Server\MSSQL14.SQLEXPRESS\MSSQL\DATA\Erdapfel_DATA.mdf',
  Size = 10MB,
  Filegrowth = 10%
)
LOG ON (
  Name = 'Erdapfel_Log',
  Filename='C:\Program Files\Microsoft SQL Server\MSSQL14.SQLEXPRESS\MSSQL\DATA\Erdapfel_LOG.ldf',
  Size = 10MB,
  Filegrowth = 10%
)
