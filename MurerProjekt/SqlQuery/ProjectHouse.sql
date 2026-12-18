-- nulstilling af project house 
DELETE FROM Murer.ProjectHouse ; DBCC CHECKIDENT ('Murer.ProjectHouse', RESEED, 0);	



Select * From Murer.ProjectHouse

-- Opret et projekt hus som har tilknytning til en id 
insert into murer.ProjectHouse (Name,LenghtOfHouse,HouseOverallM2,AmountOfWindowsM2,AmountOfDoorsM2,PersonId,AmountOfUdhaengGavl,)
values ('MyHouseTest',80,150,14,16,7,2,)


update Murer.ProjectHouse
set AmountOfUdhaengGavl=2 , AmountOfSojler = 2 , AmountOfCarlsberg = 2 , AmountOfDoubleOverligger = 2 


-- slet enk
4
select * from murer.ProjectHouse
delete from Murer.ProjectHouse
where ProjectHouseId =4

2
select * from murer.ProjectMaterialsPicked
delete from Murer.ProjectMaterialsPicked
where ProjectHouseId =4

3
select * from murer.AdditionOnAmount
delete from Murer.AdditionOnAmount
where ProjectHouseId=4


1 
select * from Murer.AdditionRegister
delete from Murer.AdditionRegister
where ProjectHouseId=4
