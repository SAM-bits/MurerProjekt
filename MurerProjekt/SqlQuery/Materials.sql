
--slet alle eller nulstille
DELETE FROM Murer.Materials ; DBCC CHECKIDENT ('Murer.Materials', RESEED, 0);	

--vise alle 
select * from Murer.Materials

-- tilføj materialer . 

insert into Murer.Materials (MaterialsType,Name,ItemNumber,Price,Color,Lenght_mm,Width_mm,Height_mm,Weight_kg,Lamda,Store,AmountPerM2)
values (16,'Alfix (CementGrå)DuraPuds 710','9033593',298,'Grå',0,0,0,20,0,'Jemoffix.dk',0)

--updatere materialer 
update Murer.Materials
set AmountPerM2 = 15, Store = 'Bygma.dk' , ItemNumber = '074828' , Price = 430 , Name='ICOPAL PF Murpap' , Width_mm=500,Lenght_mm=15000
where MaterialsId = 6

-- slet fra id . 
delete from Murer.Materials
where MaterialsId = 28

