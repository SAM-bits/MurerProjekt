using System;
using System.Collections.Generic;
using System.Text;

namespace MurerProjekt.Model
{
    public class AdditionOnAmount
    {
        //int
        public int AdditionOnAmountId { get; set; }

        public int ProjectHouseId { get; set; }
        public int AdditionId { get; set; }

        //decimals
        public decimal Price { get; set; }

        public decimal AdditionPrice { get; set; }

        //string
        public string Name { get; set; }

        //double
        public double Amount { get; set; }

        public AdditionOnAmount()
        {
        }

        public override string ToString()
        {
            return
                $"Tillægs pr antal id: {AdditionOnAmountId}\n" +
                $"Projekt id: {ProjectHouseId}\n" +
                $"Tillægs id: {AdditionId}\n" +
                $"Tillægs navn : {Name}\n" +
                $"Tillægs pris : {AdditionPrice}\n" +
                $"Antal: {Amount}\n" +
                $"Pris: {Price}\n";
        }
    }
}