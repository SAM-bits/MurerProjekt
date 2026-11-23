-- nulstilling af project house 
DELETE FROM Murer.ProjectHouse ; DBCC CHECKIDENT ('Murer.ProjectHouse', RESEED, 0);	

-- Opret et projekt hus som har tilknytning til en id 
insert into murer.ProjectHouse (Name,LenghtOfHouse,HouseOverallM2,AmountOfWindowsM2,AmountOfDoorsM2,PersonId)
values ('MyHouse',80,150,14,16,1)