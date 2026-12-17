using MurerProjekt.Enum;
using MurerProjekt.Model;
using MurerProjekt.Repository;
using MurerProjekt.Service;

Console.WriteLine("Hello, World!");
ProjectHouse test = new();
ProjektHouseRepo opretProjekt = new();
MaterialsRepo materialss = new();
Materials materials = new();
MaterialsRepo materialsCreater = new();
AdditionRepo getPrice = new();
ProjectHouseChoicesRepo choices = new();
AmountService service = new(materialsCreater, test, getPrice);
List<Materials> listeBack = new();
ReadAllRepo readAll = new();

Person person1 = new();
PersonRepo person = new PersonRepo();

person1.IsAdmin = 0;
person1.IsEmployee = 1;
person1.FirstName = "Noora ";
person1.LastName = "Madie ";
person1.Email = "Noora@gmail.com";
person1.PhoneNumber = "+52177699";
person1.Address = "Majengen 12";
person1.CityName = "Solrød Strand";
person1.PostCode = 2680;
person1.DateOfBirth = new DateOnly(2019, 10, 22);
person1.UserName = "NooraMadie";
person1.UserPassword = "ASDASDASDa@1";
person1.UserPasswordConfirm = "ASDASDASDa@1";

Console.WriteLine(person1);
//Console.WriteLine(testPerson);

//readAll.ReadPickMaterials(1);

//double total = 0;
//foreach (ProjectMaterialsPicked item in readAll.ReadPickMaterials(1))
//{
//    total += item.PriceAmount + item.PriceAmountKg;
//}

//Console.WriteLine(total);
//double kvaderTotal = 0;
//double kvaderPrice = 0;

//kvaderTotal = Math.Round((2.5 * 1000 * 4) / 333);
//kvaderPrice = kvaderTotal * 350;

//Console.WriteLine(kvaderTotal);
//Console.WriteLine(kvaderPrice);

//double total = 0;
//double byDoorM2 = 15;
//double byWindowM2 = 16;

//total = (byDoorM2 + byWindowM2) / 50;

//Console.WriteLine("antal ruller " + Math.Round(total));

//double amount = service.AmountOfMurpap(opretProjekt.Read(7, 1), 6);
//double price = service.GetPriceOfMurpap(6, amount);

//double price = 0;
//double amount = 0;

//(amount, price) = service.GetAmountOfGlasIsolering(opretProjekt.Read(7, 1), 1);

//Console.WriteLine(price);
//Console.WriteLine(amount);

//materialsCreater.ReadAutoPlacedMaterials(17, 23, 1);
//foreach (Materials item in materialsCreater.ReadAutoPlacedMaterials(17, 23, 1))
//{
//    Console.WriteLine(item);
//}
//Console.WriteLine(service.SkiferPriceMaterials(opretProjekt.Read(7, 57)));

//Console.WriteLine(choices.ReadChoicesById(7, 15));

//materialss.ReadMaterialsByProject(opretProjekt.Read(7, 57));

//foreach (Materials item in materialss.ReadMaterialsByProject(opretProjekt.Read(7, 57)))
//{
//    Console.WriteLine(item);
//}
//materialss.ReadItemNumber("68202164592");

//foreach (Materials item in materialss.ReadItemNumber("68202164592"))
//{
//    Console.WriteLine(item);
//}

//AmountService GetPriceORAmount = new(materialsCreater, test, getPrice);

//Console.WriteLine(GetPriceORAmount.SkiferPriceMaterials(opretProjekt.Read(7, 56)));

//string stillads = "";
//double hojde = 7;
//decimal price = 0;
//if (hojde >= 3 && hojde < 4)
//{
//    stillads = "Stillads3m";
//}
//if (hojde >= 4 && hojde < 5)
//{
//    stillads = "Stillads4m";
//}
//if (hojde >= 5 && hojde < 6)
//{
//    stillads = "Stillads5m";
//}
//if (hojde >= 6 && hojde < 7)
//{
//    stillads = "Stillads6m";
//}
//if (hojde >= 7)
//{
//    stillads = "KontaktFirma";
//}
//price = getPrice.ReadByAdditionIdPriceOnly(stillads);

