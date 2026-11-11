using MurerProjekt.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace MurerProjekt.Service
{
    public class AmountService
    {
        public readonly Amount _amount;

        public AmountService()
        {
        }

        //HouseOverAllM2 calculation

        //mursten
        public double AmountOfBrickByM2(Amount amount)
        {
            return Math.Round(amount.HouseOverAllM2 * 66);
        }

        //Mørtel
        public double GetAmountOfMortelByM2(Amount amount)
        {
            return amount.HouseOverAllM2 * 35 / 1000;
            // det er taget med de 5 pct spild
        }

        //cement
        public double GetAmountOfCementByM2(Amount amount)
        {
            return Math.Ceiling(amount.HouseOverAllM2 * 35 / 12.5 / 10);
        }

        /// Windows section

        public double GetAmountOfFalsIsoleringByDoorM2(Amount amount)
        {
            double result = amount.AmountOfDoorsM2 * 2.7 / 1.2;

            return Math.Ceiling(result);  //2.1 m2 dør skal give 4.7 tilbage
        }

        public double GetAmountOfFalsIsoleringByWindowsM2(Amount amount)
        {
            double result = amount.AmountOfWindowsM2 * 3.2 / 1.2;

            return Math.Ceiling(result);  //2.1 m2 vindue skal give 5,5
        }

        //tjær
        public double GetAmoutOfTjear300(Amount amount)
        {
            double result = amount.LenghtOfHouse / 2.2;
            return Math.Ceiling(result);
        }

        public double GetAmoutOfTjear600(Amount amount)
        {
            double result = amount.LenghtOfHouse / 4.4;
            return Math.Ceiling(result);
        }

        //house lenght calculation
        public double GetAmountOfMurerFolie(Amount amount)
        {
            return Math.Ceiling(amount.LenghtOfHouse / 47);
        }

        public double GetAmountOfMurerPap(Amount amount)
        {
            return Math.Ceiling(amount.LenghtOfHouse / 14);
        }

        public double GetAmountOfStudsVentil(Amount amount)
        {
            return Math.Round(amount.LenghtOfHouse * 0.96 / 2.6);
        }

        //værktøj slide dele
        public double GetAmountOfVaskeBreadderByM2(Amount amount)
        {
            return Math.Round(amount.HouseOverAllM2 * 66 / 800);
        }

        public double GetAmountOfPresenning40M2ByM2(Amount amount)
        {
            return Math.Ceiling(amount.HouseOverAllM2 * 66 / 80 / 4 / 40); // her ganger jeg med antal sten og presenning som er 40m2 i alt .
        }

        public double GetAmountOfAfdaekningPlastByM2(Amount amount)
        {
            double byDoorM2 = Math.Ceiling(amount.AmountOfDoorsM2 / 50);
            double byWindowM2 = Math.Ceiling(amount.AmountOfWindowsM2 / 50);
            return byDoorM2 + byWindowM2;
        }
    }
}