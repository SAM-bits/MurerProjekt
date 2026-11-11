using Microsoft.Data.SqlClient;
using MurerProjekt.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace MurerProjekt.Repository
{
    public class AdminRepo
    {
        public List<Person> Read(string search)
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
    }
}