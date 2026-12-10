using Microsoft.Data.SqlClient;
using MurerProjekt.Model;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace MurerProjekt.Repository
{
    //public class AdditionRegisterRepo
    //{
    //    public void Create(AdditionRegister register)
    //    {
    //        DBConnector.ConnectToDB();
    //        string sqlComm = @" insert into Murer.AdditionRegister (AmountRegisterId,AdditionId)
    //                            values (@AmountRegisterId , @AdditionId)";

    //        SqlCommand cmd = new(sqlComm, DBConnector.sqlConnection);

    //        cmd.Parameters.AddWithValue(@"AmountRegisterId", register.AmountRegisterId);
    //        cmd.Parameters.AddWithValue(@"AdditionId", register.AdditionId);

    //        if (cmd.ExecuteNonQuery() > 0)
    //        {
    //            Console.WriteLine("Tillæg er tilføjet til projektet");
    //        }

    //        DBConnector.DisconnectToDB();
    //    }

    //    public List<AdditionRegister> Read(AdditionRegister register)
    //    {
    //        DBConnector.ConnectToDB();
    //        string sqlComm = @"select * from Murer.AdditionRegister";

    //        SqlCommand cmd = new(sqlComm, DBConnector.sqlConnection);

    //        SqlDataReader reader = cmd.ExecuteReader();

    //        List<AdditionRegister> returnList = new();
    //        while (reader.Read())
    //        {
    //            AdditionRegister additionRegister = new();

    //            additionRegister.AdditionRegisterId = reader.GetInt32(0);
    //            additionRegister.AmountRegisterId = reader.GetInt32(1);
    //            additionRegister.AdditionId = reader.GetString(2);
    //            returnList.Add(additionRegister);
    //        }
    //        reader.Close();

    //        DBConnector.DisconnectToDB();

    //        return returnList;
    //    }

    //    public void Update(AdditionRegister register)
    //    {
    //        DBConnector.ConnectToDB();
    //        string sqlComm = @" update Murer.AdditionRegister (AmountRegisterId,AdditionId)
    //                            set (AmountRegisterId=@AmountRegisterId ,AdditionId= @AdditionId)";

    //        SqlCommand cmd = new(sqlComm, DBConnector.sqlConnection);

    //        cmd.Parameters.AddWithValue(@"AmountRegisterId", register.AmountRegisterId);
    //        cmd.Parameters.AddWithValue(@"AdditionId", register.AdditionId);

    //        if (cmd.ExecuteNonQuery() > 0)
    //        {
    //            Console.WriteLine("Tillæg opdateret.");
    //        }

    //        DBConnector.DisconnectToDB();
    //    }
    //    public void Remove(AdditionRegister register)
    //    {
    //        DBConnector.ConnectToDB();
    //        string sqlComm = @" delete Murer.AdditionRegister
    //                          where AdditionRegisterId=@AdditionRegisterId";

    //        SqlCommand cmd = new(sqlComm, DBConnector.sqlConnection);

    //        cmd.Parameters.AddWithValue(@"AmountRegisterId", register.AmountRegisterId);

    //        if (cmd.ExecuteNonQuery() > 0)
    //        {
    //            Console.WriteLine("Tillæg er slettet..");
    //        }

    //        DBConnector.DisconnectToDB();
    //    }
    //}
}