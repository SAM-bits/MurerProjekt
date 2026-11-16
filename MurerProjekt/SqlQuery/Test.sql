DELETE FROM Murer.Person; DBCC CHECKIDENT ('Murer.Person', RESEED, 0);	
DELETE FROM Murer.Materials ; DBCC CHECKIDENT ('Murer.Materials', RESEED, 0);	



-- vis alle 
select * from Murer.AmountRegister
select * from Murer.ProjectHouse
select * from Murer.Materials
select * from Murer.Person
select * from Murer.Addition
select * from Murer.AdditionRegister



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

select * from Murer.MaterialsType


insert into Murer.Materials (MaterialsType,Name,ItemNumber,Price,Color,Lenght_mm,Width_mm,Height_mm,Weight_kg,Store,AmountPerM2)
values (4,'FunktionsMørtel 2MPa','1050',2,'Grå',0,0,0,1,'Bygma',70)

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