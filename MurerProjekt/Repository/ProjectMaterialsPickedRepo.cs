using Microsoft.Data.SqlClient;
using MurerProjekt.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace MurerProjekt.Repository
{
    public class ProjectMaterialsPickedRepo
    {
        // ikke i brug .
        public void CreateMaterialsPicked(ProjectMaterialsPicked picked)
        {
            DBConnector.ConnectToDB();

            string sqlComm = @"insert into Murer.ProjectMaterialsPicked (MaterialsId , ProjectHouseId)
                              values @MaterialsId , ProjectHouseId ";

            SqlCommand cmd = new(sqlComm, DBConnector.sqlConnection);
        }
    }
}