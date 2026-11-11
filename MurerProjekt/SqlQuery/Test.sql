DELETE FROM Murer.Person; DBCC CHECKIDENT ('Murer.Person', RESEED, 0);	




DELETE FROM Murer.Materials ; DBCC CHECKIDENT ('Murer.Materials', RESEED, 0);	




select * from Murer.Materials
select * from Murer.MaterialsType


insert into Murer.Materials (MaterialsType,Name,ItemNumber,Price,Color,Lenght_mm,Width_mm,Height_mm,Weight_kg,Store,AmountPerM2)
values (0,'IsoOver180','2333234',269,'Yellow',2000,1810,190,5,'Bygma',1.9)

insert into Murer.Materials (MaterialsType,Name,ItemNumber,Price,Color,Lenght_mm,Width_mm,Height_mm,Weight_kg,Store,AmountPerM2)
values (0,'IsoOver200','2333264',269,'Yellow',2000,1810,190,5,'Bygma',1.9)

insert into Murer.Materials (MaterialsType,Name,ItemNumber,Price,Color,Lenght_mm,Width_mm,Height_mm,Weight_kg,Store,AmountPerM2)
values (0,'IsoOver190','2333234',269,'Yellow',2000,1810,190,5,'Bygma',1.9)






















insert into Murer.Person(FirstName,Age,UserName,PhoneNumber)
values ('Noora','2019-10-22','Noora','25252225' )


select  FirstName , Sum(DateDiff(MONTH,Age,GETDATE()))/12 as ActuelAge  from murer.Person 

group by FirstName,Age



select * from murer.Person




select CityName , PostCode from City where City.CityName like '%Solrød%' and City.PostCode=2680

Insert Into Murer.Person(IsAdmin,IsEmployee,FirstName,LastName,Email,PhoneNumber,Address,CityId,UserName,UserPassword,Age)
                                Values (1,0,'Saif','Atyaif','saif@gmail.com','52177690','Majengen 12',(select CityId from City where CityName='Solrød Strand' and PostCode=2680) , 'SaifMadie','3299256331!Sam','1990-12-14')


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