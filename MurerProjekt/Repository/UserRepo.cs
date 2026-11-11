using Microsoft.Data.SqlClient;
using MurerProjekt.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace MurerProjekt.Repository
{
    public class UserRepo
    {
        public List<Person> Read(int id)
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
    }
}