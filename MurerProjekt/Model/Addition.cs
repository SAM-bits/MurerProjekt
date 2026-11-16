using System;
using System.Collections.Generic;
using System.Text;

namespace MurerProjekt.Model
{
    public class Addition
    {
        private string _additionId;
        private decimal _additionPrice;


        public string AdditionId
        {
            get { return _additionId; }
            set
            {
                if (string.IsNullOrWhiteSpace(value) && value.Length < 3)
                {
                    throw new ArgumentException("indtast mere end 3 bogstaver");
                }
                _additionId = value;
            }
        }

        public decimal AdditionPrice
        {
            get { return _additionPrice; }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("Beløbet er ukorrekt. prøv igen!");
                }
                _additionPrice = value;
            }
        }

        public Addition()
        {
        }

        public override string ToString()
        {
            return $"Tillægs navn : {AdditionId}"+
                   $"Tillægs navn : {AdditionPrice}";
        }
    }
}