//Console.WriteLine(price);
//Console.WriteLine(stillads);

//materialsCreater.ReadType(15);

//foreach (Materials item in materialsCreater.ReadItemNumber("9001438"))
//{
//    Console.WriteLine(item);
//}

//materialss.ReadType(15);

//foreach (Materials item in materialss.ReadType(15))
//{
//    Console.WriteLine(item.Name);
//}

//AmountService amount = new();
//double result = amount.AmountOfBrickByM2(opretProjekt.Read(1, 1));

//Console.WriteLine(result);

//Person person = new();
//person.IsAdmin = 2007;
//person.IsEmployee = 0;
//person.FirstName = "Razor";
//person.LastName = "Madie";
//person.Email = "hamza@gmail.com";
//person.PhoneNumber = "+25252525";
//person.Address = "Majengen 12";
//person.CityName = "Solrød Strand";
//person.PostCode = 2680;
//person.DateOfBirth = new DateOnly(2018, 07, 15);
//person.UserName = "HamzaMadie";
//person.UserPassword = "asd1asd!S";
//person.UserPasswordConfirm = "asd1asd!S";
//Console.WriteLine(person);

//Person person1 = new();
//person1.IsAdmin = 0;
//person1.IsEmployee = 1;
//person1.FirstName = "Noora";
//person1.LastName = "Madie";
//person1.Email = "Noora@gmail.com";
//person1.PhoneNumber = "+52177699";
//person1.Address = "Majengen 12";
//person1.CityName = "Solrød Strand";
//person1.PostCode = 2680;
//person1.DateOfBirth = new DateOnly(2019, 10, 22);
//person1.UserName = "NooraMadie";
//person1.UserPassword = "asd1asd!S";
//person1.UserPasswordConfirm = "asd1asd!S";

//Console.WriteLine(materials);

//List<Materials> items = materialsCreater.ReadByName("2333264");

//foreach (var item in items)
//{
//    Console.WriteLine(item);
//}

////creater.CreatePerson(person);
//creater.CreatePerson(person1);

//user.Read(0,"Saif");

//foreach (Person person in user.Read(0, "Saif"))
//{
//    Console.WriteLine(person);
//}

//List<Person> persons = adminRepo.Read("noora");

//foreach (Person item in persons)
//{
//    Console.WriteLine(item);
//}

//ProjektHouseRepo repo = new();
//ProjectHouse test = new();

//test.Name = "HamzasHus";
//test.AmountOfDoorsM2 = 5;
//test.AmountOfWindowsM2 = 7;
//test.LenghtOfHouse = 95;
//test.HouseOverAllM2 = 145;

////opretProjekt.CreateProjekt(test, 1);
//AmountService testresult = new();

//repo.Update(test, 1, 3);

//repo.Read(1, 1);

//foreach (var item in repo.ReadList(1))
//{
//    Console.WriteLine(item);
//}

//Console.WriteLine(testresult.AmountOfBrickByM2(repo.Read(1, 2)));

// ISOVER 32 - 200mm
//Materials isover32x200 = new();
//isover32x200.MaterialType = MaterialsType.HulmurIsolering;
//isover32x200.Name = "ISOVER Formstykke 32";
//isover32x200.ItemNumber = "130997";
//isover32x200.Length_mm = 1210;
//isover32x200.Width_mm = 190;
//isover32x200.Height_mm = 200;
//isover32x200.Lambda = 0.032;
//isover32x200.Price = 237;
//isover32x200.Color = "";
//isover32x200.Store = "Bygma";
//isover32x200.AmountPerM2 = 2.178;
//isover32x200.Weight_KG = 0;

//// ISOVER 32 - 267mm
//Materials isover32x267 = new();
//isover32x267.MaterialType = MaterialsType.HulmurIsolering;
//isover32x267.Name = "ISOVER Formstykke 32";
//isover32x267.ItemNumber = "130993";
//isover32x267.Length_mm = 1210;
//isover32x267.Width_mm = 190;
//isover32x267.Height_mm = 267;
//isover32x267.Lambda = 0.032;
//isover32x267.Price = 450;
//isover32x267.Color = "";
//isover32x267.Store = "Bygma";
//isover32x267.AmountPerM2 = 0;
//isover32x267.Weight_KG = 0;

