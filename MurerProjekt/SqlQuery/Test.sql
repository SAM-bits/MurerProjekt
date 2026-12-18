DELETE FROM Murer.Person; DBCC CHECKIDENT ('Murer.Person', RESEED, 0);	
DELETE FROM Murer.Materials ; DBCC CHECKIDENT ('Murer.Materials', RESEED, 0);	
DELETE FROM Murer.ProjectHouseChoices ; DBCC CHECKIDENT ('Murer.ProjectHouseChoices', RESEED, 0);	
DELETE FROM Murer.ProjectMaterialsPicked ; DBCC CHECKIDENT ('Murer.ProjectMaterialsPicked', RESEED, 0);	

select * from Murer.AmountRegister
select * from Murer.ProjectHouse
select * from Murer.Materials
select * from Murer.Person
select * from Murer.Addition
select * from Murer.ProjectHouseChoices
select * from Murer.ProjectMaterialsPicked
select * from Murer.AdditionRegister

select Murer.Addition.Price from Murer.Addition
where AdditionId=17


select * from Murer.ProjectHouseChoices where PersonId=7 and ProjectHouseChoicesId=21


delete from Murer.ProjectHouse
where ProjectHouseId =9


select * from Murer.ProjectHouseChoices where PersonId=7 and ProjectHouseChoicesId=1



SELECT Murer.Materials.Name as Name , Murer.Materials.Lenght_mm as Lenght , Murer.Materials.Width_mm as width , Amount
FROM Murer.ProjectMaterialsPicked
inner join Murer.Materials on Murer.ProjectMaterialsPicked.MaterialsId = Murer.Materials.MaterialsId
WHERE Murer.Materials.MaterialsType BETWEEN 17 AND 23 and ProjectHouseId = 1 
group by 
Murer.Materials.Name,
Murer.Materials.Lenght_mm,
Murer.Materials.Width_mm,
Amount


SELECT 
                                Murer.Materials.MaterialsId as Matid ,
                                Murer.Materials.MaterialsType as MatType ,
                                Murer.Materials.Name as Name ,
                                Murer.Materials.ItemNumber as ItemNumber ,
                                Murer.Materials.Price as Price ,
                                Murer.Materials.Color as Color ,
                                Murer.Materials.Lenght_mm as Lenght ,
                                Murer.Materials.Width_mm as width ,
                                Murer.Materials.Height_mm as Height,
                                Murer.Materials.Weight_KG as Kg,
                                Murer.Materials.Lamda as Lambda,
                                Murer.Materials.Store as Store,
                                Murer.Materials.AmountPerM2 as Store,
                                Amount


                                FROM Murer.ProjectMaterialsPicked
                                inner join Murer.Materials on Murer.ProjectMaterialsPicked.MaterialsId = Murer.Materials.MaterialsId
                                WHERE Murer.Materials.MaterialsType BETWEEN 17 AND 23 and ProjectHouseId = 1 
                                group by 

                                Murer.Materials.MaterialsId,
                                Murer.Materials.MaterialsType,
                                Murer.Materials.Name,
                                Murer.Materials.ItemNumber,
                                Murer.Materials.Price,
                                Murer.Materials.Color,
                                Murer.Materials.Lenght_mm,
                                Murer.Materials.Width_mm,
                                Murer.Materials.Height_mm,
                                Murer.Materials.Weight_KG,
                                Murer.Materials.Lamda,
                                Murer.Materials.Store,
                                Murer.Materials.AmountPerM2,
                                Amount



-- vis alle 

 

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

 --



 create table Murer.ProjectMaterialsPicked 
 (
 ProjectMaterialsPickedId int primary key identity ,
 MaterialsId int foreign key (MaterialsId) references Murer.Materials(MaterialsId),
 MaterialsAmount int ,
 
 );
 






update Murer.ProjectHouseChoices
set AmountOfWindows=20
where ProjectHouseChoicesId = 15

update Murer.Addition
set AdditionPrice = 180
where AdditionId = 'SaalbaenkSkiferPrMeter'

Update Murer.Materials
set Price=235
where MaterialsId = 35

alter table Murer.ProjectHouse
add WindowsLenght1 Float default 0 ;

ALTER TABLE Murer.ProjectHouseChoices
alter column AmountOfWindows int 

select * from Murer.ProjectHouseChoices where PersonId=@personId and ProjectHouseChoicesId=@choiceId 


update Murer.ProjectHouseChoices
set IsUdhaeng=1 , HasGavl = 1 , IsKingSpan = 0 , IsGlasuld = 1 , IsFugningDoorWindows = 1 ,IsKvader = 1, IsGesims = 0 , IsSojler = 1 , HasCarlsberg = 1 , HasDoubleOverLigger = 0 , IsSkifer = 0 , IsRulleSkifte = 1 , IsHulFuge = 1 , IsLoberforbandt1 = 1 , IsFilt = 0 
where PersonId = 7 and ProjectHouseChoicesId = 10 




delete Murer.ProjectHouse 
where ProjectHouseId=52



