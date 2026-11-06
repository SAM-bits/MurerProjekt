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
        public string? FirstName { get; set; }
        [BindProperty]
        public string? PhoneNumber { get; set; }
        [BindProperty]
        public int? PersonId { get; set; }

        public List<Person> PersonList { get; set; } = new();

        public void OnPostSearch()
        {
            PersonList=  _person.Read(PersonId, FirstName, PhoneNumber);

        }

        public void OnGet()
        {
        }
    }
}