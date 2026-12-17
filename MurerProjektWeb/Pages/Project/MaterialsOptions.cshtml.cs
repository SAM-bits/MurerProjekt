using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Win32.SafeHandles;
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

        public bool ShowGlasuld { get; set; } = false;

        //Kingspan
        [BindProperty]
        public double AmountOfKingspan { get; set; }

        public double PriceOfKingspan { get; set; }

        [BindProperty]
        public int KingspanMaterialsId { get; set; }

        public bool ShowKingspan { get; set; } = false;

        //filt
        [BindProperty]
        public double AmountOfFilt { get; set; }

        public double PriceOfFilt { get; set; }

        [BindProperty]
        public int FiltMaterialsId { get; set; }

        //fugtsparre
        public double AmountOFFugtsparre { get; set; }

        public double PriceOfFugtsparre { get; set; }

        [BindProperty]
        public int FugtsparreMaterialId { get; set; }

        public bool ShowFugtsparre { get; set; } = false;

        //tjærre 300
        [BindProperty]
        public double TjaerreAmount300 { get; set; }

        public double PriceOfTjaerre300 { get; set; }

        [BindProperty]
        public int TjaerreMaterialId { get; set; }

        public bool ShowTjaerre { get; set; } = false;

        //studsventil sektion
        [BindProperty]
        public double StudsventilAmount { get; set; }

        public double PriceOfStudsventil { get; set; }

        [BindProperty]
        public int StudsventilMaterialId { get; set; }

        public bool ShowStudsventil { get; set; } = false;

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
            _amount.MaterialsPicked(BakkeMortelId, ProjectId(), 3, 0, BakkeMortelAmount);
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
            ShowGlasuld = true; // viser frem når man trykker på denne sektion

            Console.WriteLine("du i glasuld");
            LoadChoices();
            Console.WriteLine("Antal glasuld" + AmountOfGlasuldIso);
            Console.WriteLine("pris glasuld" + PriceOfGlasuldIso);
            Console.WriteLine("material id " + GlasuldMaterialsId);
            Materials = _materials.ReadType(0);

            AmountOfGlasuldIso = _amount.GetAmountOfGlasIsolering(_project.Read(PersonId(), ProjectId()), GlasuldMaterialsId);

            if (AmountOfGlasuldIso > 0)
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

        //kingspan
        public void OnPostKingspan()
        {
            ShowKingspan = true; // viser frem når man trykker på denne sektion

            Console.WriteLine("du i Kingspan");
            LoadChoices();
            Console.WriteLine("Antal Kingspan" + AmountOfKingspan);
            Console.WriteLine("pris Kingspan" + PriceOfKingspan);
            Console.WriteLine("material id " + KingspanMaterialsId);
            Materials = _materials.ReadType(2);

            AmountOfKingspan = _amount.GetAmountOfKingspan(_project.Read(PersonId(), ProjectId()), KingspanMaterialsId);

            if (AmountOfKingspan > 0)
            {
                PriceOfKingspan = _amount.GetPriceOfKingspan(KingspanMaterialsId, AmountOfKingspan);
            }
        }

        public IActionResult OnPostKingspanConfirm()
        {
            LoadChoices();
            _amount.MaterialsPicked(KingspanMaterialsId, ProjectId(), 2, AmountOfKingspan, 0);
            return RedirectToPage();
        }

        //fugtspærre sektion

        public void OnPostFugtsparre()
        {
            ShowFugtsparre = true;
            Console.WriteLine("du i Fugtspærre");
            LoadChoices();
            Console.WriteLine("Antal Fugtsparre" + AmountOFFugtsparre);
            Console.WriteLine("pris Fugtsparre" + PriceOfFugtsparre);
            Console.WriteLine("material id Fugtsparre " + FugtsparreMaterialId);
            Materials = _materials.ReadType(6);

            AmountOFFugtsparre = _amount.AmountOfFugtsparre(_project.Read(PersonId(), ProjectId()), FugtsparreMaterialId);

            if (AmountOFFugtsparre > 0)
            {
                PriceOfFugtsparre = _amount.GetPriceOfFugtsparre(FugtsparreMaterialId, AmountOFFugtsparre);
            }
        }

        public IActionResult OnPostFugtsparreConfirm()
        {
            LoadChoices();
            _amount.MaterialsPicked(FugtsparreMaterialId, ProjectId(), 2, AmountOFFugtsparre, 0);
            return RedirectToPage();
        }

        //filt sektion
        public void OnPostFilt()
        {
            LoadChoices();
            Materials = _materials.ReadType(16);
            AmountOfFilt = _amount.GetAmountOfFilt(_project.Read(PersonId(), ProjectId()));
            if (FiltMaterialsId > 0)
            {
                PriceOfFilt = _amount.FiltsPriceMaterial(FiltMaterialsId, AmountOfFilt);
            }
        }

        public IActionResult OnPostFiltConfirm()
        {
            LoadChoices();
            _amount.MaterialsPicked(FiltMaterialsId, ProjectId(), 16, AmountOfFilt, 0);
            return RedirectToPage();
        }

        // tjærre sektion
        public void OnPostTjaerre()
        {
            ShowTjaerre = true;
            LoadChoices();
            Materials = _materials.ReadType(8);
            TjaerreAmount300 = _amount.GetAmoutOfTjear300(_project.Read(PersonId(), ProjectId()), TjaerreMaterialId);
            if (TjaerreMaterialId > 0)
            {
                PriceOfTjaerre300 = _amount.GetPriceOfTjear300(TjaerreMaterialId, TjaerreAmount300);
            }
        }

        public IActionResult OnPostTjaerreConfirm()
        {
            Console.WriteLine("Tjære id : " + TjaerreMaterialId);
            Console.WriteLine("tjære personid " + ProjectId());
            Console.WriteLine("tjære mængende " + TjaerreAmount300);
            Console.WriteLine();
            LoadChoices();
            _amount.MaterialsPicked(TjaerreMaterialId, ProjectId(), 8, TjaerreAmount300, 0);
            return RedirectToPage();
        }

        // studsventil sektion
        public void OnPostStudsventil()
        {
            ShowStudsventil = true;
            LoadChoices();
            Materials = _materials.ReadType(7);
            StudsventilAmount = _amount.GetAmountOfStudsVentil(_project.Read(PersonId(), ProjectId()), StudsventilMaterialId);
            if (StudsventilMaterialId > 0)
            {
                PriceOfStudsventil = _amount.GetPriceStudsventil(StudsventilMaterialId, StudsventilAmount);
            }

            Console.WriteLine("studs id : " + StudsventilMaterialId);

            Console.WriteLine("studs mængende " + StudsventilAmount);
        }

        public IActionResult OnPostStudsventilConfirm()
        {
            Console.WriteLine("Tjære id : " + StudsventilMaterialId);
            Console.WriteLine("tjære mængende " + StudsventilAmount);
            LoadChoices();
            _amount.MaterialsPicked(StudsventilMaterialId, ProjectId(), 7, StudsventilAmount, 0);
            return RedirectToPage();
        }

        // automatisk tilføjelser
        public IActionResult OnPostAddAddition()
        {
            Console.WriteLine("du er i tillæg ");
            LoadChoices();
            _amount.AddAdditionsByChoice(Choices, _project.Read(PersonId(), ProjectId()), ProjectChoiseId());
            _amount.GetAdditionOnAmount(_choice.ReadChoicesById(PersonId(), ProjectChoiseId()), _project.Read(PersonId(), ProjectId()));

            // materialer som ikke behøver brugerens input men skal være med i købet .

            _amount.MaterialsPicked(12, ProjectId(), 10, (int)_amount.GetAmountOfPresenning40M2ByM2(_project.Read(PersonId(), ProjectId())), 0);
            _amount.MaterialsPicked(20, ProjectId(), 12, (int)_amount.GetAmountOfAfdaekningPlastByM2(_project.Read(PersonId(), ProjectId())), 0);
            _amount.MaterialsPicked(44, ProjectId(), 25, (int)_amount.GetAmountOfGrusCement(_project.Read(PersonId(), ProjectId())), 0);
            _amount.MaterialsPicked(45, ProjectId(), 24, (int)_amount.GetAmountOfGrus(_project.Read(PersonId(), ProjectId())), 0);
            return RedirectToPage("/Project/ProjectOverview");
        }
    }
}