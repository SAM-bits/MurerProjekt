using Microsoft.Data.SqlClient;
using MurerProjekt.Interface;
using MurerProjekt.Model;
using System.ComponentModel.Design;
using System.Xml.Linq;

namespace MurerProjekt.Repository
{
    public class PersonRepo : IPersonRepo
    {
        public void Create(Person person)
        {
            DBConnector.ConnectToDB();

            string sqlComm = @"Insert Into Murer.Person(IsSupervisor,FirstName,LastName,Email,PhoneNumber,Address,CityId,UserName,UserPassword,Age)
                                Values (@IsSupervisor,@FirstName,@LastName,@Email,@PhoneNumber,@Adress,(select CityId from City where City.CityName like @CityName and City.PostCode =@PostCode ),
                                @UserName,@UserPassword,@Age)";

            SqlCommand cmd = new(sqlComm, DBConnector.sqlConnection);

            cmd.Parameters.AddWithValue(@"IsSupervisor", person.IsSupervisor);
            cmd.Parameters.AddWithValue(@"FirstName", person.FirstName);
            cmd.Parameters.AddWithValue(@"LastName", person.LastName);
            cmd.Parameters.AddWithValue(@"Email", person.Email);
            cmd.Parameters.AddWithValue(@"PhoneNumber", person.PhoneNumber);
            cmd.Parameters.AddWithValue(@"Adress", person.Address);
            cmd.Parameters.AddWithValue(@"CityName", person.CityName);
            cmd.Parameters.AddWithValue(@"PostCode", person.PostCode);
            cmd.Parameters.AddWithValue(@"Age", person.DateOfBirth);
            cmd.Parameters.AddWithValue(@"UserName", person.UserName);
            cmd.Parameters.AddWithValue(@"UserPassword", person.UserPassword);

            if (cmd.ExecuteNonQuery() > 0)
            {
                Console.WriteLine("Bruger er oprettet !");
            }

            DBConnector.DisconnectToDB();
        }

        //public List<Person> Read(int? id = 0, string? name = "null", string? phoneNumber = "null")
        //{
        //    DBConnector.ConnectToDB();

        //    string sqlComm = @"select IsSupervisor,FirstName,LastName,Email,PhoneNumber,Address,City.CityName,City.PostCode,UserName,UserPassword,Sum(DateDiff(MONTH,Age,GETDATE()))/12 as ActuelAge from Murer.Person
        //                        inner join City on Murer.Person.CityId=City.CityId
        //                        where Personid = @Id or FirstName=@FirstName or PhoneNumber= @PhoneNumber
        //                        group by IsSupervisor,FirstName,LastName,Email,PhoneNumber,Address,City.CityName,City.PostCode,UserName,UserPassword;";

        //    SqlCommand cmd = new(sqlComm, DBConnector.sqlConnection);

        //    cmd.Parameters.AddWithValue(@"Id", id);

        //    cmd.Parameters.AddWithValue(@"FirstName", name);

        //    cmd.Parameters.AddWithValue(@"PhoneNumber", phoneNumber);

        //    Console.WriteLine($"Methode id: {id}");
        //    Console.WriteLine($"Methode navn:  {name}");
        //    Console.WriteLine($"Methode mobil : {phoneNumber}");

        //    SqlDataReader reader = cmd.ExecuteReader();

        //    List<Person> personList = new();

        //    while (reader.Read())
        //    {
        //        Person person = new();
        //        person.IsSupervisor = reader.GetInt32(0);
        //        person.FirstName = reader.GetString(1);
        //        person.LastName = reader.GetString(2);
        //        person.Email = reader.GetString(3);
        //        person.PhoneNumber = reader.GetString(4);
        //        person.Address = reader.GetString(5);
        //        person.CityName = reader.GetString(6);
        //        person.PostCode = reader.GetInt32(7);
        //        person.UserName = reader.GetString(8);
        //        person.UserPassword = reader.GetString(9);
        //        person.Age = reader.GetInt32(10);

        //        personList.Add(person);

        //        Console.WriteLine(reader.GetInt32(0));
        //    }

        //    reader.Close();
        //    DBConnector.DisconnectToDB();

        //    return personList;
        //}
        public List<Person> Read(string search)
        {
            DBConnector.ConnectToDB();

            string sqlComm = @"select IsSupervisor,FirstName,LastName,Email,PhoneNumber,Address,City.CityName,City.PostCode,UserName,UserPassword,Sum(DateDiff(MONTH,Age,GETDATE()))/12 as ActuelAge from Murer.Person
                                inner join City on Murer.Person.CityId=City.CityId
                                where Personid = @Id or FirstName=@FirstName or PhoneNumber= @PhoneNumber
                                group by IsSupervisor,FirstName,LastName,Email,PhoneNumber,Address,City.CityName,City.PostCode,UserName,UserPassword;";

            SqlCommand cmd = new(sqlComm, DBConnector.sqlConnection);

            int isNullid = 0;
            string isNullname = "null";
            string isNullphonenumber = "null";


            bool isint = int.TryParse(search, out int ok);


            if (isint==true)
            {
                if (search.Length < 8)
                {
                    Console.WriteLine(ok);
                    Console.WriteLine("id");
                    cmd.Parameters.AddWithValue(@"id", ok);
                    cmd.Parameters.AddWithValue(@"FirstName", isNullname);
                    cmd.Parameters.AddWithValue(@"PhoneNumber", isNullphonenumber);
                }
                else
                {
                    Console.WriteLine("mobil sektion");
                    cmd.Parameters.AddWithValue(@"id", isNullid);
                    cmd.Parameters.AddWithValue(@"FirstName", isNullname);
                    cmd.Parameters.AddWithValue(@"PhoneNumber", search);
                }
            }
            else
            {
                Console.WriteLine("else");
                cmd.Parameters.AddWithValue(@"id", isNullid);
                cmd.Parameters.AddWithValue(@"FirstName", search);
                cmd.Parameters.AddWithValue(@"PhoneNumber", isNullphonenumber);
            }

            Console.WriteLine();

            SqlDataReader reader = cmd.ExecuteReader();

            List<Person> personList = new();

            while (reader.Read())
            {
                Person person = new();
                person.IsSupervisor = reader.GetInt32(0);
                person.FirstName = reader.GetString(1);
                person.LastName = reader.GetString(2);
                person.Email = reader.GetString(3);
                person.PhoneNumber = reader.GetString(4);
                person.Address = reader.GetString(5);
                person.CityName = reader.GetString(6);
                person.PostCode = reader.GetInt32(7);
                person.UserName = reader.GetString(8);
                person.UserPassword = reader.GetString(9);
                person.Age = reader.GetInt32(10);

                personList.Add(person);

                Console.WriteLine(reader.GetInt32(0));
            }

            reader.Close();
            DBConnector.DisconnectToDB();

            return personList;
        }
    }
}