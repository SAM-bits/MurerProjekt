--nulstilling af person 
DELETE FROM Murer.Person ; DBCC CHECKIDENT ('Murer.Person', RESEED, 0);	

-- vise alle 
select * from Murer.Person

delete Murer.Person
where PersonId = 12

-- tilføj person
Insert Into Murer.Person(IsAdmin,IsEmployee,FirstName,LastName,Email,PhoneNumber,Address,CityId,UserName,UserPassword,Age)
Values (0,0,'Saif','Atyaif','ssif@gmail.com','52177630','Majengen 12',(select CityId from City where CityName='Solrød Strand' and PostCode=2680) , 'user','Userlogin!','1990-12-14')



-- vis alle ved brug af date . 
select  FirstName , Sum(DateDiff(MONTH,Age,GETDATE()))/12 as ActuelAge  from murer.Person 

group by FirstName,Age


-- visning af personer med innerjoin til city. 
select IsAdmin,IsEmployee,FirstName,LastName,Email,PhoneNumber,Address,City.CityName,City.PostCode,UserName,UserPassword,Sum(DateDiff(MONTH,Age,GETDATE()))/12 as ActuelAge from Murer.Person
inner join City on Murer.Person.CityId=City.CityId
where Personid = 4 or FirstName=null or PhoneNumber= null or Email=null
group by IsAdmin,IsEmployee,FirstName,LastName,Email,PhoneNumber,Address,City.CityName,City.PostCode,UserName,UserPassword;
