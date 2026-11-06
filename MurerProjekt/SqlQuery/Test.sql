DELETE FROM Murer.Person; DBCC CHECKIDENT ('Murer.Person', RESEED, 0);	







insert into Murer.Person(FirstName,Age,UserName,PhoneNumber)
values ('Noora','2019-10-22','Noora','25252225' )


select  FirstName , Sum(DateDiff(MONTH,Age,GETDATE()))/12 as ActuelAge  from murer.Person 

group by FirstName,Age



select * from murer.Person

select CityName , PostCode from City where City.CityName like '%Solrød%' and City.PostCode=2680

Insert Into Murer.Person(IsSupervisor,FirstName,LastName,Email,PhoneNumber,Address,CityId,UserName,UserPassword,Age)
                                Values (1,'Saif','Atyaif','saif@gmail.com','52177690','Majengen 12',(select CityId from City where CityName='Solrød Strand' and PostCode=2680) , 'SaifMadie','3299256331!Sam','1990-12-14')


select IsSupervisor,FirstName,LastName,Email,PhoneNumber,Address,City.CityName,City.PostCode,UserName,UserPassword,Sum(DateDiff(MONTH,Age,GETDATE()))/12 as ActuelAge from Murer.Person 
inner join City on Murer.Person.CityId=City.CityId
where Personid = 1
group by IsSupervisor,FirstName,LastName,Email,PhoneNumber,Address,City.CityName,City.PostCode,UserName,UserPassword;



select * from Murer.Person 
where Personid=0 or FirstName = 'Saif' or PhoneNumber =null 