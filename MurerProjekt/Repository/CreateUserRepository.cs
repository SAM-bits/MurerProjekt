using MurerProjekt.Model;

namespace MurerProjekt.Repository
{
    public class CreateUserRepository
    {
        public void Create(Person person)
        {
            DBConnector.ConnectToDB();

            string sqlComm = @"Insert Into Murer.Person(IsSupervisor,FirstName,LastName,Email,PhoneNumber,Adress,CityId,UserName,UserPassword,Age)
                                Values (IsSupervisor=@IsSupervisor,FirstName=@FirstName,LastName=@LastName,Email=@Email,PhoneNumber=@PhoneNumber,Adress=@Adress,(select CityName , PostCode from City where City.CityName like @CityName and City.PostCode =@PostCode ),
                                UserName=@UserName,UserPassword=@UserPassword,Age=@Age)";
        }
    }
}