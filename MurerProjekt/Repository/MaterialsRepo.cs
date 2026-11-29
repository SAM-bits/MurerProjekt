using Microsoft.Data.SqlClient;
using MurerProjekt.Enum;
using MurerProjekt.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace MurerProjekt.Repository
{
    public class MaterialsRepo
    {
        public void CreateMaterials(Materials materials)
        {
            DBConnector.ConnectToDB();

            string sqlComm = @"Insert into Murer.Materials (MaterialsType,Name,ItemNumber,Price,Color,Lenght_mm,Width_mm,Height_mm,Weight_kg,Lamda,Store,AmountPerM2)
                                                    values (@MaterialsType,@Name,@ItemNumber,@Price,@Color,@Lenght_mm,@Width_mm,@Height_mm,@Weight_kg,@Lamda,@Store,@AmountPerM2)";

            SqlCommand cmd = new(sqlComm, DBConnector.sqlConnection);

            cmd.Parameters.AddWithValue(@"MaterialsType", materials.MaterialType);
            cmd.Parameters.AddWithValue(@"Name", materials.Name);
            cmd.Parameters.AddWithValue(@"ItemNumber", materials.ItemNumber);
            cmd.Parameters.AddWithValue(@"Price", materials.Price);
            cmd.Parameters.AddWithValue(@"Color", materials.Color);
            cmd.Parameters.AddWithValue(@"Lenght_mm", materials.Length_mm);
            cmd.Parameters.AddWithValue(@"Width_mm", materials.Width_mm);
            cmd.Parameters.AddWithValue(@"Height_mm", materials.Height_mm);
            cmd.Parameters.AddWithValue(@"Weight_kg", materials.Weight_KG);
            cmd.Parameters.AddWithValue(@"Lamda", materials.Lambda);
            cmd.Parameters.AddWithValue(@"Store", materials.Store);
            cmd.Parameters.AddWithValue(@"AmountPerM2", materials.AmountPerM2);

            Console.WriteLine(materials.MaterialType);
            Console.WriteLine(materials.Name);
            Console.WriteLine(materials.ItemNumber);
            Console.WriteLine(materials.Price);
            Console.WriteLine(materials.Color);
            Console.WriteLine(materials.Length_mm);
            Console.WriteLine(materials.Width_mm);
            Console.WriteLine(materials.Width_mm);
            Console.WriteLine(materials.Height_mm);
            Console.WriteLine(materials.Weight_KG);
            Console.WriteLine(materials.Lambda);
            Console.WriteLine(materials.Store);
            Console.WriteLine(materials.AmountPerM2);

            if (cmd.ExecuteNonQuery() > 0)
            {
                Console.WriteLine("Materialle er oprettet!");
            }
            DBConnector.DisconnectToDB();
        }

        public List<Materials> ReadMaterialsByProject(Materials item)
        {
            DBConnector.ConnectToDB();

            string sqlComm = @" Select * from Materials
                            where ItemNumber = @item";

            SqlCommand cmd = new(sqlComm, DBConnector.sqlConnection);

            cmd.Parameters.AddWithValue(@"ItemNumber", item.ItemNumber);

            SqlDataReader reader = cmd.ExecuteReader();

            List<Materials> emptyList = new();

            while (reader.Read())
            {
                Materials materials = new();
                materials.MaterialType = (MaterialsType)reader.GetInt32(0);
                materials.Name = reader.GetString(1);
                materials.ItemNumber = reader.GetString(2);
                materials.Price = reader.GetDecimal(3);
                materials.Color = reader.GetString(4);
                materials.Length_mm = reader.GetFloat(5);
                materials.Width_mm = reader.GetFloat(6);
                materials.Height_mm = reader.GetFloat(7);
                materials.Weight_KG = reader.GetFloat(8);
                materials.Lambda = reader.GetFloat(9);
                materials.Store = reader.GetString(10);
                materials.AmountPerM2 = reader.GetFloat(11);

                emptyList.Add(materials);
            }

            reader.Close();

            DBConnector.DisconnectToDB();

            return emptyList;
        }

        /// <summary>
        /// den her methode har jeg lavet til at vise materialer valg udfra det angivet mål , jeg ved ikke helt om between materials fungere med andre ting men indtil videre fungere det .
        /// jeg skal dog være opmærksom på at i min OnPost er det der jeg skal selv skrive materiallerType altså bewteen.
        /// </summary>
        /// <param name="materialTypeFra"></param>
        /// <param name="materialTypeTil"></param>
        /// <param name="projectId"></param>
        /// <returns></returns>
        public List<Materials> ReadAutoPlacedMaterials(int materialTypeFra, int materialTypeTil, int? projectId)
        {
            DBConnector.ConnectToDB();

            string sqlComm = @"SELECT
                                Murer.Materials.MaterialsId as Matid ,
                                Murer.Materials.MaterialsType as MatType ,
                                Murer.Materials.Name as Name ,
                                Murer.Materials.ItemNumber as ItemNumber ,
                                Murer.Materials.Price as Price ,
                                Murer.Materials.Color as Color ,
                                Murer.Materials.Lenght_mm as Lenght ,
                                Murer.Materials.Width_mm as width ,
                                Murer.Materials.Height_mm as Height,
                                Murer.Materials.Weight_KG as Kg,
                                Murer.Materials.Lamda as Lambda,
                                Murer.Materials.Store as Store,
                                Murer.Materials.AmountPerM2 as Store,
                                Amount

                                FROM Murer.ProjectMaterialsPicked
                                inner join Murer.Materials on Murer.ProjectMaterialsPicked.MaterialsId = Murer.Materials.MaterialsId
                                WHERE Murer.Materials.MaterialsType BETWEEN 17 AND 23 and ProjectHouseId = 1
                                group by

                                Murer.Materials.MaterialsId,
                                Murer.Materials.MaterialsType,
                                Murer.Materials.Name,
                                Murer.Materials.ItemNumber,
                                Murer.Materials.Price,
                                Murer.Materials.Color,
                                Murer.Materials.Lenght_mm,
                                Murer.Materials.Width_mm,
                                Murer.Materials.Height_mm,
                                Murer.Materials.Weight_KG,
                                Murer.Materials.Lamda,
                                Murer.Materials.Store,
                                Murer.Materials.AmountPerM2,
                                Amount";

            SqlCommand cmd = new(sqlComm, DBConnector.sqlConnection);

            cmd.Parameters.AddWithValue(@"materialTypeFra", materialTypeFra);
            cmd.Parameters.AddWithValue(@"materialTypeTil", materialTypeTil);

            SqlDataReader reader = cmd.ExecuteReader();

            List<Materials> emptyList = new();

            while (reader.Read())
            {
                Materials materials = new();

                materials.MaterialId = reader.GetInt32(0);
                materials.MaterialType = (MaterialsType)reader.GetInt32(1);
                materials.Name = reader.GetString(2);
                materials.ItemNumber = reader.GetString(3);
                materials.Price = reader.GetDecimal(4);
                materials.Color = reader.GetString(5);
                materials.Length_mm = reader.GetFloat(6);
                materials.Width_mm = reader.GetFloat(7);
                materials.Height_mm = reader.GetFloat(8);
                materials.Weight_KG = reader.GetFloat(9);
                materials.Lambda = reader.GetFloat(10);
                materials.Store = reader.GetString(11);
                materials.AmountPerM2 = reader.GetFloat(12);
                materials.AmountReserved = reader.GetDouble(13);

                emptyList.Add(materials);
            }

            reader.Close();

            DBConnector.DisconnectToDB();

            return emptyList;
        }

        /// <summary>
        /// den henter item udefra Materialle id .
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        public List<Materials> ReadMaterialId(int materialsId)
        {
            DBConnector.ConnectToDB();

            string sqlComm = @"select MaterialsType,Name,ItemNumber,Price,Color,Lenght_mm,Width_mm,Height_mm,Weight_kg,Lamda,Store,AmountPerM2,MaterialsId from Murer.Materials where MaterialsId=@MaterialsId ";

            SqlCommand cmd = new(sqlComm, DBConnector.sqlConnection);

            cmd.Parameters.AddWithValue(@"MaterialsId", materialsId);

            SqlDataReader reader = cmd.ExecuteReader();

            List<Materials> emptyList = new();

            while (reader.Read())
            {
                Materials materials = new();
                materials.MaterialType = (MaterialsType)reader.GetInt32(0);
                materials.Name = reader.GetString(1);
                materials.ItemNumber = reader.GetString(2);
                materials.Price = reader.GetDecimal(3);
                materials.Color = reader.GetString(4);
                materials.Length_mm = reader.GetFloat(5);
                materials.Width_mm = reader.GetFloat(6);
                materials.Height_mm = reader.GetFloat(7);
                materials.Weight_KG = reader.GetFloat(8);
                materials.Lambda = reader.GetFloat(9);
                materials.Store = reader.GetString(10);
                materials.AmountPerM2 = reader.GetFloat(11);
                materials.MaterialId = reader.GetInt32(12);

                emptyList.Add(materials);
            }

            reader.Close();

            DBConnector.DisconnectToDB();

            return emptyList;
        }

        /// <summary>
        /// den søger efter materiallertype , den bliver brugt til foreach i razor page for at gennemløbe listen med alle materialer som har den type.
        /// </summary>
        /// <param name="materialType"></param>
        /// <returns></returns>
        public List<Materials> ReadType(int materialType)
        {
            DBConnector.ConnectToDB();

            string sqlComm = @"select MaterialsType,Name,ItemNumber,Price,Color,Lenght_mm,Width_mm,Height_mm,Weight_kg,Lamda,Store,AmountPerM2,MaterialsId from Murer.Materials where MaterialsType=@MaterialsType ";

            SqlCommand cmd = new(sqlComm, DBConnector.sqlConnection);

            cmd.Parameters.AddWithValue(@"MaterialsType", materialType);

            SqlDataReader reader = cmd.ExecuteReader();

            List<Materials> emptyList = new();

            while (reader.Read())
            {
                Materials materials = new();
                materials.MaterialType = (MaterialsType)reader.GetInt32(0);
                materials.Name = reader.GetString(1);
                materials.ItemNumber = reader.GetString(2);
                materials.Price = reader.GetDecimal(3);
                materials.Color = reader.GetString(4);
                materials.Length_mm = reader.GetFloat(5);
                materials.Width_mm = reader.GetFloat(6);
                materials.Height_mm = reader.GetFloat(7);
                materials.Weight_KG = reader.GetFloat(8);
                materials.Lambda = reader.GetFloat(9);
                materials.Store = reader.GetString(10);
                materials.AmountPerM2 = reader.GetFloat(11);
                materials.MaterialId = reader.GetInt32(12);

                emptyList.Add(materials);
            }

            reader.Close();

            DBConnector.DisconnectToDB();

            return emptyList;
        }
    }
}