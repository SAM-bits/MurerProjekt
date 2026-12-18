using MurerProjekt.Enum;

namespace MurerProjekt.Model
{
    public class ProjectHouse
    {
        // indtastning information :
        public int ProjectHouseId { get; set; }

        public int ProjectHouseChoicesId { get; set; }

        private string _name;

        private double _lenghtOfHouse;

        private double _houseHeight;
        private double _houseOverallM2;

        //windows amount

        #region windows deminsions
        private double _amountOfWindowsM2;

        private double _amountOfDoorsM2;
        private double _amountOfWindowsForSaalBaenk;

        private double _windowsLenght1;
        private double _windowsLenght2;
        private double _windowsLenght3;
        private double _windowsLenght4;
        private double _windowsLenght5;
        private double _windowsLenght6;
        private double _windowsLenght7;
        private double _windowsLenght8;
        private double _windowsLenght9;
        private double _windowsLenght10;
        private double _windowsLenght11;
        private double _windowsLenght12;
        private double _windowsLenght13;
        private double _windowsLenght14;
        private double _windowsLenght15;
        private double _windowsLenght16;
        private double _windowsLenght17;
        private double _windowsLenght18;
        private double _windowsLenght19;
        private double _windowsLenght20;

        #endregion windows deminsions
        private double _amountSpidsOfGavl;

        private double _amountUdhaengGavl;

        private double _heightOfGavl;

        //fugning omkring vinduer

        private double _amountOfSojler;
        private double _heightOfSojler;

        #region

        #endregion

        //filts

        //kvaderhjørner

        /// <summary>
        /// antal hjørner som skal kobles til tillæget , husets højde skal divideres med 40cm for at få antal og skal ganges med tillæget pr hjørne.
        /// </summary>
        private double _amountOfHjorner;

        //fuge typer

        //overliggere

        private double _amountOfCarlsberg;

        private double _amountOfDoubleOverligger;

        //properties
        public string Name
        {
            get { return _name; }
            set
            {
                if (string.IsNullOrWhiteSpace(value) || value.Length < 1)
                {
                    throw new ArgumentException("Navnet på projektet skal være end 1 bogstave");
                }
                _name = value;
            }
        }

        public double HouseOverAllM2
        {
            get { return _houseOverallM2; }
            set
            {
                if (value < 0 || value > 1000)
                {
                    throw new ArgumentException("Kvadrat meter er ugyldigt. prøv igen");
                }
                _houseOverallM2 = value;
            }
        }

        public double HouseHeight
        {
            get { return _houseHeight; }
            set
            {
                if (value < 0 || value > 10)
                {
                    throw new ArgumentException("huset er for højt til opgaven , prøv igen.");
                }
                _houseHeight = value;
            }
        }

        public double LenghtOfHouse
        {
            get { return _lenghtOfHouse; }
            set
            {
                if (value < 0 || value > 10000)
                {
                    throw new ArgumentException("Det indtastet længende er ugyldigt");
                }
                _lenghtOfHouse = value;
            }
        }

        //windows
        #region

        public double AmountOfWindowsM2
        {
            get { return _amountOfWindowsM2; }
            set
            {
                if (value < 0 || value > 1000)
                {
                    throw new ArgumentException("Ugyldig antal , prøve under 100 !");
                }
                _amountOfWindowsM2 = value;
            }
        }

        public double AmountOfWindowsForSaalBaenk
        {
            get { return _amountOfWindowsForSaalBaenk; }
            set
            {
                if (value < 0 || value > 20)
                {
                    throw new ArgumentException("Max 20 vinduer , ved flere kontakt kundeservice.");
                }
                _amountOfWindowsForSaalBaenk = value;
            }
        }

        public double AmountOfDoorsM2
        {
            get { return _amountOfDoorsM2; }
            set
            {
                if (value < 0 || value > 1000)
                {
                    throw new ArgumentException("Ugyldig antal , prøve under 100 !");
                }
                _amountOfDoorsM2 = value;
            }
        }

