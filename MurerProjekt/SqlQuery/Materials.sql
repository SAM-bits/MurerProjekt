
----slet alle eller nulstille
--DELETE FROM Murer.Materials ; DBCC CHECKIDENT ('Murer.Materials', RESEED, 0);	

--vise alle 
select * from Murer.Materials

-- tilføj materialer . 

insert into Murer.Materials (MaterialsType,Name,ItemNumber,Price,Color,Lenght_mm,Width_mm,Height_mm,Weight_kg,Lamda,Store,AmountPerM2)
values (24,'Murergrus 0.4(Wewers)','5304890',779,'Grå',0,0,0,750,0,'wood-online.dk',0)

--updatere materialer 
update Murer.Materials
set AmountPerM2 = 40, Store = 'www.jemoffix.dk' , ItemNumber = '9357355' , Price = 339, Name='Presenning 500 x 800' , Width_mm=5000,Lenght_mm=8000
where MaterialsId = 12

update Murer.Materials
set AmountPerM2 = 4.4, Store = 'Bygma.dk' , ItemNumber = '096068' , Price = 105 , Name='Dana 600ml' , Width_mm=0,Lenght_mm=0
where MaterialsId = 15

-- slet fra id . 
delete from Murer.Materials
where MaterialsId = 28




-- automatisk indsat ved fejl
--INSERT INTO Murer.Materials
--(
--    MaterialsId,
--    MaterialsType,
--    Name,
--    ItemNumber,
--    Price,
--    Color,
--    Lenght_mm,
--    Width_mm,
--    Height_mm,
--    Weight_kg,
--    Lamda,
--    Store,
--    AmountPerM2
--)
--VALUES
--(1, 0, 'ISOVER Formstykke 32', '130997', 237.00, 'Farven er ikke angivet', 1210, 190, 200, 0, 0.032, 'Bygma', 2.178),
--(2, 0, 'ISOVER Formstykke 32', '130993', 450.00, 'Farven er ikke angivet', 1210, 190, 267, 0, 0.032, 'Bygma', 1.94),
--(3, 0, 'ISOVER Formstykke 34', '131004', 418.00, 'Farven er ikke angivet', 1210, 190, 200, 0, 0.034, 'Bygma', 2.9),
--(4, 0, 'ISOVER Formstykke 34', '131000', 280.00, 'Farven er ikke angivet', 1210, 190, 267, 0, 0.034, 'Bygma', 1.938),
--(5, 6, 'Protex Murfolie Sort 0,35mm', '359684', 711.00, 'Sort', 50000, 500, 0, 0, 0, 'Bygma.dk', 50),
--(6, 6, 'ICOPAL PF Murpap', '074828', 430.00, 'Sort', 15000, 500, 0, 0, 0, 'Bygma.dk', 15),
--(7, 7, 'Grå Studsfugeventil', '54603603727', 24.00, 'Grå', 0, 0, 540, 0, 0, 'www.davidsen.dk', 0.96),
--(8, 7, 'Sort Studsfugeventil', '54601964235', 26.00, 'Sort', 0, 0, 540, 0, 0, 'www.davidsen.dk', 0.96),
--(9, 3, 'Bakkemørtel 6,6 % (alm. miljøer)', '318721', 0.66, 'Farven er ikke angivet', 0, 0, 0, 0, 0, 'Bygma', 0),
--(10, 3, 'Bakkemørtel 5,1 % (udsatte/aggressive miljøer)', '001', 0.59, 'Farven er ikke angivet', 0, 0, 0, 0, 0, 'Bygma', 0),
--(11, 9, 'Vaske brædder', '126216', 40.00, 'Farven er ikke angivet', 0, 0, 0, 0, 0, 'Bygma', 0),
--(12, 10, 'Presenning 500 x 800', '9357355', 339.00, 'Farven er ikke angivet', 8000, 5000, 0, 0, 0, 'www.jemogfix.dk', 40),
--(13, 11, 'Træskruegevind 320mm', 'varer nummer ikke angivet!', 12.00, 'Farven er ikke angivet', 320, 0, 0, 0, 0, 'Butik ikke angivet', 0),
--(14, 8, 'Dana 300ml', '002069', 70.00, 'Sort', 0, 0, 0, 0, 0, 'Bygma.dk', 2.2),
--(15, 8, 'Dana 600ml', '096068', 105.00, 'Sort', 0, 0, 0, 0, 0, 'Bygma.dk', 4.4),
--(16, 1, 'S80 EPS Sundolitt 20mm', '083697', 17.00, 'Farven er ikke angivet', 100, 20, 1200, 0, 0, 'Bygma', 0),
--(17, 1, 'S80 EPS Sundolitt 30mm', '083698', 26.00, 'Farven er ikke angivet', 100, 30, 1200, 0, 0, 'Bygma', 0),
--(18, 1, 'S80 EPS Sundolitt 40mm (udfylder Kravet)', '4520 1667073', 27.00, 'Farven er ikke angivet', 100, 40, 1200, 0, 0, 'Davidsen', 0),
--(19, 5, 'Aalborg basic cement', '9814769', 75.00, 'Farven er ikke angivet', 0, 0, 0, 0, 0, 'jem og fix', 0),
--(20, 12, 'Afdækningsfolie(Dampspærrefolie)', '9035564', 339.00, 'Farven er ikke angivet', 50000, 2000, 0, 0, 0, 'www.jemogfix.dk', 50),
--(21, 14, 'Hobby liste 12x12', '023728', 51.00, 'Farven er ikke angivet', 3000, 0, 0, 0, 0, 'Bygma', 0),
--(22, 2, 'Kooltherm K8 63mm', '687960419', 1361.00, 'Farven er ikke angivet', 1200, 63, 600, 0, 0.2, 'Byggmax.dk', 5.76),
--(23, 2, 'Kooltherm K8 70mm', '687960420', 1163.00, 'Farven er ikke angivet', 1200, 74, 600, 0, 0.18, 'Byggmax.dk', 4.32),
--(24, 2, 'Kooltherm K8 80mm', '687960421', 1286.00, 'Farven er ikke angivet', 1200, 84, 600, 0, 0.15, 'Byggmax.dk', 4.32),
--(25, 2, 'Kooltherm K8 100mm', '687960415', 1281.00, 'Farven er ikke angivet', 1200, 117, 600, 0, 0.13, 'Byggmax.dk', 3.6),
--(26, 2, 'Kooltherm K8 120mm', '687960416', 1219.00, 'Farven er ikke angivet', 1200, 117, 600, 0, 0.13, 'Byggmax.dk', 2.88),
--(29, 15, 'Mursten gul BS facade', '9001438', 8.95, 'Gul', 228, 108, 54, 2.5, 0, 'lavpristrae.dk', 66),
--(30, 15, 'Mursten rød Blødstrøgne', '62005198836', 6.39, 'Rød', 228, 108, 54, 2.5, 0, 'Star.dk', 66),
--(31, 4, 'Ufarvet FunktionsMørtel', '1050', 2.00, 'Grå', 0, 0, 0, 1, 0, 'Ghmørtel.dk', 70),
--(32, 17, 'RIO Sålbænk1210', '68202164592', 170.00, 'Sort', 1210, 150, 0, 0, 0, 'Stark', 0),
--(33, 18, 'RIO Sålbænk1330', '68202164593', 190.00, 'Sort', 1330, 150, 0, 0, 0, 'Stark', 0),
--(34, 19, 'RIO Sålbænk1450', '68202164594', 215.00, 'Sort', 1450, 150, 0, 0, 0, 'Stark', 0),
--(35, 20, 'RIO Sålbænk1550', '68202164595', 235.00, 'Sort', 1550, 150, 0, 0, 0, 'Stark', 0),
--(36, 21, 'RIO Sålbænk1800', '68202164597', 270.00, 'Sort', 1800, 150, 0, 0, 0, 'Stark', 0),
--(37, 22, 'RIO Sålbænk2000', '68202164599', 300.00, 'Sort', 2000, 150, 0, 0, 0, 'Stark', 0),
--(38, 23, 'RIO Sålbænk2200', '68202164600', 331.00, 'Sort', 2200, 150, 0, 0, 0, 'Stark', 0),
--(40, 5, 'Aalborg Portland FUTURECEM', '9080982', 79.75, 'grå', 0, 0, 0, 25, 0, 'jem og fix', 0),
--(41, 4, 'Antracit FunktionsMørtel', '0001GH', 3.50, 'Antracit', 0, 0, 0, 0, 0, 'Gh.dk', 0),
--(42, 16, 'Alfix (Hvid)DuraPuds 710', '9049796', 298.00, 'Hvid', 0, 0, 0, 20, 0, 'Jemoffix.dk', 0),
--(43, 16, 'Alfix (CementGrå)DuraPuds 710', '9033593', 169.00, 'Grå', 0, 0, 0, 20, 0, 'Jemoffix.dk', 0),
--(44, 25, 'Cement Sokkel FutureCement', '9080982', 80.00, 'Grå', 0, 0, 0, 0, 0, 'Jemoffix.dk', 0),
--(45, 24, 'Murergrus 0.4 (Wewers)', '5304890', 779.00, 'Grå', 0, 0, 0, 750, 0, 'wood-online.dk', 0);


--- 