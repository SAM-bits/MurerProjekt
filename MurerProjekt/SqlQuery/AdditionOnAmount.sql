 --nulstille alle indeholde
 DELETE FROM Murer.AdditionOnAmount ; DBCC CHECKIDENT ('Murer.AdditionOnAmount', RESEED, 0);	
 
 select * from Murer.AdditionOnAmount

 select Murer.Addition.Name as TillægNavn ,Murer.Addition.Price as PrisEnhed , Murer.AdditionOnAmount.Amount,Murer.AdditionOnAmount.Price from Murer.AdditionOnAmount
 inner join Murer.Addition on Murer.Addition.AdditionId = Murer.AdditionOnAmount.AdditionId
 where Murer.AdditionOnAmount.ProjectHouseId=1
 

