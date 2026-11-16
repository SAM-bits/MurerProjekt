
Create table Murer.Person 
(
PersonId int Primary key Identity,
IsAdmin int ,
IsEmployee int ,
FirstName Nvarchar(20),
LastName Nvarchar(20),
Email Nvarchar(50),
PhoneNumber Nvarchar(50)Unique,
Address Nvarchar(50),
CityId int Foreign key (CityId) references City(CityId),
CityName Nvarchar(50),
PostCode int,
UserName NvarChar(50) Unique,
UserPassword NvarChar(50),
Age Date 
);

DELETE FROM Murer.Person ; DBCC CHECKIDENT ('Murer.Person', RESEED, 0);	



Create table Murer.Materials
(

MaterialsId int Primary key Identity,
MaterialsType int, 
Name nvarchar(50),
ItemNumber nvarchar(50),
Price decimal(9,2),
Color nvarchar(50),
Lenght_mm float(10),
Width_mm float(10),
Height_mm float(10),
Weight_kg float(10),
Lamda float(10),
Store nvarchar(50),
AmountPerM2 float(10)
);
DELETE FROM Murer.Materials ; DBCC CHECKIDENT ('Murer.Materials', RESEED, 0);	




Create table Murer.ProjectHouse
(
ProjectHouseId int Primary key Identity,
Name Nvarchar(50),
LenghtOfHouse float,
HouseOverallM2 float,
AmountOfWindowsM2 float,
AmountOfDoorsM2 float,
PersonId int Foreign key (PersonId) references Murer.Person(PersonId)
);

DELETE FROM Murer.ProjectHouse ; DBCC CHECKIDENT ('Murer.ProjectHouse', RESEED, 0);	




Create Table Murer.AmountRegister
(
AmounterRegisterId int primary key identity,
ProjectHouseId int Foreign key (ProjectHouseId) references Murer.ProjectHouse (ProjectHouseId),
BrickAmount float ,
BrickPrice float , 

);

Alter table Murer.AmountRegister
add  HouseHeight Float
select * from murer.AmountRegister

select * from Murer.AmountRegister
select * from Murer.AdditionRegister


alter table Murer.AdditionRegister 
drop column HouseHeight

alter table Murer.Addition 
drop column AmounterRegisterId

drop table Murer.AdditionTest



CREATE table Murer.Addition
(
AdditionId Nvarchar(50) primary key,
AdditionPrice Decimal (10,2)

);



Create table Murer.AdditionRegister 
(
AdditionRegister int primary key Identity,
AmountRegisterId int foreign key (AmountRegisterId) references Murer.AmountRegister (AmounterRegisterId),
AdditionId Nvarchar(50) foreign key (AdditionId) references Murer.Addition (AdditionId)

);




















DELETE FROM Murer.AmountRegister ; DBCC CHECKIDENT ('Murer.AmountRegister', RESEED, 0);




select * from Murer.AmountRegister
select * from Murer.ProjectHouse
select * from Murer.AmountRegister
select * from Murer.Materials

insert into Murer.AmountRegister (ProjectHouseId,BrickAmount,BrickPrice)
Select ProjectHouseId , 23,23
from murer.ProjectHouse
where ProjectHouseId = 11

