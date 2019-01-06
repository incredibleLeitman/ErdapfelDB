use ErdapfelDB
go

drop index if exists NUMEROUS_GESCHMAECKER on GESCHMAECKER
go

print('before:')
set statistics time on 
select ID from GESCHMAECKER where BEZEICHNUNG = 'uschmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmchrie'
set statistics time off
go

create unique index NUMEROUS_GESCHMAECKER on GESCHMAECKER (ID, BEZEICHNUNG)
go

print('after:')
set statistics time on 
select ID from GESCHMAECKER where BEZEICHNUNG = 'uschmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmmchrie'
set statistics time off
go