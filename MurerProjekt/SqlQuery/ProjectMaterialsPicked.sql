 --nulstille alle indeholde
 DELETE FROM Murer.ProjectMaterialsPicked ; DBCC CHECKIDENT ('Murer.ProjectMaterialsPicked', RESEED, 0);	
 


select * from Murer.ProjectMaterialsPicked
 



 Select MaterialsId,ProjectHouseId,ProjectMaterialsPickedId from Murer.ProjectMaterialsPicked
                                where MaterialsId=9 and ProjectHouseId=1


 -- vigtigt kom tilbag her hvis du er i tvivl 
 select 
 Murer.ProjectMaterialsPicked.MaterialsId as MaterialId,
 Murer.ProjectMaterialsPicked.ProjectMaterialsPickedId as PickedId ,
 --Murer.ProjectMaterialsPicked.ProjectHouseId as ProjectId ,
 Murer.ProjectMaterialsPicked.Amount as Antalstk ,
 Murer.ProjectMaterialsPicked.AmountKg as AntalKg ,
 Murer.ProjectMaterialsPicked.MaterialsType as MaterialType ,
 Murer.Materials.Name as MaterialsName , 
 Murer.Materials.ItemNumber as ItemNumber , 
 Murer.Materials.Price as Price,
 SUM(Murer.Materials.Price * Murer.ProjectMaterialsPicked.Amount) AS TotalPriceAmount,
 SUM(Murer.Materials.Price * Murer.ProjectMaterialsPicked.AmountKg) AS TotalPriceAmountKg
 from Murer.ProjectMaterialsPicked
 inner join Murer.ProjectHouse on Murer.ProjectHouse.ProjectHouseId = Murer.ProjectMaterialsPicked.ProjectHouseId
 inner join Murer.Materials on Murer.Materials.MaterialsId = Murer.ProjectMaterialsPicked.MaterialsId
 where Murer.ProjectHouse.ProjectHouseId = 1
 group by 
 Murer.ProjectMaterialsPicked.MaterialsId,
 Murer.ProjectMaterialsPicked.ProjectMaterialsPickedId,
 Murer.ProjectMaterialsPicked.Amount,
 Murer.ProjectMaterialsPicked.AmountKg,
 Murer.ProjectMaterialsPicked.MaterialsType,
 --Murer.ProjectMaterialsPicked.ProjectHouseId,
 Murer.Materials.Name,
 Murer.Materials.ItemNumber,
 Murer.Materials.Price




 -- kun til test 
  -- vigtigt kom tilbag her hvis du er i tvivl 
select

                                     Murer.Materials.Name as MaterialsName ,
                                     Murer.Materials.ItemNumber as ItemNumber ,
                                     Murer.ProjectMaterialsPicked.Amount as Antalstk ,
                                     Murer.ProjectMaterialsPicked.AmountKg as AntalKg ,
                                     Murer.Materials.Price as Price,
                                     SUM(Murer.Materials.Price * Murer.ProjectMaterialsPicked.Amount) AS TotalPriceAmount,
                                     SUM(Murer.Materials.Price * Murer.ProjectMaterialsPicked.AmountKg) AS TotalPriceAmountKg
                                     from Murer.ProjectMaterialsPicked
                                     inner join Murer.ProjectHouse on Murer.ProjectHouse.ProjectHouseId = Murer.ProjectMaterialsPicked.ProjectHouseId
                                     inner join Murer.Materials on Murer.Materials.MaterialsId = Murer.ProjectMaterialsPicked.MaterialsId
                                     where Murer.ProjectHouse.ProjectHouseId = 1

                                     group by
                                     Murer.ProjectMaterialsPicked.Amount,
                                     Murer.ProjectMaterialsPicked.AmountKg,
                                     Murer.Materials.Name,
                                     Murer.Materials.ItemNumber,
                                     Murer.Materials.Price



 -- hent id , projektid og materialetype for at begrænse antallet 
  select 
 Murer.ProjectMaterialsPicked.MaterialsId as MaterialId,
 Murer.ProjectMaterialsPicked.ProjectHouseId as ProjectId ,
 Murer.Materials.MaterialsType as MaterialType
 from Murer.ProjectMaterialsPicked
 inner join Murer.ProjectHouse on Murer.ProjectHouse.ProjectHouseId = Murer.ProjectMaterialsPicked.ProjectHouseId
 inner join Murer.Materials on Murer.Materials.MaterialsId = Murer.ProjectMaterialsPicked.MaterialsId
 where Murer.ProjectHouse.ProjectHouseId = 1
 group by 
 Murer.ProjectMaterialsPicked.MaterialsId,
 Murer.ProjectMaterialsPicked.ProjectHouseId,
 Murer.Materials.MaterialsType
 

 select
                                         Murer.ProjectMaterialsPicked.MaterialsId as MaterialId,
                                         Murer.ProjectMaterialsPicked.ProjectHouseId as ProjectId ,
                                         Murer.ProjectMaterialsPicked.MaterialsType as MaterialType
                                         from Murer.ProjectMaterialsPicked
                                         inner join Murer.ProjectHouse on Murer.ProjectHouse.ProjectHouseId = Murer.ProjectMaterialsPicked.ProjectHouseId
                                         inner join Murer.Materials on Murer.Materials.MaterialsId = Murer.ProjectMaterialsPicked.MaterialsId
                                         where Murer.ProjectHouse.ProjectHouseId = 1
                                         group by
                                         Murer.ProjectMaterialsPicked.MaterialsId,
                                         Murer.ProjectMaterialsPicked.ProjectHouseId,
                                         Murer.ProjectMaterialsPicked.MaterialsType



 -- update med samme materialtype
