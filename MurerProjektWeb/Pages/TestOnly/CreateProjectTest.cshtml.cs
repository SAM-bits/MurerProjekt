using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MurerProjekt.Model;
using MurerProjekt.Repository;
using System.Threading.Tasks.Sources;

namespace MurerProjektWeb.Pages.TestOnly
{
    public class CreateProjectModelTest : PageModel
    {
        private readonly ProjektHouseRepo _project;

        public CreateProjectModelTest(ProjektHouseRepo project)
        {
            _project = project;
        }

        [BindProperty]
        public string Name { get; set; }

        [BindProperty]
        public double NumberInput { get; set; }

        [BindProperty]
        public ProjectHouse NewHouseProject { get; set; }

        public IActionResult OnPostCreate()
        {

            Console.WriteLine(NewHouseProject.Name);
            _project.CreateProjekt(NewHouseProject, 1);


            return RedirectToPage("/Project/MaterialsOptions");
        }

        public void OnGet()
        {
        }
    }
}