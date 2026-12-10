using System;
using System.Collections.Generic;
using System.Text;

namespace MurerProjekt.Model
{
    public class ProjectHouseChoices
    {
        // id
        public int ProjectHouseChoicesId { get; set; }

        //mortel type
        public bool IsBakkeMortel { get; set; }

        public bool IsFunktionsMortel { get; set; }

        // gavle
        public bool IsUdhaeng { get; set; }

        public bool HasGavl { get; set; }

        //isolering
        public bool IsKingSpan { get; set; }

        public bool IsGlasuld { get; set; }

        // andre
        public bool IsFugningDoorWindows { get; set; }

        public bool IsGesims { get; set; }
        public bool IsSojler { get; set; }
        public bool IsKvader { get; set; }
        public bool HasSkraldspandSkjuler { get; set; }

        // overligger og carlsberg
        public bool HasCarlsberg { get; set; }

        public bool HasDoubleOverLigger { get; set; }

        public bool HasEnkeltOverligger { get; set; }

        //såbænk
        public bool IsSkifer { get; set; }

        public bool IsRulleSkifte { get; set; }

        public int _amountOfWindows;

        //filt
        public bool IsFilt { get; set; }

        // Fugetyper
        public bool IsbrandteFuge { get; set; }

        public bool IsfladskaarenFuge { get; set; }
        public bool IsHamborgFuge { get; set; }
        public bool IsHulFuge { get; set; }
        public bool IsIndadkeletFuge { get; set; }
        public bool IsRygFuge { get; set; }
        public bool IsSkrabeFuge { get; set; }
        public bool IsTilbageliggendeFuge { get; set; }
        public bool IsTrykketFuge { get; set; }
        public bool IsVandfaldsFuge { get; set; }

        //forbandt
        public bool IsKrydsforbandt { get; set; }

        public bool IsLoberforbandt1 { get; set; }
        public bool IsLoberforbandt2 { get; set; }
        public bool Is1_4StensforbandtA { get; set; }
        public bool Is1_4StensforbandtB { get; set; }
        public bool Is1_2Stensforbandt { get; set; }
        public bool IsBlokforbandt { get; set; }

        // fugtspærre
        public bool IsMurpap { get; set; }

        public bool IsMurfolie { get; set; }

        //Hustype
        public bool IsParcelHus { get; set; }

        public bool IsBoksHus { get; set; }
        public bool IsEtageHus { get; set; }

        //binder
        public bool HasBinder { get; set; } = true;

        public bool BinderKingspan { get; set; }

        // falsisolering
        public bool IsFalsIsolering { get; set; }

        //kontakt firma
        public bool ContactFirma { get; set; }

        //oprydning
        public bool IsOprydning { get; set; }

        // Sokkel puds
        public bool IsSokkelPuds { get; set; }

        public int AmountOfWindows
        {
            get { return _amountOfWindows; }
            set
            {
                if (value > 20)
                {
                    Console.WriteLine("For mange vinuder max 20 . ");
                }
                _amountOfWindows = value;
            }
        }

        public ProjectHouseChoices()
        {
        }

        public override string ToString()
        {
            return

                            $"Har udhæng: {IsUdhaeng}\n" +
                            $"Har gavl: {HasGavl}\n" +
                            $"Har Kingspan: {IsKingSpan}\n" +
                            $"Har glasuld: {IsGlasuld}\n" +
                            $"Har fugning omkring døre og vinduer: {IsFugningDoorWindows}\n" +
                            $"Har gesims: {IsGesims}\n" +
                            $"Har søjler: {IsSojler}\n" +
                            $"Har kvader: {IsKvader}\n" +
                            $"Har skraldespandsskjuler: {HasSkraldspandSkjuler}\n" +
                            $"Har Carlsberg-bjælke: {HasCarlsberg}\n" +
                            $"Har skifer: {IsSkifer}\n" +
                            $"Har rulleskifte: {IsRulleSkifte}\n" +
                            $"Har filt: {IsFilt}\n" +

                            // Fugetyper
                            $"Bruger brændte fuge: {IsbrandteFuge}\n" +
                            $"Bruger fladskåret fuge: {IsfladskaarenFuge}\n" +
                            $"Bruger Hamborg fuge: {IsHamborgFuge}\n" +
                            $"Bruger hul fuge: {IsHulFuge}\n" +
                            $"Bruger indadkelet fuge: {IsIndadkeletFuge}\n" +
                            $"Bruger rygfuge: {IsRygFuge}\n" +
                            $"Bruger skrabefuge: {IsSkrabeFuge}\n" +
                            $"Bruger tilbageliggende fuge: {IsTilbageliggendeFuge}\n" +
                            $"Bruger trykket fuge: {IsTrykketFuge}\n" +
                            $"Bruger vandfaldsfuge: {IsVandfaldsFuge}\n" +

                            // Forbandt
                            $"Har krydsforbandt: {IsKrydsforbandt}\n" +
                            $"Har løberforbandt 1: {IsLoberforbandt1}\n" +
                            $"Har løberforbandt 2: {IsLoberforbandt2}\n" +
                            $"Har 1/4-stensforbandt A: {Is1_4StensforbandtA}\n" +
                            $"Har 1/4-stensforbandt B: {Is1_4StensforbandtB}\n" +
                            $"Har 1/2-stensforbandt: {Is1_2Stensforbandt}\n" +
                            $"Har blokforbandt: {IsBlokforbandt}\n" +

                            // Morteltyper
                            $"Bakkemørtel: {IsBakkeMortel}\n" +
                            $"Funktionsmørtel: {IsFunktionsMortel}";
        }
    }
}