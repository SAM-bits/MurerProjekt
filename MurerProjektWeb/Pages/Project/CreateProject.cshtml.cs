using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MurerProjekt.Model;
using MurerProjekt.Repository;
using System.Threading.Tasks.Sources;

namespace MurerProjektWeb.Pages
{
    public class CreateProjectModel : PageModel
    {
        private readonly ProjektHouseRepo _project;
        private readonly ProjectHouseChoicesRepo _choices;

        public CreateProjectModel(ProjektHouseRepo project, ProjectHouseChoicesRepo choice)
        {
            _project = project;
            _choices = choice;
        }

        [BindProperty]
        public string Name { get; set; }

        [BindProperty]
        public double NumberInput { get; set; }

        [BindProperty]
        public ProjectHouse NewHouseProject { get; set; }

        [BindProperty]
        public ProjectHouseChoices Choices { get; set; }

        public int? PersonId()
        {
            int? personId = HttpContext.Session.GetInt32("LoggedId");
            return personId;
        }

        public int? ProjectChoiseId()
        {
            int? ProjectId = HttpContext.Session.GetInt32("ProjectHouseChoicesId");
            return ProjectId;
        }

        public void OnPostCreate()
        {
            int projectId = 0;
            Console.WriteLine(NewHouseProject.Name);
            projectId = _project.CreateProjekt(NewHouseProject, 7, 14);
            HttpContext.Session.SetInt32("ProjectId", projectId);
        }

        public void OnGet()
        {
            int? projectHouseChoices = HttpContext.Session.GetInt32("ProjectHouseChoicesId");
            int? personId = HttpContext.Session.GetInt32("LoggedId");
            Choices = _choices.ReadChoicesById(7, 15);

            Console.WriteLine(Choices.AmountOfWindows);
        }
    }
}