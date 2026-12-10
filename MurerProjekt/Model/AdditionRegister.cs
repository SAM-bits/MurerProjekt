using System;
using System.Collections.Generic;
using System.Text;

namespace MurerProjekt.Model
{
    public class AdditionRegister
    {
        public int AdditionRegisterId { get; set; }
        public int ProjectHouseChoicesId { get; set; }
        public int ProjectHouseId { get; set; }
        public int AdditionId { get; set; }

        //string
        public string Name { get; set; }

        //double
        public decimal Price { get; set; }

        public AdditionRegister()
        {
        }

        public override string ToString()
        {
            return
                $"Tillægs registerings id: {AdditionRegisterId}\n" +
                $"Projekt valg id: {ProjectHouseChoicesId}\n" +
                $"Projekt id: {ProjectHouseId}\n" +
                $"Tillægs Id: {AdditionId}\n" +
                $"Tillægs navn: {Name}\n" +
                $"Tillægs pris: {Price}\n";
        }
    }
}