using Microsoft.Data.SqlClient;
using MurerProjekt.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace MurerProjekt.Repository
{
    public class AdditionRepo
    {
        public void CreateAddition(Addition addition)
        {
            DBConnector.ConnectToDB();
            string sqlComm = @" insert into Murer.Addition(AdditionId , AdditionPrice)
                                values (@AdditionId,@AdditionPrice)";
            SqlCommand cmd = new(sqlComm, DBConnector.sqlConnection);

            cmd.Parameters.AddWithValue(@"AdditionId", addition.AdditionId);
            cmd.Parameters.AddWithValue(@"AdditionPrice", addition.AdditionPrice);

            if (cmd.ExecuteNonQuery() > 0)
            {
                Console.WriteLine("Tillæg er oprettet.");
            }
            DBConnector.DisconnectToDB();
        }

        public List<Addition> ReadAll()
        {
            DBConnector.ConnectToDB();
            string sqlComm = @"select * from Murer.Addition";
            SqlCommand cmd = new(sqlComm, DBConnector.sqlConnection);

            SqlDataReader reader = cmd.ExecuteReader();

            List<Addition> emptyList = new();

            while (reader.Read())
            {
                Addition retur = new();
                retur.AdditionId = reader.GetString(0);
                retur.AdditionPrice = reader.GetDecimal(1);

                emptyList.Add(retur);
            }
            reader.Close();

            DBConnector.DisconnectToDB();
            return emptyList;
        }

        public decimal ReadByAdditionIdPriceOnly(int additionId)
        {
            DBConnector.ConnectToDB();
            string sqlComm = @"select Murer.Addition.Price from Murer.Addition
                                where AdditionId=@additionId";
            SqlCommand cmd = new(sqlComm, DBConnector.sqlConnection);

            cmd.Parameters.AddWithValue(@"additionId", additionId);
            SqlDataReader reader = cmd.ExecuteReader();

            decimal price = 0;
            if (reader.Read())
            {
                price = reader.GetDecimal(0);
            }

            reader.Close();

            DBConnector.DisconnectToDB();
            return price;
        }

        public double ReadAdditionById(int additionId)
        {
            DBConnector.ConnectToDB();
            string sqlComm = @"select Price from Murer.Addition
                                where AdditionId=@additionId";
            SqlCommand cmd = new(sqlComm, DBConnector.sqlConnection);

            cmd.Parameters.AddWithValue(@"additionId", additionId);
            SqlDataReader reader = cmd.ExecuteReader();

            double price = 0;
            if (reader.Read())
            {
                price = (double)reader.GetDecimal(0);
            }

            reader.Close();

            DBConnector.DisconnectToDB();
            return price;
        }

        public void UpdatePrice(Addition addition)
        {
            DBConnector.ConnectToDB();
            string sqlComm = @" update Murer.Addition
                                Set (AdditionPrice=@AdditionPrice)
                                where AdditionId=@AdditionId";
            SqlCommand cmd = new(sqlComm, DBConnector.sqlConnection);

            cmd.Parameters.AddWithValue(@"AdditionPrice", addition.AdditionPrice);
            cmd.Parameters.AddWithValue(@"AdditionId", addition.AdditionId);

            if (cmd.ExecuteNonQuery() > 0)
            {
                Console.WriteLine("Tillæg er updateret.");
            }
            DBConnector.DisconnectToDB();
        }

        public void RemoveAddition(Addition addition)
        {
            DBConnector.ConnectToDB();
            string sqlComm = @"Delete Murer.Addition where AdditionId=@AdditionId";
            SqlCommand cmd = new(sqlComm, DBConnector.sqlConnection);

            cmd.Parameters.AddWithValue(@"AdditionId", addition.AdditionId);

            if (cmd.ExecuteNonQuery() > 0)
            {
                Console.WriteLine("Tillæg er slettet.");
            }
            DBConnector.DisconnectToDB();
        }
    }
}