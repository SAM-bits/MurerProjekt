using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Formatters;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MurerProjekt.Model;
using MurerProjekt.Repository;
using System.Reflection.Metadata.Ecma335;

namespace MurerProjektWeb.Pages.Project
{
    public class YesNoOptionsModel : PageModel
    {
        private readonly ProjectHouseChoicesRepo _choices;

        public YesNoOptionsModel(ProjectHouseChoicesRepo projectChoices)
        {
            _choices = projectChoices;
        }

        [BindProperty]
        public ProjectHouse NewHouseProject { get; set; }

        [BindProperty]
        public ProjectHouseChoices Choices { get; set; }

        public string ErrorMortelType { get; set; }
        public string ErrorFuge { get; set; }
        public string ErrorSaalbaenk { get; set; }
        public string ErrorLoberforbandt { get; set; }
        public string ErrorFugtsparre { get; set; }
        public string ErrorTypeHus { get; set; }

        #region PersonId and ProjectId From Session

        public int? PersonId()
        {
            int? test = 7;
            int? personId = HttpContext.Session.GetInt32("LoggedId");
            return personId;
        }

        public int? ProjectId()
        {
            int? test = 1;
            int? ProjectId = HttpContext.Session.GetInt32("ProjectId");
            return ProjectId;
        }

        #endregion PersonId and ProjectId From Session

