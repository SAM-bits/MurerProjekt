-- slet alle 
DELETE FROM Murer.AdditionRegister; DBCC CHECKIDENT ('Murer.AdditionRegister', RESEED, 0);	

--vise alle 
select * from Murer.AdditionRegister



-- vis det tilvalgte med navn og pris 
select Murer.Addition.name as Tillægs , Murer.Addition.Price as Pris from Murer.AdditionRegister
inner join Murer.Addition on Murer.AdditionRegister.AdditionId = Murer.Addition.AdditionId
where ProjectHouseChoicesId = 1 and ProjectHouseId = 1

--slet 
delete from Murer.AdditionRegister
where AdditionRegisterId between 12 and 70

-- tilføje tillæg 

-- ændre tillæg 
