use ErdapfelDB

--deallocate CURSE_CHECK_GERICHTE

drop trigger if exists MICRO_AGGRESSION_CHECK_VALUES
go

create trigger MICRO_AGGRESSION_CHECK_VALUES
	on dbo.GERICHTE --check also Geschäfte Ertäglichkeit
	after insert, update
	as
		begin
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
				--print(@SCHWIERIGKEIT)
				--rollback? or add trigger to remove the value?
				if @SCHWIERIGKEIT not between 1 and 9
					raiserror('Level of difficulty must be between 1 and 9. Please update the value %d, id=%d.', 16, 1, @SCHWIERIGKEIT, @ID) 
				fetch next from CURSE_CHECK_GERICHTE
				into @ID, @SCHWIERIGKEIT
			end

			close CURSE_CHECK_GERICHTE
			deallocate CURSE_CHECK_GERICHTE
		end
go

--  tesing, change insert/update to stopro
insert into GERICHTE (NAME, DAUER, SCHWIERIGKEIT, ANLEITUNG)
values
    (
        'Bratkartoffeln',
        45,
        5,
        'Kartoffeln kochen, dann schälen. In der Pfanne goldgelb braten. Dabei je nach Vorliebe würzen mit Muskat, Rosmarin und/oder Majoran.'
    ),
	(
        'Bratkartoffeln',
        45,
        0,
        'Kartoffeln kochen, dann schälen. In der Pfanne goldgelb braten. Dabei je nach Vorliebe würzen mit Muskat, Rosmarin und/oder Majoran.'
    )