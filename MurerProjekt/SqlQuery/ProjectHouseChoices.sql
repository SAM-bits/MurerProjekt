--slet alle eller nulstille 
DELETE FROM Murer.ProjectHouseChoices ; DBCC CHECKIDENT ('Murer.ProjectHouseChoices', RESEED, 0);	

--vise alt 
select * from Murer.ProjectHouseChoices

-- tilføje valg til projecthousechoices 
-- husk på at 1 for ja og 0 for nej . 
insert into Murer.ProjectHouseChoices(IsUdhaeng,HasGavl,IsKingSpan,IsGlasuld)
values (1,1,0,1)