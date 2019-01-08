use ErdapfelDB
go

drop proc if exists ANT_MECH_SEARCH_GESCHMACKER
go

create proc ANT_MECH_SEARCH_GESCHMACKER (@NAME varchar(50))
as
begin
    begin transaction 
	set transaction isolation level read committed /* prevent dirty reads, don't care about non repeatable */
	begin try
		select ID, BEZEICHNUNG from TAB_GESCHMAECKER where BEZEICHNUNG like '%' + @NAME + '%'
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

exec ANT_MECH_SEARCH_GESCHMACKER @Name = 'mmmmmmm'
go