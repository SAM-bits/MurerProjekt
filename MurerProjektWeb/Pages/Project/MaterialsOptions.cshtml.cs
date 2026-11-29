using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MurerProjekt.Model;
using MurerProjekt.Repository;
using MurerProjekt.Service;

namespace MurerProjektWeb.Pages.Project
{
    public class MaterialsOptionsModel : PageModel
    {
        private readonly AmountService _amount;
        private readonly MaterialsRepo _materials;
        private readonly ProjektHouseRepo _project;
        private readonly ProjectHouseChoicesRepo _choice;

        //private AmountRegisterRepo _amountRegisterRepo;

        public MaterialsOptionsModel(AmountService amount, MaterialsRepo materials, ProjektHouseRepo project, ProjectHouseChoicesRepo choice)
        {
            _amount = amount;
            _materials = materials;
            _project = project;
            _choice = choice;
        }

        #region Klasser

        public ProjectHouseChoices Choices { get; set; }

        #endregion Klasser

        public List<Materials> Materials { get; set; } = new();

        #region BindProperty Sektion

        // mursten
        [BindProperty]
        public int BrickMaterialId { get; set; }

        [BindProperty]
        public double BrickAmount { get; set; }

        public double BrickPrice { get; set; }

        [BindProperty]
        public double MurstensTypeId { get; set; }

        // Bakkemørtel
        [BindProperty]
        public double BakkeMortelAmount { get; set; }

        [BindProperty]
        public int BakkeMortelId { get; set; }

        public double BakkeMortelPrice { get; set; }

        [BindProperty]
        public double BakkemortelTypeId { get; set; }

        //cement
        public double CementPrice { get; set; }

        [BindProperty]
        public double CementAmount { get; set; }

        [BindProperty]
        public int CementId { get; set; }

        [BindProperty]
        public int CementTypeId { get; set; }

        //Funktionsmørtel

        [BindProperty]
        public int FunktionsMortelId { get; set; }

        public double FunktionsMortelPrice { get; set; }

        [BindProperty]
        public double FunktionsMortelAmount { get; set; }

        //skifer
        public double SkiferPriceAddition { get; set; }

        public double AmountOfSkiferMeter { get; set; }
        public double SkiferPriceMaterials { get; set; }

        //stillads
        public double HouseHeightForStillads { get; set; }

        public double GetPriceForStillads { get; set; }

        //Glasuld
        [BindProperty]
        public double AmountOfGlasuldIso { get; set; }

        public double PriceOfGlasuldIso { get; set; }

        [BindProperty]
        public int GlasuldMaterialsId { get; set; }

        //filt
        [BindProperty]
        public double AmountOfFilt { get; set; }

        public double PriceOfFilt { get; set; }

        [BindProperty]
        public double FiltMaterialsId { get; set; }

        //

        #endregion BindProperty Sektion

        #region PersonId and ProjectId From Session

        /// <summary>
        /// Personid kommer fra når man logger ind så vil den her blive brugt som en genkendelse til hvem man er .
        /// </summary>
        /// <returns></returns>
        public int? PersonId()
        {
            int test = 7;
            int? personId = HttpContext.Session.GetInt32("LoggedId");
            return test;
        }

        /// <summary>
        /// projekt id bliver brugt så snart man udføre CreateProjekt sektion så vil den også gemmes og vises her for at kende til brugerens værdier .
        /// </summary>
        /// <returns></returns>
        public int? ProjectId()
        {
            int test = 1;
            int? ProjectId = HttpContext.Session.GetInt32("ProjectId");
            return test;
        }

        public int? ProjectChoiseId()
        {
            int? test = 1;
            int? ProjectId = HttpContext.Session.GetInt32("ProjectHouseChoicesId");
            return test;
        }

        /// <summary>
        /// da jeg har flere Onpost methoder bliver jeg nød til at lave en methode for at ikke få null reference
        /// da hver gang jeg reqester en onpost vil min Onget værdier går tabt.
        ///
        /// </summary>
        public void LoadChoices()
        {
            Choices = _choice.ReadChoicesById(PersonId(), ProjectChoiseId());
        }

        #endregion PersonId and ProjectId From Session

        public void OnGet()
        {
            LoadChoices();
        }

        //Mursten

