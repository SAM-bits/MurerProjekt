 --nulstille alle indeholde
 DELETE FROM Murer.ProjectMaterialsPicked ; DBCC CHECKIDENT ('Murer.ProjectMaterialsPicked', RESEED, 0);	
 
 
 -- vigtigt kom tilbag her hvis du er i tvivl 
 select Murer.ProjectMaterialsPicked.MaterialsId as MaterialId, Murer.ProjectMaterialsPicked.ProjectMaterialsPickedId as PickedId , Murer.ProjectMaterialsPicked.MaterialsAmount as Antal,Murer.Materials.Name as MaterialsName , Murer.Materials.ItemNumber as ItemNumber from Murer.ProjectMaterialsPicked
 inner join Murer.ProjectHouse on Murer.ProjectHouse.ProjectHouseId = Murer.ProjectMaterialsPicked.ProjectHouseId
 inner join Murer.Materials on Murer.Materials.MaterialsId = Murer.ProjectMaterialsPicked.MaterialsId
 where Murer.ProjectHouse.ProjectHouseId = 11

 update Murer.AmountRegister
 set ProjectMaterialsPickedId=1
 where ProjectHouseId = 7

 insert into Murer.ProjectMaterialsPicked(ProjectHouseId,MaterialsId,MaterialsAmount)
 values(11,4,2)

 --jeg har lavet det på den måde at foreign key er i selve projecthousepicked 
 --på den måde viser den projecthouse information ved dat lave en innerjoin