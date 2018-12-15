USE Master

IF EXISTS(SELECT * FROM sysdatabases WHERE name = 'ErdapfelDB')
  DROP DATABASE ErdapfelDB
GO

CREATE DATABASE ErdapfelDB

ON PRIMARY (
  Name = 'Erdapfel_DATA',
  Filename='/var/opt/mssql/data/Erdapfel_DATA.mdf',
  Size = 10MB,
  Filegrowth = 10%
)
LOG ON (
  Name = 'Erdapfel_Log',
  Filename='/var/opt/mssql/data/Erdapfel_LOG.ldf',
  Size = 10MB,
  Filegrowth = 10%
)
