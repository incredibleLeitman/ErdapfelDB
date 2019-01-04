use ErdapfelDB

--deallocate CURSE_CHECK_GERICHTE
--deallocate CURSE_CHECK_SCHWIERIGKEIT
--deallocate CURSE_CHECK_ERTRAEGLICHKEIT

drop trigger if exists MICRO_AGGRESSION_CHECK_VALUES
drop trigger if exists MICRO_AGGRESSION_CHECK_SCHWIERIGKEIT
go

create trigger MICRO_AGGRESSION_CHECK_SCHWIERIGKEIT
	on dbo.GERICHTE 
	after insert, update
	as
	begin
		--print('in trigger')
		declare CURSE_CHECK_SCHWIERIGKEIT cursor
			forward_only read_only 
		for
			select ID, SCHWIERIGKEIT
			from GERICHTE
		declare @ID int
		declare @SCHWIERIGKEIT int
		open CURSE_CHECK_SCHWIERIGKEIT
		fetch next from CURSE_CHECK_SCHWIERIGKEIT
		into @ID, @SCHWIERIGKEIT

		while @@fetch_status = 0
		begin
			if @SCHWIERIGKEIT not between 1 and 9
				begin
				declare @msg varchar(255) = 'Wrong value (' + cast(@SCHWIERIGKEIT as varchar(10)) + ') for id = ' + cast(@ID as varchar(10)) + 
					'. Level of difficulty must be between 1 and 9.';
				throw 51000, @msg, 1;
				end
			fetch next from CURSE_CHECK_SCHWIERIGKEIT
			into @ID, @SCHWIERIGKEIT
		end
		--print('closing cursor')
		close CURSE_CHECK_SCHWIERIGKEIT
		deallocate CURSE_CHECK_SCHWIERIGKEIT
	end
go

drop trigger if exists MICRO_AGGRESSION_CHECK_ERTRAEGLICHKEIT
go

create trigger MICRO_AGGRESSION_CHECK_ERTRAEGLICHKEIT
	on dbo.GESCHAEFTE 
	after insert, update
	as
	begin
		--print('in trigger')
		declare CURSE_CHECK_ERTRAEGLICHKEIT cursor
			forward_only read_only 
		for
			select ID, ERTRAEGLICHKEIT
			from GESCHAEFTE
		declare @ID int
		declare @ERTRAEGLICHKEIT int
		open CURSE_CHECK_ERTRAEGLICHKEIT
		fetch next from CURSE_CHECK_ERTRAEGLICHKEIT
		into @ID, @ERTRAEGLICHKEIT

		while @@fetch_status = 0
		begin
			if @ERTRAEGLICHKEIT not between 1 and 9
				begin
				declare @msg varchar(255) = 'Wrong value (' + cast(@ERTRAEGLICHKEIT as varchar(10)) + ') for id = ' + cast(@ID as varchar(10)) + 
					'. Level of difficulty must be between 1 and 9.';
				throw 51000, @msg, 1;
				end
			fetch next from CURSE_CHECK_ERTRAEGLICHKEIT
			into @ID, @ERTRAEGLICHKEIT
		end
		--print('closing cursor')
		close CURSE_CHECK_ERTRAEGLICHKEIT
		deallocate CURSE_CHECK_ERTRAEGLICHKEIT
	end
go