//// ISOVER 34 - 200mm
//Materials isover34x200 = new();
//isover34x200.MaterialType = MaterialsType.HulmurIsolering;
//isover34x200.Name = "ISOVER Formstykke 34";
//isover34x200.ItemNumber = "131004";
//isover34x200.Length_mm = 1210;
//isover34x200.Width_mm = 190;
//isover34x200.Height_mm = 200;
//isover34x200.Lambda = 0.034;
//isover34x200.Price = 418;
//isover34x200.Color = "";
//isover34x200.Store = "Bygma";
//isover34x200.AmountPerM2 = 2.9;
//isover34x200.Weight_KG = 0;

//// ISOVER 34 - 267mm
//Materials isover34x267 = new();
//isover34x267.MaterialType = MaterialsType.HulmurIsolering;
//isover34x267.Name = "ISOVER Formstykke 34";
//isover34x267.ItemNumber = "131000";
//isover34x267.Length_mm = 1210;
//isover34x267.Width_mm = 190;
//isover34x267.Height_mm = 267;
//isover34x267.Lambda = 0.034;
//isover34x267.Price = 280;
//isover34x267.Color = "";
//isover34x267.Store = "Bygma";
//isover34x267.AmountPerM2 = 1.938;
//isover34x267.Weight_KG = 0;

//// MURERFOLIE
//Materials murerFolie50 = new();
//murerFolie50.MaterialType = MaterialsType.MurerFolieType;
//murerFolie50.Name = "Murfolie";
//murerFolie50.ItemNumber = "114239";
//murerFolie50.Length_mm = 5000;
//murerFolie50.Width_mm = 500;
//murerFolie50.Height_mm = 0;
//murerFolie50.Lambda = 0;
//murerFolie50.Price = 440;
//murerFolie50.Color = "Sort";
//murerFolie50.Store = "Bygma";
//murerFolie50.AmountPerM2 = 0;
//murerFolie50.Weight_KG = 0;

//// MURERPAP
//Materials murerPap15 = new();
//murerPap15.MaterialType = MaterialsType.MurerPapType;
//murerPap15.Name = "Murfolie";
//murerPap15.ItemNumber = "114239";
//murerPap15.Length_mm = 5000;
//murerPap15.Width_mm = 500;
//murerPap15.Height_mm = 0;
//murerPap15.Lambda = 0;
//murerPap15.Price = 440;
//murerPap15.Color = "Sort";
//murerPap15.Store = "Bygma";
//murerPap15.AmountPerM2 = 0;
//murerPap15.Weight_KG = 0;

//// STUDSFUGEVENTIL GRÅ
//Materials studsventilgraa = new();
//studsventilgraa.MaterialType = MaterialsType.StudsventilType;
//studsventilgraa.Name = "DUKA Studsfugeventil 90 Grå";
//studsventilgraa.ItemNumber = "008899";
//studsventilgraa.Length_mm = 12;
//studsventilgraa.Width_mm = 111;
//studsventilgraa.Height_mm = 540;
//studsventilgraa.Lambda = 0;
//studsventilgraa.Price = 18;
//studsventilgraa.Color = "Grå";
//studsventilgraa.Store = "Bygma";
//studsventilgraa.AmountPerM2 = 0;
//studsventilgraa.Weight_KG = 0;

//// STUDSFUGEVENTIL SORT
//Materials studsventilSort = new();
//studsventilSort.MaterialType = MaterialsType.StudsventilType;
//studsventilSort.Name = "DUKA Studsfugeventil 90";
//studsventilSort.ItemNumber = "";
//studsventilSort.Length_mm = 12;
//studsventilSort.Width_mm = 111;
//studsventilSort.Height_mm = 540;
//studsventilSort.Lambda = 0;
//studsventilSort.Price = 18;
//studsventilSort.Color = "Sort";
//studsventilSort.Store = "";
//studsventilSort.AmountPerM2 = 0;
//studsventilSort.Weight_KG = 0;

