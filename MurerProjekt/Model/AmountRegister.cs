using System;
using System.Collections.Generic;
using System.Text;

namespace MurerProjekt.Model
{
    public class AmountRegister
    {
        // id til fk .
        public int AmountRegisterId { get; set; }

        public int ProjectHouseId { get; set; }

        //mursten
        public double BrickAmount { get; set; }

        public double BrickPrice { get; set; }

        public double FunktionsMortelPrice { get; set; }

        public double FunktionsMortelAmount { get; set; }

        public AmountRegister()
        {
        }

        public override string ToString()
        {
            return
                $"Antal mursten : {BrickAmount}" +
                $"Antal mursten : {BrickPrice}";
        }
    }
}