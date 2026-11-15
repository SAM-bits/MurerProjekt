using MurerProjekt.Model;

namespace MurerProjekt.Repository
{
    public interface IPersonRepo
    {
        void CreatePerson(Person person);

        List<Person> ReadAdmin(string search);

        List<Person> ReadUser(int id);

        public (bool, bool, bool, int, string) LogIn(string userName, string password);
    }
}