        /// <summary>
        /// måden det bliver gjort på er at jeg loader Choices via min klasse Choices. og den lagt i alle mine onpost for at fange værdierne .
        /// jeg laver 3 property til hver valgmulighe (Amount , Price og Id) , pris bruges kun til at vise det på razor hvor både amount og id bliver sendt via min MaterialPicked methode
        /// MaterialPicked methode laver regn skabet når både materialle id og antal bliver sendt . derfor vil jeg få total pris på hvert tilsendt værdi .
        /// </summary>
        public void OnPostBrickAmount()
        {
            LoadChoices();
            Materials = _materials.ReadType(15);

            BrickAmount = _amount.AmountOfBrickByM2(_project.Read(PersonId(), ProjectId()));

            //Console.WriteLine("antalsten" + BrickAmount);
            //Console.WriteLine("materialler id" + BrickMaterialId);
            //Console.WriteLine("projektid" + ProjectId());
            if (BrickMaterialId > 0)
            {
                BrickPrice = _amount.BrickPrice(BrickMaterialId, BrickAmount);
            }
        }

        public IActionResult OnPostBrickConfirm()
        {
            LoadChoices();
            _amount.MaterialsPicked(BrickMaterialId, ProjectId(), 15, BrickAmount);
            return RedirectToPage();
        }

        //Bakkemørtel
        public void OnPostBakkeMortel()
        {
            LoadChoices();
            Materials = _materials.ReadType(3);
            BakkeMortelAmount = _amount.AmountOfBakkeMortelByM2(_project.Read(PersonId(), ProjectId()));
            if (BakkeMortelId > 0)
            {
                BakkeMortelPrice = _amount.BakkeMortelPrice(BakkeMortelId, BakkeMortelAmount);
            }
            LoadChoices();
        }

        public IActionResult OnPostBakkemortelConfirm()
        {
            LoadChoices();
            _amount.MaterialsPicked(BakkeMortelId, ProjectId(), 3, BakkeMortelAmount);
            return RedirectToPage();
        }

        // cement sektion
        public void OnPostCement()
        {
            LoadChoices();
            Materials = _materials.ReadType(5);
            CementAmount = _amount.AmountOfMortelCementByM2(_project.Read(PersonId(), ProjectId()));
            if (CementId > 0)
            {
                CementPrice = _amount.BakkeMortelCementPrice(CementId, CementAmount);
            }
        }

        public IActionResult OnPostCementConfirm()
        {
            LoadChoices();
            _amount.MaterialsPicked(CementId, ProjectId(), 5, CementAmount, 0);
            return RedirectToPage();
        }

        //FunktionsMørtel
        public void OnPostFunktionsMortel()
        {
            LoadChoices();
            Materials = _materials.ReadType(4);
            FunktionsMortelAmount = _amount.AmountOfFunktionsMortel(_project.Read(PersonId(), ProjectId()));
            if (FunktionsMortelId > 0)
            {
                FunktionsMortelPrice = _amount.FunktionsMortelPrice(FunktionsMortelId, FunktionsMortelAmount);
            }
        }

        public IActionResult OnPostFunktionsMortelConfirm()
        {
            LoadChoices();
            _amount.MaterialsPicked(FunktionsMortelId, ProjectId(), 4, 0, FunktionsMortelAmount);
            return RedirectToPage();
        }

        // skifer sektion
        public void OnPostSkifer()
        {
            LoadChoices();
            AmountOfSkiferMeter = _amount.GetAmountOfSkifer(_project.Read(PersonId(), ProjectId()));
            SkiferPriceAddition = _amount.GetSkiferPriceAddition(AmountOfSkiferMeter);
            SkiferPriceMaterials = _amount.SkiferPriceMaterials(_project.Read(PersonId(), ProjectId()));

            _amount.AddSkiferAmountToDb((_project.Read(PersonId(), ProjectId())));
            Materials = _materials.ReadAutoPlacedMaterials(17, 24, ProjectId());
        }

        public IActionResult OnPostSkiferConfirm()
        {
            LoadChoices();
            return RedirectToPage();
        }

        //isolering Glas eller Kingspan
        public void OnPostGlasuld()
        {
            Console.WriteLine("du i glasuld");
            LoadChoices();
            Console.WriteLine("Antal glasuld" + AmountOfGlasuldIso);
            Console.WriteLine("pris glasuld" + PriceOfGlasuldIso);
            Console.WriteLine("material id " + GlasuldMaterialsId);
            Materials = _materials.ReadType(0);

            AmountOfGlasuldIso = _amount.GetAmountOfGlasIsolering(_project.Read(PersonId(), ProjectId()), GlasuldMaterialsId);
            if (Materials.Count > 0)
            {
                PriceOfGlasuldIso = _amount.GetPriceOfGlasuld(GlasuldMaterialsId, AmountOfGlasuldIso);
            }
        }

        public IActionResult OnPostGlasuldConfirm()
        {
            LoadChoices();
            _amount.MaterialsPicked(GlasuldMaterialsId, ProjectId(), 0, AmountOfGlasuldIso, 0);
            return RedirectToPage();
        }

        //filt sektion
        public void OnPostFilt()
        {
        }
    }
}