insert into Murer.Person(FirstName,Age,UserName,PhoneNumber)
values ('Noora','2019-10-22','Noora','25252225' )


select  FirstName , Sum(DateDiff(MONTH,Age,GETDATE()))/12 as ActuelAge  from murer.Person 

group by FirstName,Age



select * from murer.Person

select CityName , PostCode from City where City.CityName like '%Solrød%' and City.PostCode=2680