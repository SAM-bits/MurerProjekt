using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MurerProjekt.Model;
using MurerProjekt.Repository;
using MurerProjekt.Service;

namespace MurerProjektWeb.Pages.User
{
    public class ShowProjectsModel : PageModel
    {
        private readonly AmountService _amount;
        private readonly MaterialsRepo _materials;
        private readonly ProjektHouseRepo _project;
        private readonly ProjectHouseChoicesRepo _choice;
        private readonly ReadAllRepo _readAll;

        //private AmountRegisterRepo _amountRegisterRepo;

        public ShowProjectsModel(AmountService amount, MaterialsRepo materials, ProjektHouseRepo project, ProjectHouseChoicesRepo choice, ReadAllRepo readAll)
        {
            _amount = amount;
            _materials = materials;
            _project = project;
            _choice = choice;
            _readAll = readAll;
        }

        #region klasser

        public ProjectHouseChoices Choices { get; set; }
        public Materials Materials { get; set; }

        public List<ProjectMaterialsPicked> PickedMaterials { get; set; } = new();
        public List<AdditionRegister> AdditionRegisters { get; set; } = new();
        public List<AdditionOnAmount> AdditionOnAmounts { get; set; } = new();
        public List<ProjectHouse> ProjectHouses { get; set; } = new();

        #endregion klasser

        #region properties

        [BindProperty]
        public double MaterialPrice { get; set; }

        [BindProperty]
        public decimal AdditionPrice { get; set; }

        [BindProperty]
        public decimal AdditionAmountPrice { get; set; }

        [BindProperty]
        public decimal TotalPrice { get; set; }

        //bools
        public bool ShowMaterials { get; set; } = false;

        #endregion properties

        #region Personid , Projectid , Choiceid og loadchoices methoder

        /// <summary>
        /// Personid kommer fra når man logger ind så vil den her blive brugt som en genkendelse til hvem man er .
        /// </summary>
        /// <returns></returns>
        public int? PersonId()
        {
            int test = 7;
            int? personId = HttpContext.Session.GetInt32("LoggedId");
            return personId;
        }

        /// <summary>
        /// projekt id bliver brugt så snart man udføre CreateProjekt sektion så vil den også gemmes og vises her for at kende til brugerens værdier .
        /// </summary>
        /// <returns></returns>
        public int? ProjectId()
        {
            int test = 1;
            int? ProjectId = HttpContext.Session.GetInt32("ProjectId");
            return ProjectId;
        }

        public int? ProjectChoiseId()
        {
            int? test = 1;
            int? ProjectChoiceId = HttpContext.Session.GetInt32("ProjectHouseChoicesId");
            return ProjectChoiceId;
        }

        /// <summary>
        /// da jeg har flere Onpost methoder bliver jeg nød til at lave en methode for at ikke få null reference
        /// da hver gang jeg reqester en onpost vil min Onget værdier går tabt.
        ///
        /// </summary>
        public void LoadChoices()
        {
            ProjectHouses = _project.ReadAsList(PersonId());
        }

        #endregion Personid , Projectid , Choiceid og loadchoices methoder

        public void OnPostShowMaterialListe(int projektId, int projectChoicsesId)
        {
            ShowMaterials = true;
            Console.WriteLine(projektId);
            LoadChoices();
            // materialler sektion
            PickedMaterials = _readAll.ReadPickMaterials(projektId);
            foreach (ProjectMaterialsPicked item in PickedMaterials)
            {
                MaterialPrice += item.PriceAmount + item.PriceAmountKg;
            }

            //tillægs sektion
            AdditionRegisters = _readAll.ReadAdditionsRegister(projektId, projectChoicsesId);
            foreach (AdditionRegister item in AdditionRegisters)
            {
                AdditionPrice += item.Price;
            }

            //tillægs med antal sektion
            AdditionOnAmounts = _readAll.ReadAdditionOnAmount(projektId);
            foreach (AdditionOnAmount item in AdditionOnAmounts)
            {
                AdditionAmountPrice += item.Price;
            }

            TotalPrice = ((decimal)MaterialPrice + AdditionPrice + AdditionAmountPrice);
        }

        public IActionResult OnPostDeleteProject(int projektId)
        {
            LoadChoices();
            _readAll.DeleteProject(projektId);
            return RedirectToPage();
        }

        public void OnGet()
        {
            LoadChoices();
        }
    }
}