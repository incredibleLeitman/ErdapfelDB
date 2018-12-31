use ErdapfelDB
go

drop proc if exists STOPRO_DETAIL
go

-- VIEW TABLE DATA
create proc STOPRO_DETAIL (@TABLENAME as varchar(255), @ID as int)
as
begin
    begin transaction 
    set transaction isolation level read committed /* prevent dirty reads, don't care about non repeatable */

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
end
go

exec STOPRO_DETAIL @TABLENAME = 'ANEKDOTEN', @ID = 1
go

-- VIEW DROPDOWN DATA
drop proc if exists GET_ANEKDOTEN_DROPDOWNS
go

create proc GET_ANEKDOTEN_DROPDOWNS (@TABLENAME as varchar(255), @ID as int)
as
begin
    begin transaction 
    set transaction isolation level read committed /* prevent dirty reads, don't care about non repeatable */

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
end
go

exec GET_ANEKDOTEN_DROPDOWNS @TABLENAME = 'ANEKDOTEN', @ID = 1
go