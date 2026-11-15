using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MurerProjekt.Model;
using MurerProjekt.Repository;
using MurerProjekt.Service;
using System.Data.SqlTypes;
using System.Security.AccessControl;

namespace MurerProjektWeb.Pages.Project
{
    public class MaterialsOptionsModel : PageModel
    {
        private readonly AmountService _amount;
        private readonly MaterialsRepo _materials;
        private readonly ProjektHouseRepo _project;

        //private AmountRegisterRepo _amountRegisterRepo;

        public MaterialsOptionsModel(AmountService amount, MaterialsRepo materials, ProjektHouseRepo project)
        {
            _amount = amount;
            _materials = materials;
            _project = project;
        }

        #region Bools

        public bool IsMortel = false;

        #endregion Bools

        public List<Materials> Materials { get; set; } = new();

        #region BindProperty Sektion

        [BindProperty]
        public string BrickItemNumber { get; set; }

        [BindProperty]
        public string BakkeMortelItemNumber { get; set; }

        [BindProperty]
        public string FunktionsMortelItemNumber { get; set; }

        [BindProperty]
        public string CementItemNumber { get; set; }

        #endregion BindProperty Sektion

        #region

        public double BrickPrice { get; set; }

        public double BrickAmount { get; set; }

        //Bakkemørtel
        public double BakkeMortelPrice { get; set; }

        public double BakkeMortelAmount { get; set; }

        //Funktionsmørtel
        public double FunktionsMortelPrice { get; set; }

        public double FunktionsMortelAmount { get; set; }

        //cement
        public double CementPrice { get; set; }

        public double CementAmount { get; set; }

        #endregion
        //Mursten

        public void OnGet()
        {
        }

        public void OnPostBrickAmount()
        {
            int? id = HttpContext.Session.GetInt32("LoggedId");
            int? projectId = HttpContext.Session.GetInt32("ProjectId");
            Materials = _materials.ReadType(15);

            BrickAmount = _amount.AmountOfBrickByM2(_project.Read(id, projectId));

            if (BrickItemNumber != null)
            {
                BrickPrice = _amount.BrickPrice(BrickItemNumber, BrickAmount);
            }

            if (BrickAmount > 0 && BrickPrice > 0)
            {
                _amount.AddBrickAmountPriceDB(id, BrickAmount, BrickPrice);
            }

            Console.WriteLine("Du er i opret projekt ");
            Console.WriteLine($"id = {id}");
            Console.WriteLine($"projekt id  = {projectId}");
            Console.WriteLine($"antal sten   = {BrickAmount}");
            Console.WriteLine($"sten pris   = {BrickPrice}");
        }

        public void OnPostBakkeMortel()
        {
            int? id = HttpContext.Session.GetInt32("LoggedId");
            int? projectId = HttpContext.Session.GetInt32("ProjectId");
            Materials = _materials.ReadType(3);

            BakkeMortelAmount = _amount.AmountOfBakkeMortelByM2(_project.Read(id, projectId));

            if (BakkeMortelItemNumber != null)
            {
                BakkeMortelPrice = _amount.BakkeMortelPrice(BakkeMortelItemNumber, BakkeMortelAmount);
            }
            if (BakkeMortelAmount > 0 && BakkeMortelPrice > 0)
            {
                HttpContext.Session.SetInt32("IsCement", 1);
                _amount.AddBakkeMortelAmountPriceDB(id, BakkeMortelAmount, BakkeMortelPrice);
            }

            Console.WriteLine("Du er i opret projekt ");
            Console.WriteLine($"id = {id}");
            Console.WriteLine($"projekt id  = {projectId}");
            Console.WriteLine($"itemnumber   = {BakkeMortelItemNumber}");

            Console.WriteLine($"antal Mørtel   = {BakkeMortelAmount}");
            Console.WriteLine($"Mørtel pris   = {BakkeMortelPrice}");
        }

        public void OnPostCement()
        {
            int? id = HttpContext.Session.GetInt32("LoggedId");
            int? projectId = HttpContext.Session.GetInt32("ProjectId");
            Materials = _materials.ReadType(5);

            CementAmount = _amount.AmountOfMortelCementByM2(_project.Read(id, projectId));

            if (CementItemNumber != null)
            {
                CementPrice = _amount.BakkeMortelCementPrice(CementItemNumber, CementAmount);
            }

            if (CementAmount > 0 && CementPrice > 0)
            {
                _amount.AddCementPriceDB(id, CementAmount, CementPrice);
            }
        }

        public void OnPostFunktionsMortel()
        {
            int? id = HttpContext.Session.GetInt32("LoggedId");
            int? projectId = HttpContext.Session.GetInt32("ProjectId");
            Materials = _materials.ReadType(4);

            FunktionsMortelAmount = _amount.AmountOfFunktionsMortel(_project.Read(id, projectId));

            if (FunktionsMortelItemNumber != null)
            {
                FunktionsMortelPrice = _amount.FunktionsMortelPrice(FunktionsMortelItemNumber, FunktionsMortelAmount);
            }
            if (FunktionsMortelAmount > 0 && FunktionsMortelPrice > 0)
            {
                _amount.AddFunktionsMortelPriceDB(id, FunktionsMortelAmount, FunktionsMortelPrice);
            }

            Console.WriteLine("Du er i opret projekt ");
            Console.WriteLine($"id = {id}");
            Console.WriteLine($"projekt id  = {projectId}");
            Console.WriteLine($"itemnumber   = {FunktionsMortelItemNumber}");
            Console.WriteLine($"antal Mørtel   = {FunktionsMortelAmount}");
            Console.WriteLine($"Mørtel pris   = {FunktionsMortelPrice}");
        }

        public void OnGetPrice()
        {
        }
    }
}