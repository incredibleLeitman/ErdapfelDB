use ErdapfelDB
go

drop function if exists FUN_SPLITSTRING 
go

--source of the function: https://dba.stackexchange.com/questions/162391/parse-a-string-to-find-data-between-delimiters-multiple-occurrences
create function FUN_SPLITSTRING 
( 
    @STRING nvarchar(MAX), 
    @DELIMITER char(1) 
)
returns @OUTPUT table(SPLITDATA nvarchar(MAX) 
) 
begin 
    declare @START int, @END int 
    select @START = 1, @END = CHARINDEX(@DELIMITER, @STRING) 
    while @START < LEN(@STRING) + 1 begin 
        if @END = 0  
            set @END = LEN(@STRING) + 1

        insert into @OUTPUT (SPLITDATA)  
        values(SUBSTRING(@STRING, @START, @END - @START)) 
        set @START = @END + 1 
        set @END = CHARINDEX(@DELIMITER, @STRING, @START)

    end 
    return 
end
go


drop proc if exists ANT_MECH_INSERT_GERICHTE
go

create proc ANT_MECH_INSERT_GERICHTE (@NAME varchar(50), @DAUER int, @SCHWIERIGKEIT int, @ANLEITUNG text, @STRING_ANEK nvarchar(max), @STRING_ERD nvarchar(max))
as
begin
    begin transaction 
	set transaction isolation level read committed /* prevent dirty reads, don't care about non repeatable */
	begin try
		if (@DAUER < 0)
		begin
			raiserror('WARNING: Potato dishes should not grant the ability to time-travel (DAUER in GERICHTE should not be negative). [few heed them now, they move along]', 6, 1)
		end

		insert into TAB_GERICHTE (NAME, DAUER, SCHWIERIGKEIT, ANLEITUNG) values (@NAME, @DAUER, @SCHWIERIGKEIT, @ANLEITUNG)
		declare @ID int = SCOPE_IDENTITY();
		--print(@ID)

		declare @TABLE_ANEK table (ID int identity , ITEM nvarchar(124))
		insert into @TABLE_ANEK
		select SUBSTRING(SPLITDATA,CHARINDEX(',',SPLITDATA)+1,LEN(SPLITDATA)) from FUN_SPLITSTRING (@STRING_ANEK,',')

		declare @VALUE int
		declare @LOOP int = 1
		while @LOOP <= (select count (*) from STRING_SPLIT(@STRING_ANEK, ',') where RTRIM(value) <> '') 
		begin
			if ((select count (*) from @TABLE_ANEK where ID = @LOOP) = 1)
			begin
				set @VALUE = (select top 1 ITEM from @TABLE_ANEK where ID = @LOOP)
				--print(@VALUE)
				if((select count (*) from TAB_ANEKDOTEN where ID = @VALUE) = 0)
				begin
					declare @errm varchar(255)
					set @errm = 'ERROR: No ID ' + cast(@VALUE as varchar(10)) + ' in TAB_ANEKDOTEN. [our roots we give, elude undoing]'
					raiserror('%s', 17, 3, @errm)
				end
				else
				begin
					insert into TAB_GERICHTE_ANEKDOTEN (FORK_GER, FORK_ANEK) values (@ID, @VALUE) 
				end
				set @LOOP = @LOOP + 1
			end
		end

		declare @TABLE_ERD table (ID int identity , ITEM nvarchar(124))
		insert into @TABLE_ERD
		select SUBSTRING(SPLITDATA,CHARINDEX(',',SPLITDATA)+1,LEN(SPLITDATA)) from FUN_SPLITSTRING (@STRING_ERD,',')

		declare @VALUE_ERD int
		declare @LOOP_ERD int = 1
		while @LOOP_ERD <= (select count (*) from STRING_SPLIT(@STRING_ERD, ',') where RTRIM(value) <> '') 
		begin
			if ((select count (*) from @TABLE_ERD where ID = @LOOP_ERD) = 1)
			begin
				set @VALUE_ERD = (select top 1 ITEM from @TABLE_ERD where ID = @LOOP_ERD)
				--print(@VALUE_ERD)
				print('test1')
				if((select count (*) from TAB_ERDAEPFELSORTEN where ID = @VALUE_ERD) = 0)
				begin
					print('test2')
					declare @errm2 varchar(255)
					set @errm2 = 'ERROR: No ID ' + cast(@VALUE_ERD as varchar(10)) + ' in TAB_ERDAEPFELSORTEN. [our roots we give, elude undoing]'
					raiserror('%s', 17, 4, @errm2)
				end
				else
				begin
					print('test3')
					insert into TAB_ERDAEPFELSORTEN_GERICHTE (FORK_ERD, FORK_GER) values (@VALUE_ERD, @ID)
				end
				set @LOOP_ERD = @LOOP_ERD + 1
			end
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

drop proc if exists ANT_MECH_UPDATE_GERICHTE
go

