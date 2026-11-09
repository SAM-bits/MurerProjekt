using MurerProjekt.Interface;
using MurerProjekt.Model;
using MurerProjekt.Repository;

Console.WriteLine("Hello, World!");

//Person person = new();

//person.IsSupervisor = 2007;
//person.FirstName = "saif";
//person.LastName = "Madie";
//person.Email = "123@.";
//person.PhoneNumber = "+25252525";
//person.Address = "Majengen 12";
//person.CityName = "Solrød Strand";
//person.PostCode = 2680;
//person.DateOfBirth = new DateOnly(1990, 12, 14);
//person.UserName = "SaifMadie";
//person.UserPassword = "asd1asd!S";
//person.UserPasswordConfirm = "asd1asd!S";
//Console.WriteLine(person);

PersonRepo user = new();
////user.Create(person);

//user.Read(0,"Saif");

//foreach (Person person in user.Read(0, "Saif"))
//{
//    Console.WriteLine(person);
//}


List<Person> persons = user.Read("saif");

foreach (Person person in persons)
{
    Console.WriteLine(person);
}
