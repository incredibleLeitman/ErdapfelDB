use ErdapfelDB
go

-- ANEKDOTEN
drop proc if exists STOPRO_LIST_ANEKDOTEN
go

create proc STOPRO_LIST_ANEKDOTEN
as
begin
    begin transaction 
    set transaction isolation level read committed /* prevent dirty reads, don't care about non repeatable */

    select ID, TITEL
    from ANEKDOTEN

    if @@ROWCOUNT < 1
    begin 
        print 'WARNING: Table empty'
    end

    commit transaction 
end
go

exec STOPRO_LIST_ANEKDOTEN
go

-- ERDAEPFELSORTEN
drop proc if exists STOPRO_LIST_ERDAEPFELSORTEN
go

create proc STOPRO_LIST_ERDAEPFELSORTEN
as
begin
    begin transaction 
    set transaction isolation level read committed /* prevent dirty reads, don't care about non repeatable */

    select ID, NAME
    from ERDAEPFELSORTEN

    if @@ROWCOUNT < 1
    begin 
        print 'WARNING: Table empty'
    end

    commit transaction 
end
go

exec STOPRO_LIST_ERDAEPFELSORTEN
go

-- GEBIETE
drop proc if exists STOPRO_LIST_GEBIETE
go

create proc STOPRO_LIST_GEBIETE
as
begin
    begin transaction 
    set transaction isolation level read committed /* prevent dirty reads, don't care about non repeatable */

    select ID, REGION
    from GEBIETE

    if @@ROWCOUNT < 1
    begin 
        print 'WARNING: Table empty'
    end

    commit transaction 
end
go

exec STOPRO_LIST_GEBIETE
go

-- GERICHTE
drop proc if exists STOPRO_LIST_GERICHTE
go

create proc STOPRO_LIST_GERICHTE
as
begin
    begin transaction 
    set transaction isolation level read committed /* prevent dirty reads, don't care about non repeatable */

    select ID, NAME
    from GERICHTE

    if @@ROWCOUNT < 1
    begin 
        print 'WARNING: Table empty'
    end

    commit transaction 
end
go

exec STOPRO_LIST_GERICHTE
go

-- GESCHAEFTE
drop proc if exists STOPRO_LIST_GESCHAEFTE
go

create proc STOPRO_LIST_GESCHAEFTE
as
begin
    begin transaction 
    set transaction isolation level read committed /* prevent dirty reads, don't care about non repeatable */

    select ID, NAME
    from GESCHAEFTE

    if @@ROWCOUNT < 1
    begin 
        print 'WARNING: Table empty'
    end

    commit transaction 
end
go

exec STOPRO_LIST_GESCHAEFTE
go

-- GESCHMAECKER
drop proc if exists STOPRO_LIST_GESCHMAECKER
go

create proc STOPRO_LIST_GESCHMAECKER
as
begin
    begin transaction 
    set transaction isolation level read committed /* prevent dirty reads, don't care about non repeatable */

    select ID, BEZEICHNUNG
    from GESCHMAECKER

    if @@ROWCOUNT < 1
    begin 
        print 'WARNING: Table empty'
    end

    commit transaction 
end
go

exec STOPRO_LIST_GESCHMAECKER
go

-- GENERIC
drop proc if exists STOPRO_LIST
go

create proc STOPRO_LIST (@TABLENAME as varchar(255))
as
begin
    begin transaction 
    set transaction isolation level read committed /* prevent dirty reads, don't care about non repeatable */

    declare @ACTUALTABLENAME as varchar(255)

    select @ACTUALTABLENAME = QUOTENAME(@TABLENAME)
    from INFORMATION_SCHEMA.TABLES
    where TABLE_NAME = @TABLENAME
	
	declare @cols as varchar(max)
	if @ACTUALTABLENAME = '[ANEKDOTEN]'
		set @cols = 'ID, TITEL'
	-- TODO: add more tables
	else
		print 'ERROR: Invalid Tablename: ' + @ACTUALTABLENAME

	declare @sql as varchar(max)
    select @sql = 'select ' + @cols + ' from ' + @ACTUALTABLENAME

	exec (@sql)

    if @@ROWCOUNT < 1
    begin 
        print 'WARNING: Table empty'
    end

    commit transaction 
end
go

exec STOPRO_LIST @TABLENAME = 'ANEKDOTEN'
go