using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MurerProjekt.Model;
using MurerProjekt.Repository;

namespace MurerProjektWeb.Pages.TestOnly
{
    public class PersonCreaterModel : PageModel
    {
        private readonly IPersonRepo _admin;

        public PersonCreaterModel(IPersonRepo person)
        {
            _admin = person;
        }

        [BindProperty]
        public string SearchOption { get; set; }

        public List<Person> PersonList { get; set; } = new();

        public void OnPostSearch()
        {
            PersonList = _admin.ReadAdmin(SearchOption);
        }

        public void OnGet()
        {
        }
    }
}