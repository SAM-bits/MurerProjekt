using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MurerProjekt.Repository;

namespace MurerProjektWeb.Pages
{
    public class LogInModel : PageModel
    {
        private readonly IPersonRepo _person;

        public LogInModel(IPersonRepo person)
        {
            _person = person;
        }

        [BindProperty]
        public string UserName { get; set; }

        [BindProperty]
        public string Password { get; set; }

        public IActionResult OnPostLogIn()
        {
            (bool isAdmin, bool IsEmp, bool isUser, int personId, string firstLastName) = _person.LogIn(UserName, Password);

            Console.WriteLine(UserName);
            Console.WriteLine(Password);
            Console.WriteLine(isAdmin);
            Console.WriteLine(IsEmp);
            Console.WriteLine(isUser);
            Console.WriteLine(personId);
            Console.WriteLine(firstLastName);

            if (isAdmin == true && IsEmp == false && isUser == false)
            {
                HttpContext.Session.SetInt32("LoggedId", personId);
                HttpContext.Session.SetString("FirstLastName", firstLastName);
                return RedirectToPage("/Admin/Index");
            }
            if (isAdmin == false && IsEmp == true && isUser == false)
            {
                HttpContext.Session.SetInt32("LoggedId", personId);
                HttpContext.Session.SetString("FirstLastName", firstLastName);
                return RedirectToPage("/Employee/Index");
            }
            if (isAdmin == false && IsEmp == false && isUser == true)
            {
                HttpContext.Session.SetInt32("LoggedId", personId);
                HttpContext.Session.SetString("FirstLastName", firstLastName);
                return RedirectToPage("/User/UserStart");
            }

            return RedirectToPage();
        }

        public IActionResult OnPostLogOut()
        {
            HttpContext.Session.Remove("LoggedId");
            return RedirectToPage("/Index");
        }

        public void OnGet()
        {
        }
    }
}