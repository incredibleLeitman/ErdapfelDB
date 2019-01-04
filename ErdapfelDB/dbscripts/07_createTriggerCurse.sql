use ErdapfelDB

--deallocate CURSE_CHECK_GERICHTE

drop trigger if exists MICRO_AGGRESSION_CHECK_VALUES
go

--TODO: MICRO_AGGRESSION_CHECK also for Geschäfte Ertäglichkeit
create trigger MICRO_AGGRESSION_CHECK_VALUES
	on dbo.GERICHTE 
	after insert, update
	as
	begin
		--print('in trigger')
		declare CURSE_CHECK_GERICHTE cursor
			forward_only read_only 
		for
			select ID, SCHWIERIGKEIT
			from GERICHTE
		declare @ID int
		declare @SCHWIERIGKEIT int
		open CURSE_CHECK_GERICHTE
		fetch next from CURSE_CHECK_GERICHTE
		into @ID, @SCHWIERIGKEIT

		while @@fetch_status = 0
		begin
			if @SCHWIERIGKEIT not between 1 and 9
				begin
				declare @msg varchar(255) = 'Wrong value (' + cast(@SCHWIERIGKEIT as varchar(10)) + ') for id = ' + cast(@ID as varchar(10)) + 
					'. Level of difficulty must be between 1 and 9.';
				throw 51000, @msg, 1;
				end
			fetch next from CURSE_CHECK_GERICHTE
			into @ID, @SCHWIERIGKEIT
		end
		--print('closing cursor')
		close CURSE_CHECK_GERICHTE
		deallocate CURSE_CHECK_GERICHTE
	end
go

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

