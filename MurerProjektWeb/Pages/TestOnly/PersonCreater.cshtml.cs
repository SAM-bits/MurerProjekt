using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MurerProjekt.Interface;
using MurerProjekt.Model;
using MurerProjekt.Repository;

namespace MurerProjektWeb.Pages.TestOnly
{
    public class PersonCreaterModel : PageModel
    {
        private  IPersonRepo _person;

        public PersonCreaterModel(IPersonRepo person)
        {
            _person = person;
        }

        [BindProperty]
        public string SearchOption { get; set; }


        public List<Person> PersonList { get; set; } = new();

        public void OnPostSearch()
        {

            PersonList=  _person.Read(SearchOption);

        }

        public void OnGet()
        {
        }
    }
}