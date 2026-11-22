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

        //skifer
        public double SkiferPriceAddition { get; set; }

        public double AmountOfSkiferMeter { get; set; }
        public double SkiferPriceMaterials { get; set; }

        //stillads
        public double HouseHeightForStillads { get; set; }

        public double GetPriceForStillads { get; set; }

        #region PersonId and ProjectId From Session

        public int? PersonId()
        {
            int test = 7;
            int? personId = HttpContext.Session.GetInt32("LoggedId");
            return test;
        }

        public int? ProjectId()
        {
            int test = 57;
            int? ProjectId = HttpContext.Session.GetInt32("ProjectId");
            return test;
        }

        #endregion PersonId and ProjectId From Session

        #endregion
        //Mursten

        public void OnGet()
        {
        }

        public void OnPostBrickAmount()
        {
            Materials = _materials.ReadType(15);

            BrickAmount = _amount.AmountOfBrickByM2(_project.Read(PersonId(), ProjectId()));

            if (BrickItemNumber != null)
            {
                BrickPrice = _amount.BrickPrice(BrickItemNumber, BrickAmount);
            }

            if (BrickAmount > 0 && BrickPrice > 0)
            {
                _amount.AddBrickAmountPriceDB(PersonId(), BrickAmount, BrickPrice);
            }
        }

        public void OnPostBakkeMortel()
        {
            Materials = _materials.ReadType(3);

            BakkeMortelAmount = _amount.AmountOfBakkeMortelByM2(_project.Read(PersonId(), ProjectId()));

            if (BakkeMortelItemNumber != null)
            {
                BakkeMortelPrice = _amount.BakkeMortelPrice(BakkeMortelItemNumber, BakkeMortelAmount);
            }
            if (BakkeMortelAmount > 0 && BakkeMortelPrice > 0)
            {
                HttpContext.Session.SetInt32("IsCement", 1);
                _amount.AddBakkeMortelAmountPriceDB(PersonId(), BakkeMortelAmount, BakkeMortelPrice);
            }
        }

        public void OnPostCement()
        {
            Materials = _materials.ReadType(5);

            CementAmount = _amount.AmountOfMortelCementByM2(_project.Read(PersonId(), ProjectId()));

            if (CementItemNumber != null)
            {
                CementPrice = _amount.BakkeMortelCementPrice(CementItemNumber, CementAmount);
            }

            if (CementAmount > 0 && CementPrice > 0)
            {
                _amount.AddCementPriceDB(PersonId(), CementAmount, CementPrice);
            }
        }

        public void OnPostFunktionsMortel()
        {
            Materials = _materials.ReadType(4);
            FunktionsMortelAmount = _amount.AmountOfFunktionsMortel(_project.Read(PersonId(), ProjectId()));
            if (FunktionsMortelItemNumber != null)
            {
                FunktionsMortelPrice = _amount.FunktionsMortelPrice(FunktionsMortelItemNumber, FunktionsMortelAmount);
            }
            if (FunktionsMortelAmount > 0 && FunktionsMortelPrice > 0)
            {
                _amount.AddFunktionsMortelPriceDB(PersonId(), FunktionsMortelAmount, FunktionsMortelPrice);
            }
        }

        public void OnPostSkifer()
        {
            AmountOfSkiferMeter = _amount.GetAmountOfSkifer(_project.Read(PersonId(), ProjectId()));
            SkiferPriceAddition = _amount.GetSkiferPriceAddition(AmountOfSkiferMeter);
            SkiferPriceMaterials = _amount.SkiferPriceMaterials(_project.Read(PersonId(), ProjectId()));

            Console.WriteLine(AmountOfSkiferMeter);
            Console.WriteLine(SkiferPriceAddition);
        }

        public void OnGetPrice()
        {
        }
    }
}