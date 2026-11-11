using Microsoft.Data.SqlClient;
using MurerProjekt.Interface;
using MurerProjekt.Model;
using System.ComponentModel.Design;
using System.Xml.Linq;

namespace MurerProjekt.Repository
{
    public class CreaterRepo : IPersonRepo
    {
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
    }
}