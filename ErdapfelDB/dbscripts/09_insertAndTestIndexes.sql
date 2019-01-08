use ErdapfelDB
go

drop index if exists GUIDE_GESCHMAECKER on TAB_GESCHMAECKER
go

drop fulltext index on TAB_GESCHMAECKER
go

print('before:')
set statistics time on 
select ID from TAB_GESCHMAECKER where BEZEICHNUNG contains 'mmmmmmmmmmmmmmmmmmmmmm'
set statistics time off
go

create unique index GUIDE_GESCHMAECKER on TAB_GESCHMAECKER (ID)
go

create fulltext index on TAB_GESCHMAECKER (ID, BEZEICHNUNG)
key index GUIDE_GESCHMAECKER
with change_tracking auto
go

print('after:')
set statistics time on 
select ID from TAB_GESCHMAECKER where BEZEICHNUNG contains 'mmmmmmmmmmmmmmmmmmmmmm'
set statistics time off
go