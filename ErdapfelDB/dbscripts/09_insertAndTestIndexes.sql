use ErdapfelDB
go

drop index if exists GUIDE_GESCHMAECKER on GESCHMAECKER
go

print('before:')
set statistics time on 
select ID from TAB_GESCHMAECKER where BEZEICHNUNG = 'uschmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmchrie'
set statistics time off
go

create unique index GUIDE_GESCHMAECKER on TAB_GESCHMAECKER (ID, BEZEICHNUNG)
go

print('after:')
set statistics time on 
select ID from TAB_GESCHMAECKER where BEZEICHNUNG = 'uschmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmchrie'
set statistics time off
go