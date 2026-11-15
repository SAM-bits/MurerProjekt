using MurerProjekt.Enum;

namespace MurerProjekt.Model
{
    public class ProjectHouse
    {
        // indtastning information :
        public int ProjectHouseId { get; set; }

        private string _name;

        private double _lenghtOfHouse;
        private double _houseHeight;
        private double _houseOverallM2;
        private double _amountOfWindowsM2;
        private double _amountOfDoorsM2;
        private double _amountOfWindowsForSaalBaenk;
        public double _amountOfGavl;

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
                if (value < 0 || value > 2000)
                {
                    throw new ArgumentException("Det indtastet længende er ugyldigt");
                }
                _lenghtOfHouse = value;
            }
        }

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
                if (value < 0 || value > 100)
                {
                    throw new ArgumentException("Ugyldig antal , prøve under 100 !");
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

        public double AmountOfGavl
        {
            get { return _amountOfGavl; }
            set
            {
                if (value < 0 && value > 40)
                {
                    throw new ArgumentException("For mange gavle , prøv igen .");
                }

                _amountOfGavl = value;
            }
        }

        public ProjectHouse()
        {
        }

        public override string ToString()
        {
            return
                   $"Projekt Id : {ProjectHouseId}\n" +
                   $"Projekt navn : {Name}\n" +
                   $"Husets længende : {LenghtOfHouse} m \n" +
                   $"Husets areal: {HouseOverAllM2} m² \n" +
                   $"Vindues areal: {AmountOfWindowsM2} m²\n" +
                   $"Døre areal : {AmountOfDoorsM2} m² \n";
        }
    }
}