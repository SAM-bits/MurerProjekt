
--slet alle eller nulstille
DELETE FROM Murer.Materials ; DBCC CHECKIDENT ('Murer.Materials', RESEED, 0);	

--vise alle 
select * from Murer.Materials

-- tilføj materialer . 

insert into Murer.Materials (MaterialsType,Name,ItemNumber,Price,Color,Lenght_mm,Width_mm,Height_mm,Weight_kg,Store,AmountPerM2)
values (17,'RIO Sålbænk1210','68202164592',170,'Sort',1210,150,0,0,'Stark',0)

--updatere materialer 
update Murer.Materials
set Price = 331
where MaterialsId = 38