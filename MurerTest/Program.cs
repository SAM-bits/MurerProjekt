using MurerProjekt.Interface;
using MurerProjekt.Model;
using MurerProjekt.Repository;
using MurerProjekt.Service;

Console.WriteLine("Hello, World!");

CreaterRepo creater = new();
UserRepo user = new();
EmployeeRepo employee = new();
AdminRepo adminRepo = new();
Materials materials = new();
MaterialsRepo materialsCreater = new();
//Person person = new();
//person.IsAdmin = 0;
//person.IsEmployee = 0;
//person.FirstName = "Hamza";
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

//materials.MaterialType = MurerProjekt.Enum.MaterialsType.Falsisolering;
//materials.Name = "IsoOverNew";
//materials.ItemNumber = "34234234";
//materials.Price = 295;
//materials.Color = "Black";
//materials.Length_mm = 2000;
//materials.Width_mm = 1500;
//materials.Height_mm = 190;
//materials.Weight_KG = 4;
//materials.Lambda = 0.3;
//materials.Store = "bygma";
//materials.AmountPerM2 = 1.9;

//materialsCreater.CreateMaterials(materials);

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

Amount test = new();

test.AmountOfDoorsM2 = 4.2;
test.AmountOfWindowsM2 = 4.2;
test.LenghtOfHouse = 13;
test.HouseOverAllM2 = 151;

AmountService testresult = new();

testresult.GetAmountOfFalsIsoleringByDoorM2(test);

Console.WriteLine(testresult.GetAmountOfAfdaekningPlastByM2(test));