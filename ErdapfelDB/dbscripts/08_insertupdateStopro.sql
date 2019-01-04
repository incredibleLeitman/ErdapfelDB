use ErdapfelDB

drop proc if exists ANT_MECH_INSERT_GERICHTE
go

create proc ANT_MECH_INSERT_GERICHTE (@NAME varchar(50), @DAUER int, @SCHWIERIGKEIT int, @ANLEITUNG text)
as
begin
    begin transaction 
	set transaction isolation level read committed /* prevent dirty reads, don't care about non repeatable */
	begin try
		insert into GERICHTE (NAME, DAUER, SCHWIERIGKEIT, ANLEITUNG) values (@NAME, @DAUER, @SCHWIERIGKEIT, @ANLEITUNG)
		commit transaction
	end try
	begin catch
		--throw
		SELECT ERROR_MESSAGE() AS ErrorMessage;
		if @@TRANCOUNT > 0	
		begin
			--print('rollback')
			rollback transaction
		end
	end catch
end
go

drop proc if exists ANT_MECH_UPDATE_GERICHTE
go

create proc ANT_MECH_UPDATE_GERICHTE (@ID int, @NAME varchar(50), @DAUER int, @SCHWIERIGKEIT int, @ANLEITUNG text)
as
begin
    begin transaction 
	set transaction isolation level read committed /* prevent dirty reads, don't care about non repeatable */
	begin try
		if (select count(ID) from GERICHTE where ID = @ID) = 0
		begin
			declare @msg varchar(255) = 'Given ID (' + cast(@ID as varchar(10)) + ') does not exist, try again.';
			throw 51000, @msg, 1
		end
		else
		begin
			--print('update')
			update GERICHTE
			set NAME = @NAME, DAUER = @DAUER, SCHWIERIGKEIT = @SCHWIERIGKEIT, ANLEITUNG = @ANLEITUNG
			where ID = @ID
			--print('commit trans')
			commit transaction
		end
	end try
	begin catch
		--throw
		SELECT ERROR_MESSAGE() AS ErrorMessage;
		if @@TRANCOUNT > 0	
		begin
			--print('rollback')
			rollback transaction
		end
	end catch
end
go

exec ANT_MECH_UPDATE_GERICHTE 60, 'erdnew', 1, 15, 'textnew'
exec ANT_MECH_INSERT_GERICHTE 'erd', 10, 50, 'text'

drop proc if exists ANT_MECH_INSERT_GESCHAEFTE
go

create proc ANT_MECH_INSERT_GESCHAEFTE (@NAME varchar(50), @ERTRAEGLICHKEIT int)
as
begin
    begin transaction 
	set transaction isolation level read committed /* prevent dirty reads, don't care about non repeatable */
	begin try
		insert into GESCHAEFTE (NAME, ERTRAEGLICHKEIT) values (@NAME, @ERTRAEGLICHKEIT)
		commit transaction
	end try
	begin catch
		--throw
		SELECT ERROR_MESSAGE() AS ErrorMessage;
		if @@TRANCOUNT > 0	
		begin
			--print('rollback')
			rollback transaction
		end
	end catch
end
go

drop proc if exists ANT_MECH_UPDATE_GESCHAEFTE
go

create proc ANT_MECH_UPDATE_GESCHAEFTE (@ID int, @NAME varchar(50), @ERTRAEGLICHKEIT int)
as
begin
    begin transaction 
	set transaction isolation level read committed /* prevent dirty reads, don't care about non repeatable */
	begin try
		if (select count(ID) from GESCHAEFTE where ID = @ID) = 0
		begin
			declare @msg varchar(255) = 'Given ID (' + cast(@ID as varchar(10)) + ') does not exist, try again.';
			throw 51000, @msg, 1
		end
		else
		begin
			--print('update')
			update GESCHAEFTE
			set NAME = @NAME, ERTRAEGLICHKEIT = @ERTRAEGLICHKEIT
			where ID = @ID
			--print('commit trans')
			commit transaction
		end
	end try
	begin catch
		--throw
		SELECT ERROR_MESSAGE() AS ErrorMessage;
		if @@TRANCOUNT > 0	
		begin
			--print('rollback')
			rollback transaction
		end
	end catch
end
go

exec ANT_MECH_UPDATE_GESCHAEFTE 10, 'ew', 100
exec ANT_MECH_INSERT_GESCHAEFTE 'ew', 50