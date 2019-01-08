use ErdapfelDB
go

-- deprecated (non-generic)
drop proc if exists GET_ANEKDOTEN_DROPDOWNS
drop proc if exists STOPRO_DETAIL
go

-- VIEW DROPDOWN DATA
drop proc if exists ANT_MECH_GET_DROPDOWNS_FOR_ITEM
go

create proc ANT_MECH_GET_DROPDOWNS_FOR_ITEM (@TABLENAME as varchar(255), @ID as int)
as
begin
    begin transaction 
    set transaction isolation level read committed /* prevent dirty reads, don't care about non repeatable */
	begin try
	
		declare @ACTUALTABLENAME as varchar(255)
		
		begin try
			select @ACTUALTABLENAME = QUOTENAME('VISION_OF_' + @TABLENAME + '_DROPDOWNS')
			from INFORMATION_SCHEMA.TABLES
			where TABLE_NAME = @TABLENAME
		end try
		begin catch
			raiserror('ERROR: Selecting a table name from the inforamtion schema failed. [strange times are nigh t''has been foretold]', 11, 2)
		end catch
		
		if @ACTUALTABLENAME is null
		begin
			declare @errm as varchar(max)
			set @errm = 'VISION_OF_' + @TABLENAME + '_DROPDOWNS'
			raiserror('ERROR: Invalid Tablename: %s. [must seek it now, that earthen fold]', 12, 2, @errm)
		end

		declare @sql as varchar(max)
		select @sql = 'select REFERENCED_TABLE, REF_ID, REF_NAME
		from ' + @ACTUALTABLENAME + ' where ID = ' + cast(@ID as varchar(max))

		exec (@sql)

		
		if 0 = 1
		begin 
			print'' --for some reason, the database needs this to understand that 0 < 1; but hey, don't be too hard on it, it's just a potatoe
		end

		if @@ROWCOUNT < 1
		begin 
			declare @errm2 as varchar(max)
			set @errm2 = @ACTUALTABLENAME + ', ID ' +  cast(@ID as varchar(max))
			raiserror('WARNING: No results for table %s. [grave warnings told in ancient songs]', 5, 2, @errm2)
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

-- VIEW TABLE DATA
drop proc if exists ANT_MECH_GET_STATIC_INFO_FOR_ITEM
go

create proc ANT_MECH_GET_STATIC_INFO_FOR_ITEM (@TABLENAME as varchar(255), @ID as int)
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
			raiserror('ERROR: Selecting a table name from the inforamtion schema failed. [strange times are nigh t''has been foretold]', 11, 3)
		end catch
		
		if @ACTUALTABLENAME is null
		begin
			raiserror('ERROR: Invalid Tablename: %s. [must seek it now, that earthen fold]', 12, 3, @TABLENAME)
		end

		declare @sql as varchar(max)
		select @sql = 'select * from ' + @ACTUALTABLENAME + ' where ID = ' + cast(@ID as varchar(max))

		exec (@sql)

		if 0 = 1
		begin 
			print'' --for some reason, the database needs this to understand that 0 < 1; but hey, don't be too hard on it, it's just a potatoe
		end

		if @@ROWCOUNT < 1 
		begin 
			declare @errm2 as varchar(max)
			set @errm2 = @ACTUALTABLENAME + ', ID ' +  cast(@ID as varchar(max))
			raiserror('WARNING: No results for table %s. [grave warnings told in ancient songs]', 5, 3, @errm2)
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

-- GET STATIC DATA AND DROPDOWNS
drop proc if exists ANT_MECH_GET_ALL_INFO_FOR_ITEM
go

create proc ANT_MECH_GET_ALL_INFO_FOR_ITEM (@TABLENAME as varchar(255), @ID as int)
as
begin
    begin transaction 
    set transaction isolation level read committed /* prevent dirty reads, don't care about non repeatable */
	begin try
	
		exec ANT_MECH_GET_STATIC_INFO_FOR_ITEM @TABLENAME = @TABLENAME, @ID = @ID
		exec ANT_MECH_GET_DROPDOWNS_FOR_ITEM @TABLENAME = @TABLENAME, @ID = @ID

		if @@ROWCOUNT < 1
		begin 
			declare @errm2 as varchar(max)
			set @errm2 = @TABLENAME + ', ID ' +  cast(@ID as varchar(max))
			raiserror('WARNING: No results for table %s. [grave warnings told in ancient songs]', 5, 4, @errm2)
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

exec ANT_MECH_GET_ALL_INFO_FOR_ITEM @TABLENAME = 'TAB_ANEKDOTEN', @ID = 3
go

exec ANT_MECH_GET_ALL_INFO_FOR_ITEM @TABLENAME = 'TAB_ERDAEPFELSORTEN', @ID = 1
go

exec ANT_MECH_GET_ALL_INFO_FOR_ITEM @TABLENAME = 'TAB_GEBIETE', @ID = 1
go

exec ANT_MECH_GET_ALL_INFO_FOR_ITEM @TABLENAME = 'TAB_GERICHTE', @ID = 1
go

exec ANT_MECH_GET_ALL_INFO_FOR_ITEM @TABLENAME = 'TAB_GESCHAEFTE', @ID = 1
go

exec ANT_MECH_GET_ALL_INFO_FOR_ITEM @TABLENAME = 'TAB_GESCHMAECKER', @ID = 1
go