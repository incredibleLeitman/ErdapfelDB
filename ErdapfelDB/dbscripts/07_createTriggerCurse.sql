use ErdapfelDB
go

-- deprecated
drop trigger if exists MICRO_AGGRESSION_CHECK_VALUES
drop trigger if exists MICRO_AGGRESSION_CHECK_SCHWIERIGKEIT 
drop trigger if exists MICRO_AGGRESSION_CHECK_ERTRAEGLICHKEIT
go

--deallocate CURSE_CHECK_GERICHTE
--deallocate CURSE_CHECK_SCHWIERIGKEIT
--deallocate CURSE_CHECK_ERTRAEGLICHKEIT

drop trigger if exists MIRAGE_CHECK_SCHWIERIGKEIT
go

create trigger MIRAGE_CHECK_SCHWIERIGKEIT
	on dbo.TAB_GERICHTE 
	after insert, update
	as
	begin
		begin try
			--print('in trigger')

			if (select count(ID) from TAB_GERICHTE) = 0
			begin
				raiserror('ERROR: TAB_GERICHTE apears to be empty - MIRAGE_CHECK_SCHWIERIGKEIT not executed. [doomed are those that dare behold]', 16, 1)
			end

			declare CURSE_OF_CHECK_SCHWIERIGKEIT cursor
				forward_only read_only 
			for
				select ID, SCHWIERIGKEIT
				from TAB_GERICHTE
			declare @ID int
			declare @SCHWIERIGKEIT int
			open CURSE_OF_CHECK_SCHWIERIGKEIT
			fetch next from CURSE_OF_CHECK_SCHWIERIGKEIT
			into @ID, @SCHWIERIGKEIT

			while @@fetch_status = 0
			begin
				if @SCHWIERIGKEIT not between 1 and 9
					begin
						declare @errm varchar(255) = 'ERROR: Wrong value (' + cast(@SCHWIERIGKEIT as varchar(10)) + ') for SCHWIERIGKEIT on id = ' + cast(@ID as varchar(10)) + 
							'. Level of difficulty must be between 1 and 9. [our roots we give, elude undoing]';
						raiserror('%s', 17, 1, @errm)
					end
				fetch next from CURSE_OF_CHECK_SCHWIERIGKEIT
				into @ID, @SCHWIERIGKEIT
			end
			--print('closing cursor')
			close CURSE_OF_CHECK_SCHWIERIGKEIT
			deallocate CURSE_OF_CHECK_SCHWIERIGKEIT
		end try
		begin catch
			if cursor_status('global', 'CURSE_OF_CHECK_SCHWIERIGKEIT')>=-1
			begin
				if cursor_status('global', 'CURSE_OF_CHECK_SCHWIERIGKEIT')>-1
				begin
					close CURSE_OF_CHECK_SCHWIERIGKEIT
				end
				deallocate CURSE_OF_CHECK_SCHWIERIGKEIT
			end
			;throw
			rollback
		end catch
	end
go

drop trigger if exists MIRAGE_CHECK_ERTRAEGLICHKEIT
go

create trigger MIRAGE_CHECK_ERTRAEGLICHKEIT
	on dbo.TAB_GESCHAEFTE 
	after insert, update
	as
	begin
		begin try
			--print('in trigger')

			if (select count(ID) from TAB_GESCHAEFTE) = 0
			begin
				raiserror('ERROR: TAB_GESCHAEFTE apears to be empty - MIRAGE_CHECK_ERTRAEGLICHKEIT not executed. [doomed are those that dare behold]', 16, 2)
			end

			declare CURSE_OF_CHECK_ERTRAEGLICHKEIT cursor
				forward_only read_only 
			for
				select ID, ERTRAEGLICHKEIT
				from TAB_GESCHAEFTE
			declare @ID int
			declare @ERTRAEGLICHKEIT int
			open CURSE_OF_CHECK_ERTRAEGLICHKEIT
			fetch next from CURSE_OF_CHECK_ERTRAEGLICHKEIT
			into @ID, @ERTRAEGLICHKEIT

			while @@fetch_status = 0
			begin
				if @ERTRAEGLICHKEIT not between 1 and 9
					begin
						declare @errm varchar(255) = 'ERROR: Wrong value (' + cast(@ERTRAEGLICHKEIT as varchar(10)) + ') for ERTRAEGLICHKEIT on id = ' + cast(@ID as varchar(10)) + 
							'. Level of difficulty must be between 1 and 9. [our roots we give, elude undoing]';
						raiserror('%s', 17, 2, @errm)
					end
				fetch next from CURSE_OF_CHECK_ERTRAEGLICHKEIT
				into @ID, @ERTRAEGLICHKEIT
			end
			--print('closing cursor')
			close CURSE_OF_CHECK_ERTRAEGLICHKEIT
			deallocate CURSE_OF_CHECK_ERTRAEGLICHKEIT
		end try
		begin catch
			if cursor_status('global', 'CURSE_OF_CHECK_ERTRAEGLICHKEIT')>=-1
			begin
				if cursor_status('global', 'CURSE_OF_CHECK_ERTRAEGLICHKEIT')>-1
				begin
					close CURSE_OF_CHECK_ERTRAEGLICHKEIT
				end
				deallocate CURSE_OF_CHECK_ERTRAEGLICHKEIT
			end
			;throw
			rollback
		end catch
	end
go

-- Safety trigger for production database
-- Comment this in for releases!
drop trigger if exists MIRAGE_DROP_SAFETY
go

/*create trigger MIRAGE_DROP_SAFETY
	on database
	for drop_table
	as 
	begin
		raiserror('ERROR: Trigger MIRAGE_DROP_SAFETY must be disabled to drop table! [something toothsome stirs below]', 15, 1)
		rollback
	end
go*/