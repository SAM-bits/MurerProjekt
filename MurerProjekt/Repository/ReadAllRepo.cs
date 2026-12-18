using Microsoft.Data.SqlClient;
using MurerProjekt.Enum;
using MurerProjekt.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Text;

namespace MurerProjekt.Repository
{
    /// <summary>
    /// denne her repo læser brugerens tilvalgte materialer og tillæg.
    /// </summary>
    public class ReadAllRepo
    {
        /// <summary>
        /// Her vises det valgte materialer som brugeren har tilvalgt ,
        /// </summary>
        /// <param name="projectId"></param>
        /// <returns></returns>
        public List<ProjectMaterialsPicked> ReadPickMaterials(int? projectId)
        {
            DBConnector.ConnectToDB();

            string sqlComm = @" select

                                     Murer.Materials.Name as MaterialsName ,
                                     Murer.Materials.Store as Butik ,
                                     Murer.Materials.ItemNumber as ItemNumber ,
                                     Murer.ProjectMaterialsPicked.Amount as Antalstk ,
                                     Murer.ProjectMaterialsPicked.AmountKg as AntalKg ,
                                     Murer.Materials.Price as Price,
                                     SUM(Murer.Materials.Price * Murer.ProjectMaterialsPicked.Amount) AS TotalPriceAmount,
                                     SUM(Murer.Materials.Price * Murer.ProjectMaterialsPicked.AmountKg) AS TotalPriceAmountKg
                                     from Murer.ProjectMaterialsPicked
                                     inner join Murer.ProjectHouse on Murer.ProjectHouse.ProjectHouseId = Murer.ProjectMaterialsPicked.ProjectHouseId
                                     inner join Murer.Materials on Murer.Materials.MaterialsId = Murer.ProjectMaterialsPicked.MaterialsId
                                     where Murer.ProjectHouse.ProjectHouseId = @ProjectId

                                     group by
                                     Murer.ProjectMaterialsPicked.Amount,
                                     Murer.ProjectMaterialsPicked.AmountKg,
                                     Murer.Materials.Name,
                                     Murer.Materials.Store,
                                     Murer.Materials.ItemNumber,
                                     Murer.Materials.Price";

            SqlCommand cmd = new(sqlComm, DBConnector.sqlConnection);

            cmd.Parameters.AddWithValue(@"ProjectId", projectId);

            SqlDataReader reader = cmd.ExecuteReader();

            List<ProjectMaterialsPicked> emptyList = new();

            while (reader.Read())
            {
                ProjectMaterialsPicked materials = new();
                materials.Name = reader.GetString(0);
                materials.Store = reader.GetString(1);
                materials.ItemNumber = reader.GetString(2);
                materials.Amount = reader.GetDouble(3);
                materials.AmountKg = reader.GetDouble(4);
                materials.MaterialPrice = reader.GetDecimal(5);
                materials.PriceAmount = reader.GetDouble(6);
                materials.PriceAmountKg = reader.GetDouble(7);

                emptyList.Add(materials);
            }

            reader.Close();

            DBConnector.DisconnectToDB();

            return emptyList;
        }

        /// <summary>
        /// den her methode læser de faste tillæg .
        /// </summary>
        /// <param name="projectId"></param>
        /// <param name="choiceId"></param>
        /// <returns></returns>
        public List<AdditionRegister> ReadAdditionsRegister(int? projectId, int? choiceId)
        {
            DBConnector.ConnectToDB();

            string sqlComm = @" select Murer.Addition.name as Tillægs , Murer.Addition.Price as Pris from Murer.AdditionRegister
                                inner join Murer.Addition on Murer.AdditionRegister.AdditionId = Murer.Addition.AdditionId
                                where ProjectHouseChoicesId = @ProjectHouseChoicesId and ProjectHouseId = @ProjectHouseId";

            SqlCommand cmd = new(sqlComm, DBConnector.sqlConnection);

            cmd.Parameters.AddWithValue(@"ProjectHouseChoicesId", choiceId);
            cmd.Parameters.AddWithValue(@"ProjectHouseId", projectId);

            SqlDataReader reader = cmd.ExecuteReader();

            List<AdditionRegister> emptyList = new();

            while (reader.Read())
            {
                AdditionRegister materials = new();
                materials.Name = reader.GetString(0);
                materials.Price = reader.GetDecimal(1);

                emptyList.Add(materials);
            }

            reader.Close();

            DBConnector.DisconnectToDB();

            return emptyList;
        }

        /// <summary>
        /// den her methode læser tillæg som har flere antal . feksp. pr meter tillæg .
        /// </summary>
        /// <param name="projectId"></param>
        /// <param name="choiceId"></param>
        /// <returns></returns>
        public List<AdditionOnAmount> ReadAdditionOnAmount(int? projectId)
        {
            DBConnector.ConnectToDB();

            string sqlComm = @"  select Murer.Addition.Name as TillægNavn ,Murer.Addition.Price as Pris , Murer.AdditionOnAmount.Amount,Murer.AdditionOnAmount.Price from Murer.AdditionOnAmount
                                 inner join Murer.Addition on Murer.Addition.AdditionId = Murer.AdditionOnAmount.AdditionId
                                 where Murer.AdditionOnAmount.ProjectHouseId=@ProjectHouseId";

            SqlCommand cmd = new(sqlComm, DBConnector.sqlConnection);

            cmd.Parameters.AddWithValue(@"ProjectHouseId", projectId);

            SqlDataReader reader = cmd.ExecuteReader();

            List<AdditionOnAmount> emptyList = new();

            while (reader.Read())
            {
                AdditionOnAmount materials = new();
                materials.Name = reader.GetString(0);
                materials.AdditionPrice = reader.GetDecimal(1);
                materials.Amount = reader.GetDouble(2);
                materials.Price = reader.GetDecimal(3);

                emptyList.Add(materials);
            }

            reader.Close();

            DBConnector.DisconnectToDB();

            return emptyList;
        }

        public void DeleteProject(int projectId)
        {
            DBConnector.ConnectToDB();

            string sqlComm = @"     DELETE FROM Murer.ProjectMaterialsPicked
                                    WHERE ProjectHouseId = @projectId

                                    DELETE FROM Murer.AdditionOnAmount
                                    WHERE ProjectHouseId = @projectId

                                    DELETE FROM Murer.AdditionRegister
                                    WHERE ProjectHouseId = @projectId

                                    DELETE FROM Murer.ProjectHouse
                                    WHERE ProjectHouseId = @projectId";

            SqlCommand cmd = new(sqlComm, DBConnector.sqlConnection);

            cmd.Parameters.AddWithValue(@"projectId", projectId);

            if (cmd.ExecuteNonQuery() > 0)
            {
                Console.WriteLine("Projekt er blevet slettet.");
            }

            DBConnector.DisconnectToDB();
        }
    }
}