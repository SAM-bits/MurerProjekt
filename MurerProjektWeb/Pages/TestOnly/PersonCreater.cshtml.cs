using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MurerProjekt.Model;

namespace MurerProjektWeb.Pages.TestOnly
{
    public class PersonCreaterModel : PageModel
    {
        private Person _person;

        public PersonCreaterModel(Person person)
        {
            _person = person;
        }

        public void OnGet()
        {
        }
    }
}