        public IActionResult OnPostOptions()
        {
            #region // if statment for at man kun kan vælge en fuge type

            int antalValgteFuger = 0;

            if (Choices.IsHulFuge == true)
                antalValgteFuger++;

            if (Choices.IsSkrabeFuge == true)
                antalValgteFuger++;

            if (Choices.IsbrandteFuge == true)
                antalValgteFuger++;

            if (Choices.IsfladskaarenFuge == true)
                antalValgteFuger++;

            if (Choices.IsHamborgFuge == true)
                antalValgteFuger++;

            if (Choices.IsIndadkeletFuge == true)
                antalValgteFuger++;

            if (Choices.IsRygFuge == true)
                antalValgteFuger++;

            if (Choices.IsTilbageliggendeFuge == true)
                antalValgteFuger++;

            if (Choices.IsTrykketFuge == true)
                antalValgteFuger++;

            if (Choices.IsVandfaldsFuge == true)
                antalValgteFuger++;

            if (antalValgteFuger > 1)
            {
                ErrorFuge = "Må kun vælge en fuge type , Prøv igen";
                return Page();
            }
            if (antalValgteFuger < 1)
            {
                ErrorFuge = "Der skal vælges en fuge type for at komme videre.";
                return Page();
            }

            #endregion // if statment for at man kun kan vælge en fuge type

            #region Skifer eller rulleskifte ?

            int saalbaenkcounter = 0;
            if (Choices.IsSkifer == true)
                saalbaenkcounter++;
            if (Choices.IsRulleSkifte == true)
                saalbaenkcounter++;

            if (saalbaenkcounter > 1)
            {
                ErrorSaalbaenk = "Det giver kun mening at vælge et slags, kontakt kundesupport hvis du ønkser forsekllig sålbænke";
                return Page();
            }
            if (saalbaenkcounter < 1)
            {
                ErrorSaalbaenk = "Sålbænk skal vælges for at komme videre";
                return Page();
            }

            #endregion Skifer eller rulleskifte ?

            #region Mørteltype eller funktion ?

            int mortelType = 0;
            if (Choices.IsBakkeMortel == true)
            {
                mortelType++;
            }
            if (Choices.IsFunktionsMortel == true)
            {
                mortelType++;
            }
            if (mortelType > 1)
            {
                ErrorMortelType = "Der abefales kun en slags type mørtel. ";
                return Page();
            }
            if (mortelType < 1)
            {
                ErrorMortelType = "Der kan kan vælges i slags mørtel type , prøv igen. ";
                return Page();
            }

            #endregion Mørteltype eller funktion ?

            #region Murpap eller murfolie ?

            int fugtsparre = 0;

            if (Choices.IsMurpap == true)
            {
                fugtsparre++;
            }
            if (Choices.IsMurfolie == true)
            {
                fugtsparre++;
            }
            if (fugtsparre > 1)
            {
                ErrorFugtsparre = "Du kan kun vælge en slags fugtspærre løsning. ";
                return Page();
            }
            if (mortelType < 1)
            {
                ErrorMortelType = "Du skal vælge min. vælge en salgs fugtsparre løsning. ";
                return Page();
            }

            #endregion Murpap eller murfolie ?

            #region typehuse sektion 

            int typeHus = 0;
            if (Choices.IsParcelHus == true)
            {
                typeHus++;
            }
            if (Choices.IsBoksHus == true)
            {
                typeHus++;
            }
            if (Choices.IsEtageHus == true)
            {
                typeHus++;
            }
            if (typeHus > 1)
            {
                ErrorTypeHus = "Der kan kun vælges et type hus ";
                return Page();
            }
            if (typeHus < 1)
            {
                ErrorTypeHus = "Der skal vælges hus type.  ";
                return Page();
            }

            #endregion

            Console.WriteLine(Choices.IsMurpap);
            Console.WriteLine(Choices.IsMurfolie);
            #region løberforbandt sektion 

            int loberforbandt = 0;
            if (Choices.IsKrydsforbandt.ToString() == "True")
                loberforbandt++;
            if (Choices.IsLoberforbandt1.ToString() == "True")
                loberforbandt++;
            if (Choices.IsLoberforbandt2.ToString() == "True")
                loberforbandt++;
            if (Choices.Is1_2Stensforbandt.ToString() == "True")
                loberforbandt++;
            if (Choices.Is1_4StensforbandtA.ToString() == "True")
                loberforbandt++;
            if (Choices.Is1_4StensforbandtB.ToString() == "True")
                loberforbandt++;
            if (Choices.IsBlokforbandt.ToString() == "True")
                loberforbandt++;
            if (loberforbandt > 0)
            {
                ErrorLoberforbandt = "Du kan kun vælge en forbandt , prøv igen";
            }
            if (loberforbandt < 1)
            {
                ErrorLoberforbandt = "Du skal vælge en løberforbandt, prøv igen";
            }

            #endregion

            Console.WriteLine(PersonId());
            int? personId = HttpContext.Session.GetInt32("LoggedId");
            int projectHouseChoices = _choices.CreateChoices(Choices, PersonId());
            HttpContext.Session.SetInt32("ProjectHouseChoicesId", projectHouseChoices);

            #region debuggin med CW

            //Console.WriteLine("IsUdhaeng: " + HttpContext.Session.GetString("IsUdhaeng"));
            //Console.WriteLine("HasGavl: " + HttpContext.Session.GetString("HasGavl"));
            //Console.WriteLine("IsKingSpan: " + HttpContext.Session.GetString("IsKingSpan"));
            //Console.WriteLine("IsGlasul: " + HttpContext.Session.GetString("IsGlasul"));
            //Console.WriteLine("IsFugningDoorWindows: " + HttpContext.Session.GetString("IsFugningDoorWindows"));
            //Console.WriteLine("IsGesims: " + HttpContext.Session.GetString("IsGesims"));
            //Console.WriteLine("IsSojler: " + HttpContext.Session.GetString("IsSojler"));
            //Console.WriteLine("IsKvader: " + HttpContext.Session.GetString("IsKvader"));
            //Console.WriteLine("HasSkraldspandSkjuler: " + HttpContext.Session.GetString("HasSkraldspandSkjuler"));

            //Console.WriteLine("IsbrandteFuge: " + HttpContext.Session.GetString("IsbrandteFuge"));
            //Console.WriteLine("IsfladskaarenFuge: " + HttpContext.Session.GetString("IsfladskaarenFuge"));
            //Console.WriteLine("IsHamborgFuge: " + HttpContext.Session.GetString("IsHamborgFuge"));
            //Console.WriteLine("IsHulFuge: " + HttpContext.Session.GetString("IsHulFuge"));
            //Console.WriteLine("IsIndadkeletFuge: " + HttpContext.Session.GetString("IsIndadkeletFuge"));
            //Console.WriteLine("IsRygFuge: " + HttpContext.Session.GetString("IsRygFuge"));
            //Console.WriteLine("IsSkrabeFuge: " + HttpContext.Session.GetString("IsSkrabeFuge"));
            //Console.WriteLine("IsTilbageliggendeFuge: " + HttpContext.Session.GetString("IsTilbageliggendeFuge"));
            //Console.WriteLine("IsTrykketFuge: " + HttpContext.Session.GetString("IsTrykketFuge"));
            //Console.WriteLine("IsVandfaldsFuge: " + HttpContext.Session.GetString("IsVandfaldsFuge"));
            Console.WriteLine(Choices.AmountOfWindows);

            #endregion debuggin med CW

            return RedirectToPage("/Project/CreateProject");
        }

        public void OnGet()
        {
        }
    }
}