using MurerProjekt.Model;

namespace MurerProjekt.Interface
{
    public interface IPersonRepo
    {
        void Create(Person person);
        //List<Person> Read(int? id = 0, string? name = "null", string? phoneNubmer = "null");
        public List<Person> Read(string search);
    }
}