Select ProjectHouseId,
                            Name,
                            LenghtOfHouse,
                            HouseOverallM2,
                            AmountOfWindowsM2,
                            AmountOfDoorsM2,
                            
                            HouseHeight,
                            AmountWindowSaalBaenk,
                            AmountOfSpidsGavl,
                            AmountOfUdhaengGavl,
                            HeightOfGavl,
                            AmountOfSojler ,
                            AmountOfHjorner,
                            AmountOfCarlsberg,
                            AmountOfDoubleOverligger,
                            HeightOfSojler

                            from Murer.ProjectHouse
                            where PersonId = 1  and ProjectHouseId=1 



insert into Murer.ProjectHouse(Name,LenghtOfHouse,HouseOverallM2,ProjectHouseChoicesId,PersonId)
values ('TestChoise',111,17,1,1)

insert into Murer.ProjectHouseChoices(IsUdhaeng,HasGavl,IsKingSpan,IsGlasuld)
values (1,1,0,1)

Alter table Murer.ProjectHouse
add HeightOfSojler float ;


select ChoiceValue from Murer.ProjectHouseChoices where PersonId=7 and ChoiceValue>0

SELECT ChoiceValue AS ValuePicked
FROM Murer.ProjectHouseChoices
UNPIVOT
(ChoiceValue FOR ChoiceName IN
(
    IsUdhaeng,
    HasGavl,
    IsKingSpan,
    IsGlasuld,
    IsFugningDoorWindows,
    IsGesims,
    IsSojler,
    IsKvader,
    HasSkraldspandSkjuler,
    HasCarlsberg,
    IsSkifer,
    IsRulleSkifte,
    IsFilt,

    -- Fugetyper
    IsbrandteFuge,
    IsfladskaarenFuge,
    IsHamborgFuge,
    IsHulFuge,
    IsIndadkeletFuge,
    IsRygFuge,
    IsSkrabeFuge,
    IsTilbageliggendeFuge,
    IsTrykketFuge,
    IsVandfaldsFuge,

    -- Forbandt
    IsKrydsforbandt,
    IsLoberforbandt1,
    IsLoberforbandt2,
    Is1_4StensforbandtA,
    Is1_4StensforbandtB,
    Is1_2Stensforbandt,
    IsBlokforbandt
)) AS ShowPickedValue
WHERE ChoiceValue> 0  and personid =7



--sletning sektion 
alter table Murer.AmountRegister
drop column HouseHeight




select * from Murer.AdditionRegister
 

 EXEC sp_help 'Murer.ProjectHouse';



SELECT
    COLUMN_NAME,
    DATA_TYPE
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_SCHEMA = 'Murer'
AND TABLE_NAME = 'ProjectHouse';












select AdditionPrice from Murer.Addition
where AdditionId='Stillads3m'


insert into Murer.AdditionRegister(AmountRegisterId,AdditionId)
values(1,'BakkeMortelOpmuringTillaeg')

update Murer.Addition
set AdditionPrice = 3501
where AdditionId = 'BakkeMortelOpmuringTillaeg'

exec sp_rename 'Murer.AdditionRegister.AdditionRegister','AdditionRegisterId','column'








Select Murer.Person.UserName , Murer.Person.UserPassword , Murer.Person.IsAdmin,Murer.Person.IsEmployee , Murer.Person.PersonId , concat(firstName,' ',lastname) from Murer.Person
                                where UserName = 'SaifMadie' and UserPassword = '3299256331!Sam'









select * from Murer.Materials
where MaterialsType = 15

update murer.Materials 
set name='Mursten rød Blødstrøgne'
where materialsid = 30

select * from Murer.Materials


insert into Murer.Materials (MaterialsType,Name,ItemNumber,Price,Color,Lenght_mm,Width_mm,Height_mm,Weight_kg,Store,AmountPerM2)
values (17,'RIO Sålbænk1210','68202164592',170,'Sort',1210,150,0,0,'Stark',0)

insert into Murer.Materials (MaterialsType,Name,ItemNumber,Price,Color,Lenght_mm,Width_mm,Height_mm,Weight_kg,Store,AmountPerM2)
values (17,'RIO Sålbænk1330','68202164593',190,'Sort',1330,150,0,0,'Stark',0)

insert into Murer.Materials (MaterialsType,Name,ItemNumber,Price,Color,Lenght_mm,Width_mm,Height_mm,Weight_kg,Store,AmountPerM2)
values (17,'RIO Sålbænk1450','68202164594',215,'Sort',1450,150,0,0,'Stark',0)

insert into Murer.Materials (MaterialsType,Name,ItemNumber,Price,Color,Lenght_mm,Width_mm,Height_mm,Weight_kg,Store,AmountPerM2)
values (17,'RIO Sålbænk1550','68202164595',215,'Sort',1550,150,0,0,'Stark',0)

insert into Murer.Materials (MaterialsType,Name,ItemNumber,Price,Color,Lenght_mm,Width_mm,Height_mm,Weight_kg,Store,AmountPerM2)
values (17,'RIO Sålbænk1800','68202164597',270,'Sort',1800,150,0,0,'Stark',0)

