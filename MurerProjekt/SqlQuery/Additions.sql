-- slet alle 
DELETE FROM Murer.Addition; DBCC CHECKIDENT ('Murer.Addition', RESEED, 0);	

--vise alle 
select * from Murer.Addition


-- tilføj tillæg
insert into Murer.Addition(AdditionId,AdditionPrice)
values ('BoksHus',4500)
insert into Murer.Addition(AdditionId,AdditionPrice)
values ('Stillads',4500)