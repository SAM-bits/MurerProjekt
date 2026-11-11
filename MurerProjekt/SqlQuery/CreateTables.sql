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
Lamda float(10) default 0,
Store nvarchar(50),
AmountPerM2 float(10)
);


select MaterialsType,Name,ItemNumber,Price,Color,Lenght_mm,Width_mm,Height_mm,Weight_kg,Lamda,Store,AmountPerM2 from Murer.Materials


drop table Murer.Materials
drop table Murer.MaterialsType










