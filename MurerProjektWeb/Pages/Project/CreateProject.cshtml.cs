using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MurerProjekt.Model;
using MurerProjekt.Repository;
using System.Threading.Tasks.Sources;

namespace MurerProjektWeb.Pages.TestOnly
{
    public class CreateProjectModel : PageModel
    {
        private readonly ProjektHouseRepo _project;

        public CreateProjectModel(ProjektHouseRepo project)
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
            int? id = HttpContext.Session.GetInt32("LoggedId");
            int projectId = 0;
            Console.WriteLine(NewHouseProject.Name);
            projectId = _project.CreateProjekt(NewHouseProject, id);
            HttpContext.Session.SetInt32("ProjectId", projectId);

            Console.WriteLine("Du er i opret projekt ");
            Console.WriteLine($"id = {id}");
            Console.WriteLine($"projekt id  = {projectId}");

            return RedirectToPage("/Project/MaterialsOptions");
        }

        public void OnGet()
        {
        }
    }
}