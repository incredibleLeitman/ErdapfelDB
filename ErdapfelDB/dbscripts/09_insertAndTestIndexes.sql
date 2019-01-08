use ErdapfelDB
go

drop index if exists GUIDE_GESCHMAECKER on TAB_GESCHMAECKER
go

drop fulltext index on TAB_GESCHMAECKER
go

print('before:')
set statistics time on 
select ID from TAB_GESCHMAECKER where BEZEICHNUNG like + '%' + 'mmmmmmmmmmmmmmmmmmmmmm' + '%' 
set statistics time off
go

create unique index GUIDE_GESCHMAECKER on TAB_GESCHMAECKER (ID)
go

create fulltext catalog CAT_ERDAPFEL
go

create fulltext index on TAB_GESCHMAECKER (BEZEICHNUNG)
key index GUIDE_GESCHMAECKER on CAT_ERDAPFEL
with change_tracking auto
go

print('after:')
set statistics time on 
select ID from TAB_GESCHMAECKER where BEZEICHNUNG like + '%' + 'mmmmmmmmmmmmmmmmmmmmmm' + '%' 
set statistics time off
go