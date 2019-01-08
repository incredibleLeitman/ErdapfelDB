use ErdapfelDB
go

-- deprecated (non-generic)
drop proc if exists STOPRO_LIST
drop proc if exists STOPRO_LIST_ANEKDOTEN
drop proc if exists STOPRO_LIST_ERDAEPFELSORTEN
drop proc if exists STOPRO_LIST_GEBIETE
drop proc if exists STOPRO_LIST_GERICHTE
drop proc if exists STOPRO_LIST_GESCHAEFTE
drop proc if exists STOPRO_LIST_GESCHMAECKER
go

-- GENERIC

drop proc if exists ANT_MECH_LIST_TABLE_ENTRIES
go

create proc ANT_MECH_LIST_TABLE_ENTRIES (@TABLENAME as varchar(255))
as
begin
    begin transaction 
    set transaction isolation level read committed /* prevent dirty reads, don't care about non repeatable */
	begin try
	
		declare @ACTUALTABLENAME as varchar(255)
		
		begin try
			select @ACTUALTABLENAME = QUOTENAME(@TABLENAME)
			from INFORMATION_SCHEMA.TABLES
			where TABLE_NAME = @TABLENAME
		end try
		begin catch
			raiserror('ERROR: Selecting a table name from the inforamtion schema failed. [strange times are nigh t''has been foretold]', 11, 1)
		end catch
	
		declare @cols as varchar(max)
		if @ACTUALTABLENAME = '[TAB_ANEKDOTEN]'
			set @cols = 'ID, TITEL'
		else if @ACTUALTABLENAME = '[TAB_ERDAEPFELSORTEN]'
			set @cols = 'ID, NAME'
		else if @ACTUALTABLENAME = '[TAB_GEBIETE]'
			set @cols = 'ID, REGION'
		else if @ACTUALTABLENAME = '[TAB_GERICHTE]'
			set @cols = 'ID, NAME'
		else if @ACTUALTABLENAME = '[TAB_GESCHAEFTE]'
			set @cols = 'ID, NAME'
		else if @ACTUALTABLENAME = '[TAB_GESCHMAECKER]'
			set @cols = 'ID, BEZEICHNUNG'
		else 
			raiserror('ERROR: Invalid Tablename: %s. [must seek it now, that earthen fold]', 12, 1, @TABLENAME)

		declare @sql as varchar(max)
		select @sql = 'select ' + @cols + ' from ' + @ACTUALTABLENAME

		exec (@sql)

		if @@ROWCOUNT < 1
		begin 
			raiserror('WARNING: Table %s empty (it is severely lacking in rows). [grave warnings told in ancient songs]', 5, 1, @ACTUALTABLENAME)
		end

		commit transaction 
	end try
	begin catch
		--SELECT ERROR_MESSAGE() AS ErrorMessage;
		if @@TRANCOUNT > 0	
		begin
			--print('rollback')
			rollback transaction
		end
		;throw
	end catch
end
go

exec ANT_MECH_LIST_TABLE_ENTRIES @TABLENAME = 'TAB_ANEKDOTEN'
go

exec ANT_MECH_LIST_TABLE_ENTRIES @TABLENAME = 'TAB_ERDAEPFELSORTEN'
go

exec ANT_MECH_LIST_TABLE_ENTRIES @TABLENAME = 'TAB_GEBIETE'
go

exec ANT_MECH_LIST_TABLE_ENTRIES @TABLENAME = 'TAB_GERICHTE'
go

exec ANT_MECH_LIST_TABLE_ENTRIES @TABLENAME = 'TAB_GESCHAEFTE'
go

exec ANT_MECH_LIST_TABLE_ENTRIES @TABLENAME = 'TAB_GESCHMAECKER'
go