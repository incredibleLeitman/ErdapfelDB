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

		select @ACTUALTABLENAME = QUOTENAME('VISION_OF_' + @TABLENAME + '_DROPDOWNS')
		from INFORMATION_SCHEMA.TABLES
		where TABLE_NAME = @TABLENAME

		declare @sql as varchar(max)
		select @sql = 'select REFERENCED_TABLE, REF_ID, REF_NAME
		from ' + @ACTUALTABLENAME + ' where ID = ' + cast(@ID as varchar(max))

		exec (@sql)

		if @@ROWCOUNT < 1
		begin 
        print 'WARNING: Table empty'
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

		select @ACTUALTABLENAME = QUOTENAME(@TABLENAME)
		from INFORMATION_SCHEMA.TABLES
		where TABLE_NAME = @TABLENAME

		declare @sql as varchar(max)
		select @sql = 'select * from ' + @ACTUALTABLENAME + ' where ID = ' + cast(@ID as varchar(max))

		exec (@sql)

		if @@ROWCOUNT < 1
		begin 
			print 'WARNING: Table empty'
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
			print 'WARNING: Table empty'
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