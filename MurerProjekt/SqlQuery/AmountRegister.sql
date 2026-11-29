 --nulstille alle indeholde
 DELETE FROM Murer.AmountRegister ; DBCC CHECKIDENT ('Murer.AmountRegister', RESEED, 0);	
 
 select * from Murer.AmountRegister
 