//// BAKKEMØRTEL 6,6%
//Materials mortel66 = new();
//mortel66.MaterialType = MaterialsType.MortelType;
//mortel66.Name = "Bakkemørtel 6,6 % (alm. miljøer)";
//mortel66.ItemNumber = "";
//mortel66.Length_mm = 0;
//mortel66.Width_mm = 0;
//mortel66.Height_mm = 0;
//mortel66.Lambda = 0;
//mortel66.Price = 0.81M;
//mortel66.Color = "";
//mortel66.Store = "Bygma";
//mortel66.AmountPerM2 = 0;
//mortel66.Weight_KG = 0;

//// BAKKEMØRTEL 5,1%
//Materials mortel51 = new();
//mortel51.MaterialType = MaterialsType.MortelType;
//mortel51.Name = "Bakkemørtel 5,1 % (udsatte/aggressive miljøer)";
//mortel51.ItemNumber = "";
//mortel51.Length_mm = 0;
//mortel51.Width_mm = 0;
//mortel51.Height_mm = 0;
//mortel51.Lambda = 0;
//mortel51.Price = 0.81M;
//mortel51.Color = "";
//mortel51.Store = "Bygma";
//mortel51.AmountPerM2 = 0;
//mortel51.Weight_KG = 0;

//// VASKEBRÆDDER
//Materials vaskeBreadder = new();
//vaskeBreadder.MaterialType = MaterialsType.OpmuringsVearktojSlid;
//vaskeBreadder.Name = "vaske brædder";
//vaskeBreadder.ItemNumber = "126216";
//vaskeBreadder.Length_mm = 0;
//vaskeBreadder.Width_mm = 0;
//vaskeBreadder.Height_mm = 0;
//vaskeBreadder.Lambda = 0;
//vaskeBreadder.Price = 40;
//vaskeBreadder.Color = "";
//vaskeBreadder.Store = "Bygma";
//vaskeBreadder.AmountPerM2 = 0;
//vaskeBreadder.Weight_KG = 0;

//// PRESENNING
//Materials presseninger = new();
//presseninger.MaterialType = MaterialsType.Pressninger;
//presseninger.Name = "Presenning";
//presseninger.ItemNumber = "9357355";
//presseninger.Length_mm = 5000;
//presseninger.Width_mm = 8000;
//presseninger.Height_mm = 0;
//presseninger.Lambda = 0;
//presseninger.Price = 95;
//presseninger.Color = "";
//presseninger.Store = "jem og fix";
//presseninger.AmountPerM2 = 0;
//presseninger.Weight_KG = 0;

//// TRÆSKRUEGEVIND 320MM
//Materials binder320 = new();
//binder320.MaterialType = MaterialsType.BinderType;
//binder320.Name = "Træskruegevind 320mm";
//binder320.ItemNumber = "";
//binder320.Length_mm = 320;
//binder320.Width_mm = 0;
//binder320.Height_mm = 0;
//binder320.Lambda = 0;
//binder320.Price = 12;
//binder320.Color = "";
//binder320.Store = "";
//binder320.AmountPerM2 = 0;
//binder320.Weight_KG = 0;

//// DANA TAGTÆT 300ML
//Materials tjer300 = new();
//tjer300.MaterialType = MaterialsType.TjearType;
//tjer300.Name = "Dana Tagtæt Sort";
//tjer300.ItemNumber = "002069";
//tjer300.Length_mm = 0;
//tjer300.Width_mm = 0;
//tjer300.Height_mm = 0;
//tjer300.Lambda = 0;
//tjer300.Price = 80;
//tjer300.Color = "Sort";
//tjer300.Store = "Bygma";
//tjer300.AmountPerM2 = 0;
//tjer300.Weight_KG = 0;

//// DANA TAGTÆT 600ML
//Materials tjer600 = new();
//tjer600.MaterialType = MaterialsType.TjearType;
//tjer600.Name = "Dana Tagtæt Sort";
//tjer600.ItemNumber = "096068";
//tjer600.Length_mm = 0;
//tjer600.Width_mm = 0;
//tjer600.Height_mm = 0;
//tjer600.Lambda = 0;
//tjer600.Price = 121;
//tjer600.Color = "Sort";
//tjer600.Store = "Bygma";
//tjer600.AmountPerM2 = 0;
//tjer600.Weight_KG = 0;

