Create table Murer.Person 
(
PersonId int Primary key Identity,
IsSupervisor int ,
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