create proc ANT_MECH_UPDATE_GERICHTE (@ID int, @NAME varchar(50), @DAUER int, @SCHWIERIGKEIT int, @ANLEITUNG text)
as
begin
    begin transaction 
	set transaction isolation level read committed /* prevent dirty reads, don't care about non repeatable */
	begin try
		if (@DAUER < 0)
		begin
			raiserror('WARNING: Potatoe dishes should not grant the ability to time-travel (DAUER in GERICHTE should not be negative). [few heed them now, they move along]', 6, 2)
		end

		if (select count(ID) from TAB_GERICHTE where ID = @ID) = 0
		begin
			declare @errm varchar(255) = 'ERROR: Given ID (' + cast(@ID as varchar(10)) + ') does not exist, try again. [potatoes save us from it''s ruin]';
			raiserror('%s', 18, 1, @errm)
		end
		else
		begin
			--print('update')
			update TAB_GERICHTE
			set NAME = @NAME, DAUER = @DAUER, SCHWIERIGKEIT = @SCHWIERIGKEIT, ANLEITUNG = @ANLEITUNG
			where ID = @ID
			--print('commit trans')
			commit transaction
		end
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

--test data, it will be in gui checked if ids are correct (in real project error handling needed)
--declare @STRING_ANEK nvarchar(max)='1,2,3'
--declare @STRING_ERD nvarchar(max)='1,2'

--exec ANT_MECH_UPDATE_GERICHTE 60, 'erdnew', 1, 15, 'textnew'
--exec ANT_MECH_INSERT_GERICHTE 'erd', 10, 5, 'text', @STRING_ANEK, @STRING_ERD

drop proc if exists ANT_MECH_INSERT_GESCHAEFTE
go

create proc ANT_MECH_INSERT_GESCHAEFTE (@NAME varchar(50), @ERTRAEGLICHKEIT int, @STRING_ERD nvarchar(max))
as
begin
    begin transaction 
	set transaction isolation level read committed /* prevent dirty reads, don't care about non repeatable */
	begin try
		insert into TAB_GESCHAEFTE (NAME, ERTRAEGLICHKEIT) values (@NAME, @ERTRAEGLICHKEIT)
		declare @ID int = SCOPE_IDENTITY();
		--print(@ID)

		declare @TABLE_ERD table (ID int identity , ITEM nvarchar(124))
		insert into @TABLE_ERD
		select SUBSTRING(SPLITDATA,CHARINDEX(',',SPLITDATA)+1,LEN(SPLITDATA)) from FUN_SPLITSTRING (@STRING_ERD,',')

		declare @VALUE_ERD int
		declare @LOOP_ERD int = 1
		while @LOOP_ERD <= (select count (*) from STRING_SPLIT(@STRING_ERD, ',') where RTRIM(value) <> '') 
		begin
			if ((select count (*) from @TABLE_ERD where ID = @LOOP_ERD) = 1)
			begin
				set @VALUE_ERD = (select top 1 ITEM from @TABLE_ERD where ID = @LOOP_ERD)
				--print(@VALUE_ERD)
				if((select count (*) from TAB_ERDAEPFELSORTEN where ID = @VALUE_ERD) = 0)
				begin
					declare @errm varchar(255)
					set @errm = 'ERROR: No ID ' + cast(@VALUE_ERD as varchar(10)) + ' in TAB_ERDAEPFELSORTEN. [our roots we give, elude undoing]'
					raiserror('%s', 17, 5, @errm)
				end
				else
				begin
					insert into TAB_ERDAEPFELSORTEN_GESCHAEFTE (FORK_ERD, FORK_GESCH) values (@VALUE_ERD, @ID) 
				end

				set @LOOP_ERD = @LOOP_ERD + 1
			end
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

drop proc if exists ANT_MECH_UPDATE_GESCHAEFTE
go

create proc ANT_MECH_UPDATE_GESCHAEFTE (@ID int, @NAME varchar(50), @ERTRAEGLICHKEIT int)
as
begin
    begin transaction 
	set transaction isolation level read committed /* prevent dirty reads, don't care about non repeatable */
	begin try
		if (select count(ID) from TAB_GESCHAEFTE where ID = @ID) = 0
		begin
			declare @errm varchar(255) = 'ERROR: Given ID (' + cast(@ID as varchar(10)) + ') does not exist, try again. [potatoes save us from it''s ruin]';
			raiserror('%s', 18, 2, @errm)
		end
		else
		begin
			--print('update')
			update TAB_GESCHAEFTE
			set NAME = @NAME, ERTRAEGLICHKEIT = @ERTRAEGLICHKEIT
			where ID = @ID
			--print('commit trans')
			commit transaction
		end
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

--test data, it will be in gui checked if ids are correct (in real project error handling needed)
--declare @STRING_ERD nvarchar(max)='1,2'

--exec ANT_MECH_UPDATE_GESCHAEFTE 10, 'ew', 100
--exec ANT_MECH_INSERT_GESCHAEFTE 'ew', 5, @STRING_ERD