//// SUNDOLITT 20MM
//Materials Sundolitt20 = new();
//Sundolitt20.MaterialType = MaterialsType.Falsisolering;
//Sundolitt20.Name = "S80 EPS Sundolitt 20mm";
//Sundolitt20.ItemNumber = "083697";
//Sundolitt20.Length_mm = 100;
//Sundolitt20.Width_mm = 20;
//Sundolitt20.Height_mm = 1200;
//Sundolitt20.Lambda = 0;
//Sundolitt20.Price = 17;
//Sundolitt20.Color = "";
//Sundolitt20.Store = "Bygma";
//Sundolitt20.AmountPerM2 = 0;
//Sundolitt20.Weight_KG = 0;

//// SUNDOLITT 30MM
//Materials Sundolitt30 = new();
//Sundolitt30.MaterialType = MaterialsType.Falsisolering;
//Sundolitt30.Name = "S80 EPS Sundolitt 30mm";
//Sundolitt30.ItemNumber = "083698";
//Sundolitt30.Length_mm = 100;
//Sundolitt30.Width_mm = 30;
//Sundolitt30.Height_mm = 1200;
//Sundolitt30.Lambda = 0;
//Sundolitt30.Price = 26;
//Sundolitt30.Color = "";
//Sundolitt30.Store = "Bygma";
//Sundolitt30.AmountPerM2 = 0;
//Sundolitt30.Weight_KG = 0;

//// SUNDOLITT 40MM
//Materials Sundolitt40 = new();
//Sundolitt40.MaterialType = MaterialsType.Falsisolering;
//Sundolitt40.Name = "S80 EPS Sundolitt 40mm (udfylder Kravet)";
//Sundolitt40.ItemNumber = "4520 1667073";
//Sundolitt40.Length_mm = 100;
//Sundolitt40.Width_mm = 40;
//Sundolitt40.Height_mm = 1200;
//Sundolitt40.Lambda = 0;
//Sundolitt40.Price = 27;
//Sundolitt40.Color = "";
//Sundolitt40.Store = "Davidsen";
//Sundolitt40.AmountPerM2 = 0;
//Sundolitt40.Weight_KG = 0;

//// AALBORG BASIC CEMENT
//Materials cementBasis = new();
//cementBasis.MaterialType = MaterialsType.CementType;
//cementBasis.Name = "Aalborg basic cement";
//cementBasis.ItemNumber = "9814769";
//cementBasis.Length_mm = 0;
//cementBasis.Width_mm = 0;
//cementBasis.Height_mm = 0;
//cementBasis.Lambda = 0;
//cementBasis.Price = 75;
//cementBasis.Color = "";
//cementBasis.Store = "jem og fix";
//cementBasis.AmountPerM2 = 0;
//cementBasis.Weight_KG = 0;

//// DAMPSPÆRREFOLIE
//Materials afdeakningsPlastic = new();
//afdeakningsPlastic.MaterialType = MaterialsType.AfdeakningsPlastikType;
//afdeakningsPlastic.Name = "Dampspærrefolie 0.15mm";
//afdeakningsPlastic.ItemNumber = "9035563";
//afdeakningsPlastic.Length_mm = 2500;
//afdeakningsPlastic.Width_mm = 400;
//afdeakningsPlastic.Height_mm = 0;
//afdeakningsPlastic.Lambda = 0;
//afdeakningsPlastic.Price = 269;
//afdeakningsPlastic.Color = "";
//afdeakningsPlastic.Store = "jem og fix";
//afdeakningsPlastic.AmountPerM2 = 0;
//afdeakningsPlastic.Weight_KG = 0;

//// HOBBYLISTE
//Materials hobbyListe = new();
//hobbyListe.MaterialType = MaterialsType.HobbyListerOgLægter;
//hobbyListe.Name = "Hobby liste 12x12";
//hobbyListe.ItemNumber = "023728";
//hobbyListe.Length_mm = 3000;
//hobbyListe.Width_mm = 0;
//hobbyListe.Height_mm = 0;
//hobbyListe.Lambda = 0;
//hobbyListe.Price = 51;
//hobbyListe.Color = "";
//hobbyListe.Store = "Bygma";
//hobbyListe.AmountPerM2 = 0;
//hobbyListe.Weight_KG = 0;