insert into Murer.Materials (MaterialsType,Name,ItemNumber,Price,Color,Lenght_mm,Width_mm,Height_mm,Weight_kg,Store,AmountPerM2)
values (17,'RIO Sålbænk2000','68202164599',300,'Sort',2000,150,0,0,'Stark',0)

insert into Murer.Materials (MaterialsType,Name,ItemNumber,Price,Color,Lenght_mm,Width_mm,Height_mm,Weight_kg,Store,AmountPerM2)
values (17,'RIO Sålbænk2200','68202164600',300,'Sort',2200,150,0,0,'Stark',0)

update Murer.Materials
set Price = 331
where MaterialsId = 38




insert into Murer.Materials (MaterialsType,Name,ItemNumber,Price,Color,Lenght_mm,Width_mm,Height_mm,Weight_kg,Store,AmountPerM2)
values (0,'IsoOver200','2333264',269,'Yellow',2000,1810,190,5,'Bygma',1.9)

insert into Murer.Materials (MaterialsType,Name,ItemNumber,Price,Color,Lenght_mm,Width_mm,Height_mm,Weight_kg,Store,AmountPerM2)
values (0,'IsoOver190','2333234',269,'Yellow',2000,1810,190,5,'Bygma',1.9)




select * from Murer.projectHouse


update  Murer.Materials
set Store='Ghmortel.dk'
where MaterialsId = 31;

select * from murer.Materials


update murer.Materials
set MaterialsType = 6
where MaterialsId =5;




insert into murer.ProjectHouse (Name,LenghtOfHouse,HouseOverallM2,AmountOfWindowsM2,AmountOfDoorsM2,PersonId)
values ('MyHouse',80,150,14,16,1)

insert into Murer.Addition(ProjectHouseId,BoksHusTillaeg)
values (1,(select BoksHusTillaeg from Murer.AdditionPrices   )) 


select * from murer.person

select MaterialsType,Name,ItemNumber,Price,Color,Lenght_mm,Width_mm,Height_mm,Weight_kg,Lamda,Store,AmountPerM2 from Murer.Materials


drop table Murer.Materials
drop table Murer.MaterialsType



Select Name,LenghtOfHouse,HouseOverallM2,AmountOfWindowsM2,AmountOfDoorsM2 from Murer.ProjectHouse
                              where PersonId = 1









insert into Murer.Person(FirstName,Age,UserName,PhoneNumber)
values ('Noora','2019-10-22','Noora','25252225' )


select  FirstName , Sum(DateDiff(MONTH,Age,GETDATE()))/12 as ActuelAge  from murer.Person 

group by FirstName,Age



select * from murer.Person




select CityName , PostCode from City where City.CityName like '%Solrød%' and City.PostCode=2680

Insert Into Murer.Person(IsAdmin,IsEmployee,FirstName,LastName,Email,PhoneNumber,Address,CityId,UserName,UserPassword,Age)
                                Values (0,0,'Saif','Atyaif','ssif@gmail.com','52177630','Majengen 12',(select CityId from City where CityName='Solrød Strand' and PostCode=2680) , 'user','Userlogin!','1990-12-14')


select IsAdmin,IsEmployee,FirstName,LastName,Email,PhoneNumber,Address,City.CityName,City.PostCode,UserName,UserPassword,Sum(DateDiff(MONTH,Age,GETDATE()))/12 as ActuelAge from Murer.Person 
inner join City on Murer.Person.CityId=City.CityId
where Personid = 1
group by IsAdmin,IsEmployee,FirstName,LastName,Email,PhoneNumber,Address,City.CityName,City.PostCode,UserName,UserPassword;



select * from Murer.Person 
where Personid=1 or FirstName = 'Saif' or PhoneNumber =null 



select IsAdmin,IsEmployee,FirstName,LastName,Email,PhoneNumber,Address,City.CityName,City.PostCode,UserName,UserPassword,Sum(DateDiff(MONTH,Age,GETDATE()))/12 as ActuelAge from Murer.Person
                                inner join City on Murer.Person.CityId=City.CityId
                                where Personid = 4 or FirstName=null or PhoneNumber= null or Email=null
                                group by IsAdmin,IsEmployee,FirstName,LastName,Email,PhoneNumber,Address,City.CityName,City.PostCode,UserName,UserPassword;

update Murer.person 
set  IsEmployee = 1
where Personid = 4


--tilføj tillæg : 

insert into Murer.Addition(AdditionId,AdditionPrice)
values ('BoksHus',4500)
insert into Murer.Addition(AdditionId,AdditionPrice)
values ('Stillads',4500)

insert into Murer.AmountRegister(AdditionsId)
values ((select * from Murer.Addition where AdditionId='BoksHus'))

-- tilføje tillæg til amounterRegister 

insert into Murer.AmountAddition(AmountRegisterId,AdditionId)
values (1,'BoksHus')
insert into Murer.AmountAddition(AmountRegisterId,AdditionId)
values (1,'Stillads')