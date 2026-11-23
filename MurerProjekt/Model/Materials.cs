using MurerProjekt.Enum;
using System;
using System.Collections.Generic;
using System.Text;

namespace MurerProjekt.Model
{
    public class Materials
    {
        public int MaterialId { get; set; }
        public MaterialsType MaterialType { get; set; }
        public string _name;
        public string _itemNumber;
        public decimal _price;
        public string _color;
        public double _lenght_mm;
        public double _width_mm;
        public double _height_mm;
        public double _weight;
        public double _lamda;
        public string _store;
        public double _amountPerM2;

        //Double
        public double Lambda
        {
            get { return _lamda; }
            set
            {
                if (value < 0 || value > 100 || value == null)
                {
                    _lamda = 0;
                }
                else
                {
                    _lamda = value;
                }
            }
        }

        public double Weight_KG
        {
            get { return _weight; }
            set
            {
                if (value < 0 || value > 5000)
                {
                    _weight = 0;
                }
                else
                {
                    _weight = value;
                }
            }
        }

        public double Width_mm
        {
            get { return _width_mm; }
            set
            {
                if (value < 0 || value > 10000000)
                {
                    _width_mm = 0;
                }
                else
                {
                    _width_mm = value;
                }
            }
        }

        public double Height_mm
        {
            get { return _height_mm; }
            set
            {
                if (value < 0 || value > 10000000)
                {
                    _height_mm = 0;
                }
                else
                {
                    _height_mm = value;
                }
            }
        }

        public double Length_mm
        {
            get { return _lenght_mm; }
            set
            {
                if (value < 0 || value > 10000000)
                {
                    _lenght_mm = 0;
                }
                else
                {
                    _lenght_mm = value;
                }
            }
        }

        public decimal Price
        {
            get { return _price; }
            set
            {
                if (value < 0 || value > 10000000)
                {
                    throw new ArgumentException("out put is out of range . ");
                }
                _price = value;
            }
        }

        public double AmountPerM2
        {
            get { return _amountPerM2; }
            set
            {
                if (value < 0)
                {
                    _amountPerM2 = 0;
                }
                else
                {
                    _amountPerM2 = value;
                }
            }
        }

        // String
        public string Name
        {
            get { return _name; }
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    _name = "Produkt navn ikke angivet!.";
                }
                else
                {
                    _name = value;
                }
            }
        }

        public string ItemNumber
        {
            get { return _itemNumber; }
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    _itemNumber = "varer nummer ikke angivet!.";
                }
                else
                {
                    _itemNumber = value;
                }
            }
        }

        public string Store
        {
            get { return _store; }
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    _store = "Butik ikke angivet";
                }
                else
                {
                    _store = value;
                }
            }
        }

        public string Color
        {
            get { return _color; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    _color = "Farven er ikke angivet";
                }
                else
                {
                    _color = value;
                }
            }
        }

        //constructor
        public Materials()
        {
        }

        public override string ToString()
        {
            //string name = "";
            //string itemNumber = "";
            //string color = "";
            //string store = "";
            //double length_mm = 0;
            //double width_mm = 0;
            //double height_mm = Height_mm;
            //double lambda = 0;
            //decimal price = 0;
            //double amountPerM2 = 0;
            //double weight_KG = 0;

            //if (Name.Length > 0)
            //{
            //    name = Name;
            //}

            //if (ItemNumber.Length > 0)
            //{
            //    itemNumber = ItemNumber;
            //}

            //if (Length_mm > 0)
            //{
            //    length_mm = Length_mm;
            //}

            //if (Width_mm > 1)
            //{
            //    width_mm = Width_mm;
            //}

            //if (height_mm > 0)
            //{
            //    height_mm = Height_mm;
            //}

            //if (Lambda > 0)
            //{
            //    lambda = Lambda;
            //}

            //if (Price > 0)
            //{
            //    price = Price;
            //}

            //if (Color.Length > 0)
            //{
            //    color = Color;
            //}

            //if (Store.Length > 0)
            //{
            //    store = Store;
            //}

            //if (AmountPerM2 > 0)
            //{
            //    amountPerM2 = AmountPerM2;
            //}

            //if (Weight_KG > 1)
            //{
            //    weight_KG = Weight_KG;
            //}

            return

                $"Navn : {Name}\n" +
                $"Varenummer : {ItemNumber}\n" +
                $"Længde : {Length_mm}\n" +
                $"Bredde : {Width_mm}\n" +
                $"Dybde : {Height_mm}\n" +
                $"Lambda Værdi : {Lambda} W/m.K \n" +
                $"Pris : {Price}\n" +
                $"Farve : {Color}\n" +
                $"Butik : {Store}\n" +
                $"Antal m² pr enhed : {AmountPerM2}\n" +
                $"Vægt : {Weight_KG} KG \n";

            //return

            //    $"Navn : {name}\n" +
            //    $"Varenummer : {itemNumber}\n" +
            //    $"Længde : {length_mm}\n" +
            //    $"Bredde : {width_mm}\n" +
            //    $"Dybde : {height_mm}\n" +
            //    $"Lambda Værdi : {lambda} W/m.K \n" +
            //    $"Pris : {price}\n" +
            //    $"Farve : {color}\n" +
            //    $"Butik : {store}\n" +
            //    $"Antal m² pr enhed : {amountPerM2}\n" +
            //    $"Vægt : {weight_KG} KG \n";
        }
    }
}