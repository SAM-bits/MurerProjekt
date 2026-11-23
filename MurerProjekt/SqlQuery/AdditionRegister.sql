-- slet alle 
DELETE FROM Murer.AdditionRegister; DBCC CHECKIDENT ('Murer.AdditionRegister', RESEED, 0);	

--vise alle 
select * from Murer.AdditionRegister



-- tilføje tillæg til amounterRegister 

insert into Murer.AmountAddition(AmountRegisterId,AdditionId)
values (1,'BoksHus')
insert into Murer.AmountAddition(AmountRegisterId,AdditionId)
values (1,'Stillads')


--tilføj tillæg : 

INSERT INTO Murer.Addition (AdditionId, AdditionPrice)
VALUES
-- Hus tillæg
('ParcelHus', 0),
('BoksHustillaeg', 3500),
('EtageHusTillaeg', 4500),

-- Overlæggere
('DobbelOverlaegger', 500),
('EnkeltOverlaegger', 208),

-- Sålbænke
('SaalbaenkSkiferPrMeter', 120),
('SaalbaenkOpmuringPrMeter', 272),

-- Opsætninger
('FalsIsolering', 2500),
('OprydningTillaeg', 2500),

-- Opmurings mørtel muligheder
('BakkeMortelOpmuringTillaeg', 3500),

-- Opmurings tillæg
('GavlTillaeg', 2300),
('SojleTillaeg', 2500),
('Gesims', 120),
('Filtsning', 300),
('KvaderHjorner', 350),
('TilbagelagtOpmuring', 1056),

-- Fugetyper
('BraendteFuge', 500),
('FladskaarenFuge', 250),
('HamborgFuge', 600),
('Hulfuge', 0),
('IndadkeletFuge', 250),
('RygFuge', 120),
('SkrabeFuge', 0),
('TilbageliggendeFuge', 150),
('TrykketFuge', 120),
('VandfaldsFuge', 120),

-- Ekstra arbejde
('Binder', 12),
('BinderKingspan', 18),

-- Puds arbejde
('PudsningSokkelPrMeter', 150),

-- Kingspan
('OpSaetningAfKingspan', 8000),
('OpSaetningAfKingspanBinder', 16),

-- Isolering glasuld
('Glasuld', 0);

--StilladsTillæg
INSERT INTO Murer.Addition (AdditionId, AdditionPrice)
VALUES
('Gavlstillads2m',0);



INSERT INTO Murer.Addition (AdditionId, AdditionPrice)
VALUES