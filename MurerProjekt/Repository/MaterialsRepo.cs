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

        public List<Materials> ReadItemNumber(string search)
        {
            DBConnector.ConnectToDB();

            string sqlComm = @"select MaterialsType,Name,ItemNumber,Price,Color,Lenght_mm,Width_mm,Height_mm,Weight_kg,Lamda,Store,AmountPerM2 from Murer.Materials where ItemNumber=@ItemNumber ";

            SqlCommand cmd = new(sqlComm, DBConnector.sqlConnection);

            cmd.Parameters.AddWithValue(@"ItemNumber", search);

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

        public List<Materials> ReadType(int id)
        {
            DBConnector.ConnectToDB();

            string sqlComm = @"select MaterialsType,Name,ItemNumber,Price,Color,Lenght_mm,Width_mm,Height_mm,Weight_kg,Lamda,Store,AmountPerM2 from Murer.Materials where MaterialsType=@MaterialsType ";

            SqlCommand cmd = new(sqlComm, DBConnector.sqlConnection);

            cmd.Parameters.AddWithValue(@"MaterialsType", id);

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
    }
}