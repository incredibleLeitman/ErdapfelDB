use ErdapfelDB
go

-- GENERIC
drop proc if exists ANT_MECH_LIST_TABLE_ENTRIES
go

create proc ANT_MECH_LIST_TABLE_ENTRIES (@TABLENAME as varchar(255))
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
    else if @ACTUALTABLENAME = '[ERDAEPFELSORTEN]'
		set @cols = 'ID, NAME'
    else if @ACTUALTABLENAME = '[GEBIETE]'
		set @cols = 'ID, REGION'
    else if @ACTUALTABLENAME = '[GERICHTE]'
		set @cols = 'ID, NAME'
    else if @ACTUALTABLENAME = '[GESCHAEFTE]'
		set @cols = 'ID, NAME'
    else if @ACTUALTABLENAME = '[GESCHMAECKER]'
		set @cols = 'ID, BEZEICHNUNG'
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

exec STOPRO_LIST @TABLENAME = 'ERDAEPFELSORTEN'
go

exec STOPRO_LIST @TABLENAME = 'GEBIETE'
go

exec STOPRO_LIST @TABLENAME = 'GERICHTE'
go

exec STOPRO_LIST @TABLENAME = 'GESCHAEFTE'
go

exec STOPRO_LIST @TABLENAME = 'GESCHMAECKER'
go