Update  Murer.ProjectMaterialsPicked 
set MaterialsId=10 , Amount=0 , AmountKg=5900
from Murer.ProjectMaterialsPicked
inner join Murer.Materials on Murer.Materials.MaterialsId = Murer.ProjectMaterialsPicked.ProjectHouseId
where ProjectHouseId=1 and Murer.Materials.MaterialsId=9 and Murer.Materials.MaterialsType=3

--delete 
delete from Murer.ProjectMaterialsPicked
where ProjectMaterialsPickedId = 14
 --Update sektion 
 update Murer.ProjectMaterialsPicked
 set MaterialsId=30 , Amount = 9800 , MaterialsType = 15
 where ProjectHouseId = 1

Update Murer.ProjectMaterialsPicked
set MaterialsId=30 , MaterialsType=15, Amount=8700 , AmountKg=0
where ProjectMaterialsPickedId = 'Opmurings'


 --tilføj sektion 
 insert into Murer.ProjectMaterialsPicked(ProjectHouseId,MaterialsId,MaterialsType,Amount,AmountKg)
 values(1,29,15,5800,0)

 insert into Murer.ProjectMaterialsPicked(ProjectHouseId,MaterialsId,MaterialsType,Amount,AmountKg)
 values(1,10,3,0,5900)

insert into Murer.ProjectMaterialsPicked (MaterialsId,ProjectHouseId,Amount,AmountKg)
values (0,57,0,5900)


 --jeg har lavet det på den måde at foreign key er i selve projecthousepicked 
 --på den måde viser den projecthouse information ved dat lave en innerjoin

 --det her er en test til hvis man skal vise det frem i en liste med pris og antal 

 select
                                         Murer.ProjectMaterialsPicked.MaterialsId as MaterialId,
                                         Murer.ProjectMaterialsPicked.ProjectHouseId as ProjectId ,
                                         Murer.ProjectMaterialsPicked.MaterialsType as MaterialType
                                         from Murer.ProjectMaterialsPicked
                                         inner join Murer.ProjectHouse on Murer.ProjectHouse.ProjectHouseId = Murer.ProjectMaterialsPicked.ProjectHouseId
                                         inner join Murer.Materials on Murer.Materials.MaterialsId = Murer.ProjectMaterialsPicked.MaterialsId
                                         where Murer.ProjectHouse.ProjectHouseId = 1 and Murer.Materials.MaterialsType=15
                                         group by
                                         Murer.ProjectMaterialsPicked.MaterialsId,
                                         Murer.ProjectMaterialsPicked.ProjectHouseId,
                                         Murer.ProjectMaterialsPicked.MaterialsType