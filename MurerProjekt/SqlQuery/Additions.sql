--Oprettelse af tillæg , husk at tilføje de ekstra tillæg i den række da den er afhængig af materialle id . hvis den bliver slettet ved fejl så brug denne række igen . 

---- slet alle 
--DELETE FROM Murer.Addition; DBCC CHECKIDENT ('Murer.Addition', RESEED, 0);	



--vise alle 
select * from Murer.Addition

--updatere 
update Murer.Addition
set Price=120
where AdditionId = 41

-- tilføj tillæg
INSERT INTO Murer.Addition (Name, Price)
VALUES
('Bakkemørtel opmuringstillæg', 3501.00),
('Binder', 12.00),
('Binder Kingspan', 18.00),
('Bokshus tillæg', 3500.00),
('Brændte fuger', 500.00),
('Dobbelt overlægger', 500.00),
('Enkelt overlægger', 208.00),
('Etagehus tillæg', 4500.00),
('Falsisolering', 2500.00),
('Filtsning', 300.00),
('Filtsning pr. m²', 250.00),
('Fladskåret fuge', 250.00),
('Fugning af døre og vinduer pr. meter', 50.00),
('Gavlstillads 2 m', 0.00),
('Gavlstillads 3 m', 10000.00),
('Gavlstillads 4 m', 25000.00),
('Gavlstillads 5 m', 35000.00),
('Gavltillæg', 2300.00),
('Gesims', 120.00),
('Glasuld', 0.00),
('Hamborgfuge', 600.00),
('Hulfuge', 0.00),
('Indadkilet fuge', 250.00),
('Kontakt firma', 0.00),
('Kvaderhjørner', 350.00),
('Murpap', 3500.00),
('Oprydningstillæg', 2500.00),
('Opsætning af Kingspan', 8000.00),
('Opsætning af Kingspan binder', 16.00),
('Parcelhus', 0.00),
('Pudsning af sokkel pr. meter', 150.00),
('Rygfuge', 120.00),
('Skrabefuge', 0.00),
('Søjletillæg', 2500.00),
('Spidsgavl inkl. skæring', 3500.00),
('Stillads 2 m', 0.00),
('Stillads 3 m', 20000.00),
('Stillads 4 m', 40000.00),
('Stillads 5 m', 60000.00),
('Stillads 6 m', 70000.00),
('Sålbænke opmuring pr. meter', 350.00),
('Sålbænk skifer pr. meter', 180.00),
('Tilbagelagt opmuring', 1056.00),
('Tilbageliggende fuge', 150.00),
('Trykket fuge', 120.00),
('Udhængsgavl', 2500.00),
('Vandfaldsfuge', 120.00);