//// KINGSPAN K8 - 63MM
//Materials kingSpank8_63 = new();
//kingSpank8_63.MaterialType = MaterialsType.KingspanIsolering;
//kingSpank8_63.Name = "Kooltherm® K8 63mm";
//kingSpank8_63.ItemNumber = "2349483";
//kingSpank8_63.Length_mm = 1200;
//kingSpank8_63.Width_mm = 63;
//kingSpank8_63.Height_mm = 600;
//kingSpank8_63.Lambda = 0.20;
//kingSpank8_63.Price = 1200;
//kingSpank8_63.Color = "";
//kingSpank8_63.Store = "www.kingspan.dk";
//kingSpank8_63.AmountPerM2 = 5.76;
//kingSpank8_63.Weight_KG = 0;

//// KINGSPAN K8 - 74MM
//Materials kingSpank8_74 = new();
//kingSpank8_74.MaterialType = MaterialsType.KingspanIsolering;
//kingSpank8_74.Name = "Kooltherm® K8 74mm";
//kingSpank8_74.ItemNumber = "2349484";
//kingSpank8_74.Length_mm = 1200;
//kingSpank8_74.Width_mm = 74;
//kingSpank8_74.Height_mm = 600;
//kingSpank8_74.Lambda = 0.18;
//kingSpank8_74.Price = 1500;
//kingSpank8_74.Color = "";
//kingSpank8_74.Store = "www.kingspan.dk";
//kingSpank8_74.AmountPerM2 = 5.76;
//kingSpank8_74.Weight_KG = 0;

//// KINGSPAN K8 - 95MM
//Materials kingSpank8_95 = new();
//kingSpank8_95.MaterialType = MaterialsType.KingspanIsolering;
//kingSpank8_95.Name = "Kooltherm® K8 95mm";
//kingSpank8_95.ItemNumber = "2349486";
//kingSpank8_95.Length_mm = 1200;
//kingSpank8_95.Width_mm = 84;
//kingSpank8_95.Height_mm = 600;
//kingSpank8_95.Lambda = 0.15;
//kingSpank8_95.Price = 1700;
//kingSpank8_95.Color = "";
//kingSpank8_95.Store = "www.kingspan.dk";
//kingSpank8_95.AmountPerM2 = 3.60;
//kingSpank8_95.Weight_KG = 0;

//// KINGSPAN K8 - 105MM
//Materials kingSpank8_105 = new();
//kingSpank8_105.MaterialType = MaterialsType.KingspanIsolering;
//kingSpank8_105.Name = "Kooltherm® K8 105mm";
//kingSpank8_105.ItemNumber = "2349487";
//kingSpank8_105.Length_mm = 1200;
//kingSpank8_105.Width_mm = 117;
//kingSpank8_105.Height_mm = 600;
//kingSpank8_105.Lambda = 0.13;
//kingSpank8_105.Price = 1900;
//kingSpank8_105.Color = "";
//kingSpank8_105.Store = "www.kingspan.dk";
//kingSpank8_105.AmountPerM2 = 2.88;
//kingSpank8_105.Weight_KG = 0;

//// KINGSPAN K8 - 117MM
//Materials kingSpank8_117 = new();
//kingSpank8_117.MaterialType = MaterialsType.KingspanIsolering;
//kingSpank8_117.Name = "Kooltherm® K8 117mm";
//kingSpank8_117.ItemNumber = "2349488";
//kingSpank8_117.Length_mm = 1200;
//kingSpank8_117.Width_mm = 117;
//kingSpank8_117.Height_mm = 600;
//kingSpank8_117.Lambda = 0.13;
//kingSpank8_117.Price = 2000;
//kingSpank8_117.Color = "";
//kingSpank8_117.Store = "www.kingspan.dk";
//kingSpank8_117.AmountPerM2 = 2.88;
//kingSpank8_117.Weight_KG = 0;