        public double WindowsLenght1
        {
            get { return _windowsLenght1; }
            set { if (value < 0 || value > 5000) throw new ArgumentException("Ugyldig antal, prøv under 1000!"); _windowsLenght1 = value; }
        }

        public double WindowsLenght2
        {
            get { return _windowsLenght2; }
            set { if (value < 0 || value > 5000) throw new ArgumentException("Ugyldig antal, prøv under 1000!"); _windowsLenght2 = value; }
        }

        public double WindowsLenght3
        {
            get { return _windowsLenght3; }
            set { if (value < 0 || value > 5000) throw new ArgumentException("Ugyldig antal, prøv under 1000!"); _windowsLenght3 = value; }
        }

        public double WindowsLenght4
        {
            get { return _windowsLenght4; }
            set { if (value < 0 || value > 5000) throw new ArgumentException("Ugyldig antal, prøv under 1000!"); _windowsLenght4 = value; }
        }

        public double WindowsLenght5
        {
            get { return _windowsLenght5; }
            set { if (value < 0 || value > 5000) throw new ArgumentException("Ugyldig antal, prøv under 1000!"); _windowsLenght5 = value; }
        }

        public double WindowsLenght6
        {
            get { return _windowsLenght6; }
            set { if (value < 0 || value > 5000) throw new ArgumentException("Ugyldig antal, prøv under 1000!"); _windowsLenght6 = value; }
        }

        public double WindowsLenght7
        {
            get { return _windowsLenght7; }
            set { if (value < 0 || value > 5000) throw new ArgumentException("Ugyldig antal, prøv under 1000!"); _windowsLenght7 = value; }
        }

        public double WindowsLenght8
        {
            get { return _windowsLenght8; }
            set { if (value < 0 || value > 5000) throw new ArgumentException("Ugyldig antal, prøv under 1000!"); _windowsLenght8 = value; }
        }

        public double WindowsLenght9
        {
            get { return _windowsLenght9; }
            set { if (value < 0 || value > 5000) throw new ArgumentException("Ugyldig antal, prøv under 1000!"); _windowsLenght9 = value; }
        }

        public double WindowsLenght10
        {
            get { return _windowsLenght10; }
            set { if (value < 0 || value > 5000) throw new ArgumentException("Ugyldig antal, prøv under 1000!"); _windowsLenght10 = value; }
        }

        public double WindowsLenght11
        {
            get { return _windowsLenght11; }
            set { if (value < 0 || value > 5000) throw new ArgumentException("Ugyldig antal, prøv under 1000!"); _windowsLenght11 = value; }
        }

        public double WindowsLenght12
        {
            get { return _windowsLenght12; }
            set { if (value < 0 || value > 5000) throw new ArgumentException("Ugyldig antal, prøv under 1000!"); _windowsLenght12 = value; }
        }

        public double WindowsLenght13
        {
            get { return _windowsLenght13; }
            set { if (value < 0 || value > 5000) throw new ArgumentException("Ugyldig antal, prøv under 1000!"); _windowsLenght13 = value; }
        }

        public double WindowsLenght14
        {
            get { return _windowsLenght14; }
            set { if (value < 0 || value > 5000) throw new ArgumentException("Ugyldig antal, prøv under 1000!"); _windowsLenght14 = value; }
        }

        public double WindowsLenght15
        {
            get { return _windowsLenght15; }
            set { if (value < 0 || value > 5000) throw new ArgumentException("Ugyldig antal, prøv under 1000!"); _windowsLenght15 = value; }
        }

        public double WindowsLenght16
        {
            get { return _windowsLenght16; }
            set { if (value < 0 || value > 5000) throw new ArgumentException("Ugyldig antal, prøv under 1000!"); _windowsLenght16 = value; }
        }

        public double WindowsLenght17
        {
            get { return _windowsLenght17; }
            set { if (value < 0 || value > 5000) throw new ArgumentException("Ugyldig antal, prøv under 1000!"); _windowsLenght17 = value; }
        }

