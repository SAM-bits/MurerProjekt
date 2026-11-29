using System;
using System.Collections.Generic;
using System.Text;

namespace MurerProjekt.Model
{
    public class ProjectMaterialsPicked
    {
        public int ProjectMaterialsPickedId { get; set; }
        public int ProjectHouseId { get; set; }
        public int MaterialsId { get; set; }

        public double AmountOfMaterials { get; set; }
        public double AmountOfMaterialsKg { get; set; }

        public ProjectMaterialsPicked()
        {
        }
    }
}