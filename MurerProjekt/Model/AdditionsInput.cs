using System;
using System.Collections.Generic;
using System.Text;

namespace MurerProjekt.Model
{
    public class AdditionsInput
    {


        //hus type
        public bool IsParcelHus { get; set; }

        public bool IsBoksHus { get; set; }

        public bool IsEtageHus { get; set; }

        //Mursten

        //isolering Kingspan
        public bool IsKingspan { get; set; }

        //isolering Glasuld
        public bool IsGlasuld { get; set; }

        //fals isolering
        public bool IsFalsIsolering { get; set; }

        //public bool IsFalsIsoleringFalse { get; set; }

        //overlægger
        public int AmountOfDobbleOverlægger { get; set; }

        public int AmountOfEnkelOverlægger { get; set; }

        //sålbænk
        public bool IsSkifer { get; set; }

        public bool IsRulleSkifter { get; set; }

        //Ekstra arbejde
        public bool IsCleaned { get; set; }

        //Gavl tillæg
        public bool IsGavl { get; set; }

        public double AmountOfGavl { get; set; }

        //Sæjler tillæg
        public bool IsSojler { get; set; }

        public double AmountOfSojler { get; set; }

        //Gesims tillæg
        public bool IsGesims { get; set; }

        public double AmountOfGesims { get; set; }

        //filtsning tillæg
        public bool IsFilts { get; set; }

        //kvaderhjørne tillæg
        public bool IskvaderHjorner { get; set; }

        public double AmountOfkvaderHjorner { get; set; }

        //kvaderhjørne tillæg
        public bool IsTilbagelagtOpmuring { get; set; }

        public double AmountOfTilbagelagtOpmuring { get; set; }

        //fuge typer
        public bool IsbrandteFuge { get; set; }

        public bool IsfladskaarenFuge { get; set; }
        public bool IsHamborgFuge { get; set; }
        public bool IsHulfuge { get; set; }
        public bool IsIndadkeletFuge { get; set; }
        public bool IsRygFuge { get; set; }
        public bool IsSkrabeFuge { get; set; }
        public bool IsTilbageliggendeFuge { get; set; }
        public bool IsTrykketFuge { get; set; }
        public bool IsVandfaldsFuge { get; set; }
        public double AmountOfm2Fuge { get; set; }

        // filts
        public bool IsFiltsning { get; set; }

        //pudsning
        public bool IsSokkelPuds { get; set; }

        //Murfolie

        public double AmoutOfMurfolie { get; set; }
        public string? SelectedMurfolie { get; set; }


    }
}