--slet alle eller nulstille 
DELETE FROM Murer.ProjectHouseChoices ; DBCC CHECKIDENT ('Murer.ProjectHouseChoices', RESEED, 0);	

--vise alt 
select * from Murer.ProjectHouseChoices

Select MaterialsId,ProjectHouseId,ProjectMaterialsPickedId from Murer.ProjectMaterialsPicked
                                where MaterialsId=29 and ProjectHouseId=1



-- tilføje valg til projecthousechoices 
-- husk på at 1 for ja og 0 for nej . 
insert into Murer.ProjectHouseChoices(PersonId,IsUdhaeng,HasGavl,IsGlasuld,IsBakkeMortel,IsSkifer,IsHulFuge,AmountOfWindows)
values (7,1,1,1,1,1,1,3)

--updater indeholde , brug 7 og 15 da jeg bruger den til razor tjek 
update Murer.ProjectHouseChoices
set IsParcelHus=1
where PersonId = 7 and ProjectHouseChoicesId = 1
update Murer.ProjectHouseChoices
set IsMurpap=1
where PersonId = 7 and ProjectHouseChoicesId = 1


--tilføj flere datatyper til table 
alter table Murer.ProjectHouseChoices
add HasBinder BIT Default 1

--Slet datatype . 
alter table Murer.ProjectHouseChoices
drop column HasBinder 

--slet rækker med projektid 
delete from Murer.ProjectHouseChoices
where ProjectHouseChoicesId = 2

