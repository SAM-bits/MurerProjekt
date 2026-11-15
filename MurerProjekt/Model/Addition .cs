using System;
using System.Collections.Generic;
using System.Text;

namespace MurerProjekt.Model
{
    public class Addition
    {
        public int AdditionId { get; set; }
        public int ProjectHouseId { get; set; }

        public double ParcelHus { get; set; }
        public double BoksHusTillaeg { get; set; }
        public double EtageHusTillaeg { get; set; }
        public double Stilladstillaeg { get; set; }

        // overlaeggere
        public double DobbelOverlaegger { get; set; }

        public double EnkeltOverlaegger { get; set; }

        // saalbaenke
        public double SaalbaenkSkiferPrMeter { get; set; }

        public double SaalbaenkOpmuringPrMeter { get; set; }

        // opsaetninger
        public double FalsIsolering { get; set; }

        public double OprydningTillaeg { get; set; }

        // opmurings moertel
        public double BakkeMoertelOpmuringTillaeg { get; set; }

        // opmurings tillaeg
        public double GavlTillaeg { get; set; }

        public double SojleTillaeg { get; set; }
        public double Gesims { get; set; }
        public double Filtsning { get; set; }
        public double KvaderHjorner { get; set; }
        public double TilbagelagtOpmuring { get; set; }

        // fuge typer
        public double BraendteFuge { get; set; }

        public double FladskaarenFuge { get; set; }
        public double HamborgFuge { get; set; }
        public double Hulfuge { get; set; }
        public double IndadkeletFuge { get; set; }
        public double RygFuge { get; set; }
        public double SkrabeFuge { get; set; }
        public double TilbageliggendeFuge { get; set; }
        public double TrykketFuge { get; set; }
        public double VandfaldsFuge { get; set; }

        // ekstra arbejde
        public double Binder { get; set; }

        public double BinderKingspan { get; set; }

        // puds arbejde
        public double PudsningSokkelPrMeter { get; set; }

        // kingspan
        public double OpSaetningAfKingspan { get; set; }

        public double OpSaetningAfKingspanBinder { get; set; }

        // isolering glasuld
        public double Glasuld { get; set; }

        public Addition()
        {
        }
    }
}