using MurerProjekt.Enum;

namespace MurerProjekt.Model
{
    public class Amount
    {
        // indtastning information :
        public string _projectName;

        public double _lenghtOfHouse;
        public double _houseOverallM2;
        public double _amountOfWindowsM2;
        public double _amountOfDoorsM2;
        public double _amountOfIsoByM2;
        public double _amountOfFilts;

        private MaterialsType _materialsType;

        public double AmountOfIsoByM2
        {
            get { return _amountOfIsoByM2; }
            set

            {
                if (value < 0 || value > 350000)
                {
                    throw new ArgumentException("ugylidg tal , prøv igen .");
                }

                _amountOfIsoByM2 = value;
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

        public MaterialsType MaterialsType
        {
            get { return _materialsType; }
            set { _materialsType = value; }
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

        public double AmountOfFilts
        {
            get { return _amountOfFilts; }
            set
            {
                if (value < 0 || value > 10000)
                {
                    throw new ArgumentException("Ugyldig antal , prøve under 10000 !");
                }
                _amountOfFilts = value;
            }
        }

        public Amount()
        {
        }
    }
}