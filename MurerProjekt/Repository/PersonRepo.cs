using Microsoft.Data.SqlClient;
using MurerProjekt.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace MurerProjekt.Repository
{
    public class PersonRepo : IPersonRepo
    {
        /// Admin section
        public void CreatePerson(Person person)
        {
            DBConnector.ConnectToDB();

            string sqlComm = @"Insert Into Murer.Person(IsAdmin,IsEmployee,FirstName,LastName,Email,PhoneNumber,Address,CityId,UserName,UserPassword,Age)
                                Values (@IsAdmin,@IsEmployee,@FirstName,@LastName,@Email,@PhoneNumber,@Adress,(select CityId from City where City.CityName like @CityName and City.PostCode =@PostCode ),
                                @UserName,@UserPassword,@Age)";

            SqlCommand cmd = new(sqlComm, DBConnector.sqlConnection);

            cmd.Parameters.AddWithValue(@"IsAdmin", person.IsAdmin);
            cmd.Parameters.AddWithValue(@"IsEmployee", person.IsEmployee);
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

        public List<Person> ReadAdmin(string search)
        {
            DBConnector.ConnectToDB();

            string sqlComm = @"select IsAdmin,IsEmployee,FirstName,LastName,Email,PhoneNumber,Address,City.CityName,City.PostCode,UserName,UserPassword,Sum(DateDiff(MONTH,Age,GETDATE()))/12 as ActuelAge from Murer.Person
                                inner join City on Murer.Person.CityId=City.CityId
                                where Personid = @Id or FirstName=@FirstName or PhoneNumber= @PhoneNumber or Email=@Email
                                group by IsAdmin,IsEmployee,FirstName,LastName,Email,PhoneNumber,Address,City.CityName,City.PostCode,UserName,UserPassword;";

            SqlCommand cmd = new(sqlComm, DBConnector.sqlConnection);

            int isNullid = 0;
            string isNullname = "null";
            string isNullphonenumber = "null";
            string isNullEmail = "null";

            bool isint = int.TryParse(search, out int ok);

            if (isint == true)
            {
                if (search.Length < 5)
                {
                    Console.WriteLine(ok);
                    Console.WriteLine("id");
                    cmd.Parameters.AddWithValue(@"id", ok);

                    cmd.Parameters.AddWithValue(@"FirstName", isNullname);
                    cmd.Parameters.AddWithValue(@"PhoneNumber", isNullphonenumber);
                    cmd.Parameters.AddWithValue(@"Email", isNullEmail);
                }
                else
                {
                    Console.WriteLine("mobil sektion");

                    cmd.Parameters.AddWithValue(@"id", isNullid);
                    cmd.Parameters.AddWithValue(@"FirstName", isNullname);
                    cmd.Parameters.AddWithValue(@"PhoneNumber", search);
                    cmd.Parameters.AddWithValue(@"Email", isNullEmail);
                }
            }

            if (isint == false)
            {
                if (search.Contains('@') == true)
                {
                    Console.WriteLine("email sektion ");
                    cmd.Parameters.AddWithValue(@"Email", search);
                    cmd.Parameters.AddWithValue(@"id", isNullid);
                    cmd.Parameters.AddWithValue(@"FirstName", isNullname);
                    cmd.Parameters.AddWithValue(@"PhoneNumber", isNullphonenumber);
                }
                else
                {
                    Console.WriteLine("name sektion ");

                    cmd.Parameters.AddWithValue(@"id", isNullid);
                    cmd.Parameters.AddWithValue(@"FirstName", search);
                    cmd.Parameters.AddWithValue(@"PhoneNumber", isNullphonenumber);
                    cmd.Parameters.AddWithValue(@"Email", isNullEmail);
                }
            }

            Console.WriteLine();

            SqlDataReader reader = cmd.ExecuteReader();

            List<Person> personList = new();

            while (reader.Read())
            {
                Person person = new();
                person.IsAdmin = reader.GetInt32(0);
                person.IsEmployee = reader.GetInt32(1);
                person.FirstName = reader.GetString(2);
                person.LastName = reader.GetString(3);
                person.Email = reader.GetString(4);
                person.PhoneNumber = reader.GetString(5);
                person.Address = reader.GetString(6);
                person.CityName = reader.GetString(7);
                person.PostCode = reader.GetInt32(8);
                person.UserName = reader.GetString(9);
                person.UserPassword = reader.GetString(10);
                person.Age = reader.GetInt32(11);

                personList.Add(person);
            }

            reader.Close();
            DBConnector.DisconnectToDB();

            return personList;
        }

        /// UserSection
        ///
        public (bool, bool, bool, int, string) LogIn(string userName, string password)
        {
            DBConnector.ConnectToDB();

            string sqlComm = @"Select Murer.Person.UserName , Murer.Person.UserPassword , Murer.Person.IsAdmin,Murer.Person.IsEmployee , Murer.Person.PersonId , concat(firstName,' ',lastname) from Murer.Person
                                where UserName = @UserName and UserPassword = @UserPassword";

            SqlCommand cmd = new(sqlComm, DBConnector.sqlConnection);

            cmd.Parameters.AddWithValue(@"UserName", userName);
            cmd.Parameters.AddWithValue(@"UserPassword", password);

            // bruges til at bekræfte om hvem man er , personid bruger jeg til min session og string til at vise for og efter navn som en velkomst login.
            bool isAdmin = false;
            bool isEmp = false;
            bool isUser = false;
            int personId = 0;
            string firstlastname = "";

            SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                if (userName == reader.GetString(0) && password == reader.GetString(1) && reader.GetInt32(2) > 0 && reader.GetInt32(3) < 1)
                {
                    isAdmin = true;
                    isEmp = false;
                    isUser = false;
                }
                if (userName == reader.GetString(0) && password == reader.GetString(1) && reader.GetInt32(2) < 1 && reader.GetInt32(3) > 0)
                {
                    isAdmin = false;
                    isEmp = true;
                    isUser = false;
                }
                if (userName == reader.GetString(0) && password == reader.GetString(1) && reader.GetInt32(2) < 1 && reader.GetInt32(3) < 1)
                {
                    isAdmin = false;
                    isEmp = false;
                    isUser = true;
                }

                personId = reader.GetInt32(4);
                firstlastname = reader.GetString(5);
            }
            reader.Close();

            DBConnector.DisconnectToDB();

            return (isAdmin, isEmp, isUser, personId, firstlastname);
        }

        public List<Person> ReadUser(int id)
        {
            DBConnector.ConnectToDB();

            string sqlComm = @"select FirstName,LastName,Email,PhoneNumber,Address,City.CityName,City.PostCode,UserName,UserPassword,Sum(DateDiff(MONTH,Age,GETDATE()))/12 as ActuelAge from Murer.Person
                                inner join City on Murer.Person.CityId=City.CityId
                                where Personid = @Id
                                group by FirstName,LastName,Email,PhoneNumber,Address,City.CityName,City.PostCode,UserName,UserPassword;";

            SqlCommand cmd = new(sqlComm, DBConnector.sqlConnection);

            cmd.Parameters.AddWithValue(@"Id", id);

            SqlDataReader reader = cmd.ExecuteReader();

            List<Person> personList = new();

            while (reader.Read())
            {
                Person person = new();
                person.FirstName = reader.GetString(0);
                person.LastName = reader.GetString(1);
                person.Email = reader.GetString(2);
                person.PhoneNumber = reader.GetString(3);
                person.Address = reader.GetString(4);
                person.CityName = reader.GetString(5);
                person.PostCode = reader.GetInt32(6);
                person.UserName = reader.GetString(7);
                person.UserPassword = reader.GetString(8);
                person.Age = reader.GetInt32(9);

                personList.Add(person);
            }

            reader.Close();
            DBConnector.DisconnectToDB();

            return personList;
        }

        ///Employee Section

        //
    }
}