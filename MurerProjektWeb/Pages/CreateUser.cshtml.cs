using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using MurerProjekt.Model;
using MurerProjekt.Repository;
using System.Security.AccessControl;

namespace MurerProjektWeb.Pages
{
    public class CreateUserModel : PageModel
    {
        private readonly IPersonRepo _person;

        public CreateUserModel(IPersonRepo person)
        {
            _person = person;
        }

        [BindProperty]
        public Person CreatePerson { get; set; }

        public string Message { get; set; }

        public IActionResult OnPostCreatePerson()
        {
            //// actuel
            //_person.CreatePerson(CreatePerson);

            //return RedirectToPage("/LogIn");

            try
            {
                _person.CreatePerson(CreatePerson);

                return RedirectToPage("/LogIn");
            }
            catch (ArgumentException ex)
            {
                Message = ex.Message;
                return Page();
            }
        }

        public void OnGet()
        {
        }
    }
}