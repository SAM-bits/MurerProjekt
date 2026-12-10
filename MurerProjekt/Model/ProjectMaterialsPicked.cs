using System;
using System.Collections.Generic;
using System.Text;

namespace MurerProjekt.Model
{
    /// <summary>
    /// klassen er kun oprettet til at vise resultater fra DB , den viser materialer kun .
    /// </summary>
    public class ProjectMaterialsPicked
    {
        public int ProjectMaterialsPickedId { get; set; }
        public int ProjectHouseId { get; set; }
        public int MaterialsId { get; set; }

        public double Amount { get; set; }
        public double AmountKg { get; set; }
        public double PriceAmount { get; set; }
        public double PriceAmountKg { get; set; }
        public decimal MaterialPrice { get; set; }

        // strings
        public string Name { get; set; }

        public string ItemNumber { get; set; }
        public string Store { get; set; }

        public ProjectMaterialsPicked()
        {
        }

        public override string ToString()
        {
            return $"Projekt Id: {ProjectHouseId}\n" +
                   $"Materialle navn: {Name}\n" +
                   $"Butik: {Store}\n" +
                   $"Varernummber: {ItemNumber}\n" +
                   $"Antal: {Amount}\n" +
                   $"Pris: {PriceAmount}\n" +
                   $"Antal KG:{AmountKg}  \n" +
                   $"Pris KG: {PriceAmountKg}\n";
        }
    }
}