//// KINGSPAN K8 - 126MM
//Materials kingSpank8_126 = new();
//kingSpank8_126.MaterialType = MaterialsType.KingspanIsolering;
//kingSpank8_126.Name = "Kooltherm® K8 126mm";
//kingSpank8_126.ItemNumber = "2349489";
//kingSpank8_126.Length_mm = 1200;
//kingSpank8_126.Width_mm = 126;
//kingSpank8_126.Height_mm = 600;
//kingSpank8_126.Lambda = 0.12;
//kingSpank8_126.Price = 2200;
//kingSpank8_126.Color = "";
//kingSpank8_126.Store = "www.kingspan.dk";
//kingSpank8_126.AmountPerM2 = 2.88;
//kingSpank8_126.Weight_KG = 0;

//// KINGSPAN K8 - 147MM
//Materials kingSpank8_147 = new();
//kingSpank8_147.MaterialType = MaterialsType.KingspanIsolering;
//kingSpank8_147.Name = "Kooltherm® K8 147mm";
//kingSpank8_147.ItemNumber = "2349490";
//kingSpank8_147.Length_mm = 1200;
//kingSpank8_147.Width_mm = 126;
//kingSpank8_147.Height_mm = 600;
//kingSpank8_147.Lambda = 0.11;
//kingSpank8_147.Price = 2500;
//kingSpank8_147.Color = "";
//kingSpank8_147.Store = "www.kingspan.dk";
//kingSpank8_147.AmountPerM2 = 2.88;
//kingSpank8_147.Weight_KG = 0;

//Materials MurstenGul = new();
//MurstenGul.MaterialType = MaterialsType.Mursten;
//MurstenGul.Name = "Mursten gul BS facade";
//MurstenGul.ItemNumber = "9001438";
//MurstenGul.Length_mm = 228;
//MurstenGul.Width_mm = 108;
//MurstenGul.Height_mm = 54;
//MurstenGul.Lambda = 0;
//MurstenGul.Price = 8.95M;
//MurstenGul.Color = "Gul";
//MurstenGul.Store = "lavpristrae.dk";
//MurstenGul.AmountPerM2 = 66;
//MurstenGul.Weight_KG = 2.5;

//Materials MurstenRed = new();
//MurstenRed.MaterialType = MaterialsType.Mursten;
//MurstenRed.Name = "Mursten gul BS facade";
//MurstenRed.ItemNumber = "62005198836";
//MurstenRed.Length_mm = 228;
//MurstenRed.Width_mm = 108;
//MurstenRed.Height_mm = 54;
//MurstenRed.Lambda = 0;
//MurstenRed.Price = 6.39M;
//MurstenRed.Color = "Rød";
//MurstenRed.Store = "Star.dk";
//MurstenRed.AmountPerM2 = 66;
//MurstenRed.Weight_KG = 2.5;

//materialsCreater.CreateMaterials(MurstenRed);
//materialsCreater.CreateMaterials(isover32x267);
//materialsCreater.CreateMaterials(isover34x200);
//materialsCreater.CreateMaterials(isover34x267);

//materialsCreater.CreateMaterials(murerFolie50);
//materialsCreater.CreateMaterials(murerPap15);

//materialsCreater.CreateMaterials(studsventilgraa);
//materialsCreater.CreateMaterials(studsventilSort);

//materialsCreater.CreateMaterials(mortel66);
//materialsCreater.CreateMaterials(mortel51);

//materialsCreater.CreateMaterials(vaskeBreadder);
//materialsCreater.CreateMaterials(presseninger);
//materialsCreater.CreateMaterials(binder320);

//materialsCreater.CreateMaterials(tjer300);
//materialsCreater.CreateMaterials(tjer600);

//materialsCreater.CreateMaterials(Sundolitt20);
//materialsCreater.CreateMaterials(Sundolitt30);
//materialsCreater.CreateMaterials(Sundolitt40);

//materialsCreater.CreateMaterials(cementBasis);
//materialsCreater.CreateMaterials(afdeakningsPlastic);
//materialsCreater.CreateMaterials(hobbyListe);

//materialsCreater.CreateMaterials(kingSpank8_63);
//materialsCreater.CreateMaterials(kingSpank8_74);
//materialsCreater.CreateMaterials(kingSpank8_95);
//materialsCreater.CreateMaterials(kingSpank8_105);
//materialsCreater.CreateMaterials(kingSpank8_117);
//materialsCreater.CreateMaterials(kingSpank8_126);
//materialsCreater.CreateMaterials(kingSpank8_147);