        public double WindowsLenght18
        {
            get { return _windowsLenght18; }
            set { if (value < 0 || value > 5000) throw new ArgumentException("Ugyldig antal, prøv under 1000!"); _windowsLenght18 = value; }
        }

        public double WindowsLenght19
        {
            get { return _windowsLenght19; }
            set { if (value < 0 || value > 5000) throw new ArgumentException("Ugyldig antal, prøv under 1000!"); _windowsLenght19 = value; }
        }

        public double WindowsLenght20
        {
            get { return _windowsLenght20; }
            set { if (value < 0 || value > 5000) throw new ArgumentException("Ugyldig antal, prøv under 1000!"); _windowsLenght20 = value; }
        }

        #endregion
        //Gavle

        public double AmountOfSpidsGavl
        {
            get { return _amountSpidsOfGavl; }
            set
            {
                if (value < 0 && value > 40)
                {
                    throw new ArgumentException("For mange gavle , prøv igen .");
                }

                _amountSpidsOfGavl = value;
            }
        }

        public double AmountOfUdhaengGavl
        {
            get { return _amountUdhaengGavl; }
            set
            {
                if (value < 0 && value > 40)
                {
                    throw new ArgumentException("For mange gavle , prøv igen .");
                }

                _amountUdhaengGavl = value;
            }
        }

        public double HeightOfGavl
        {
            get { return _heightOfGavl; }
            set
            {
                if (value < 0 && value > 10)
                {
                    throw new ArgumentException("For mange indtastet Carlsberg bjælkere , kontakt venlig firma.");
                }

                _heightOfGavl = value;
            }
        }

        //Søjler
        public double AmountOfSojler
        {
            get { return _amountOfSojler; }
            set
            {
                if (value < 0 && value > 20)
                {
                    throw new ArgumentException("For mange indtastet søjler , kontakt venlig kundeservice.");
                }

                _amountOfSojler = value;
            }
        }

        public double HeightOfSojler
        {
            get { return _heightOfSojler; }
            set
            {
                if (value < 0 && value > 5000)
                {
                    throw new ArgumentException("Søjle for højt , kontakt venlig kundeservice.");
                }

                _heightOfSojler = value;
            }
        }

        //Kvaderhjørner
        public double AmountOfHjorner
        {
            get { return _amountOfHjorner; }
            set
            {
                if (value < 0 && value > 100)
                {
                    throw new ArgumentException("For mange indtastet Kvaderhjørner , kontakt venlig firma.");
                }

                _amountOfHjorner = value;
            }
        }

        // overliggere
        public double AmountOfCarlsberg
        {
            get { return _amountOfCarlsberg; }
            set
            {
                if (value < 0 && value > 10)
                {
                    throw new ArgumentException("For mange indtastet Carlsberg bjælkere , kontakt venlig firma.");
                }

                _amountOfCarlsberg = value;
            }
        }

        public double AmountOfDoubleOverligger
        {
            get { return _amountOfDoubleOverligger; }
            set
            {
                if (value < 0 && value > 10)
                {
                    throw new ArgumentException("For mange indtastet Carlsberg bjælkere , kontakt venlig firma.");
                }

                _amountOfDoubleOverligger = value;
            }
        }

        //Gavle

        public ProjectHouse()
        {
        }

        public override string ToString()
        {
            return
                   $"Projekt Id : {ProjectHouseId}\n" +
                   $"Projekt valg Id : {ProjectHouseChoicesId}\n" +
                   $"Projekt navn : {Name}\n" +
                   $"Husets længende : {LenghtOfHouse} m \n" +
                   $"Husets areal: {HouseOverAllM2} m² \n" +
                   $"Vindues areal: {AmountOfWindowsM2} m²\n" +
                   $"Døre areal : {AmountOfDoorsM2} m² \n";
        }
    }
}