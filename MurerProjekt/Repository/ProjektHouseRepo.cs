using Microsoft.Data.SqlClient;
using MurerProjekt.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace MurerProjekt.Repository
{
    public class ProjektHouseRepo
    {
        public int CreateProjekt(ProjectHouse project, int? personId, int? projectChoicesId)
        {
            DBConnector.ConnectToDB();

            string sqlComm = @"Insert into Murer.ProjectHouse (
                            Name,
                            LenghtOfHouse,
                            HouseOverallM2,
                            AmountOfWindowsM2,
                            AmountOfDoorsM2,
                            PersonId,

                            HouseHeight,
                            AmountWindowSaalBaenk,
                            AmountOfSpidsGavl,
                            AmountOfUdhaengGavl,
                            HeightOfGavl,
                            AmountOfSojler,
                            AmountOfHjorner,
                            AmountOfCarlsberg,
                            AmountOfDoubleOverligger,
                            HeightOfSojler,
                            WindowsLenght1,
                            WindowsLenght2,
                            WindowsLenght3,
                            WindowsLenght4,
                            WindowsLenght5,
                            WindowsLenght6,
                            WindowsLenght7,
                            WindowsLenght8,
                            WindowsLenght9,
                            WindowsLenght10,
                            WindowsLenght11,
                            WindowsLenght12,
                            WindowsLenght13,
                            WindowsLenght14,
                            WindowsLenght15,
                            WindowsLenght16,
                            WindowsLenght17,
                            WindowsLenght18,
                            WindowsLenght19,
                            WindowsLenght20,
                            ProjectHouseChoicesId )

                            Output inserted.ProjectHouseId

                            values (
                            @Name,
                            @LenghtOfHouse,
                            @HouseOverallM2,
                            @AmountOfWindowsM2,
                            @AmountOfDoorsM2,
                            @PersonId,

                            @HouseHeight,
                            @AmountWindowSaalBaenk,
                            @AmountOfSpidsGavl,
                            @AmountOfUdhaengGavl,
                            @HeightOfGavl,
                            @AmountOfSojler,
                            @AmountOfHjorner,
                            @AmountOfCarlsberg,
                            @AmountOfDoubleOverligger,
                            @HeightOfSojler,
                            @WindowsLenght1,
                            @WindowsLenght2,
                            @WindowsLenght3,
                            @WindowsLenght4,
                            @WindowsLenght5,
                            @WindowsLenght6,
                            @WindowsLenght7,
                            @WindowsLenght8,
                            @WindowsLenght9,
                            @WindowsLenght10,
                            @WindowsLenght11,
                            @WindowsLenght12,
                            @WindowsLenght13,
                            @WindowsLenght14,
                            @WindowsLenght15,
                            @WindowsLenght16,
                            @WindowsLenght17,
                            @WindowsLenght18,
                            @WindowsLenght19,
                            @WindowsLenght20,

                            @ProjectHouseChoicesId)"

                                ;

            SqlCommand cmd = new(sqlComm, DBConnector.sqlConnection);

            cmd.Parameters.AddWithValue(@"Name", project.Name);
            cmd.Parameters.AddWithValue(@"LenghtOfHouse", project.LenghtOfHouse);
            cmd.Parameters.AddWithValue(@"HouseOverallM2", project.HouseOverAllM2);
            cmd.Parameters.AddWithValue(@"AmountOfWindowsM2", project.AmountOfWindowsM2);
            cmd.Parameters.AddWithValue(@"AmountOfDoorsM2", project.AmountOfDoorsM2);
            cmd.Parameters.AddWithValue(@"Personid", personId);
            cmd.Parameters.AddWithValue(@"ProjectHouseChoicesId", projectChoicesId);
            cmd.Parameters.AddWithValue(@"HouseHeight", project.HouseHeight);
            cmd.Parameters.AddWithValue(@"AmountWindowSaalBaenk", project.AmountOfWindowsForSaalBaenk);
            cmd.Parameters.AddWithValue(@"AmountOfSpidsGavl", project.AmountOfSpidsGavl);
            cmd.Parameters.AddWithValue(@"AmountOfUdhaengGavl", project.AmountOfUdhaengGavl);
            cmd.Parameters.AddWithValue(@"HeightOfGavl", project.HeightOfGavl);
            cmd.Parameters.AddWithValue(@"AmountOfSojler", project.AmountOfSojler);
            cmd.Parameters.AddWithValue(@"AmountOfHjorner", project.AmountOfHjorner);
            cmd.Parameters.AddWithValue(@"AmountOfCarlsberg", project.AmountOfCarlsberg);
            cmd.Parameters.AddWithValue(@"AmountOfDoubleOverligger", project.AmountOfDoubleOverligger);
            cmd.Parameters.AddWithValue(@"HeightOfSojler", project.HeightOfSojler);
            cmd.Parameters.AddWithValue("@WindowsLenght1", project.WindowsLenght1);
            cmd.Parameters.AddWithValue("@WindowsLenght2", project.WindowsLenght2);
            cmd.Parameters.AddWithValue("@WindowsLenght3", project.WindowsLenght3);
            cmd.Parameters.AddWithValue("@WindowsLenght4", project.WindowsLenght4);
            cmd.Parameters.AddWithValue("@WindowsLenght5", project.WindowsLenght5);
            cmd.Parameters.AddWithValue("@WindowsLenght6", project.WindowsLenght6);
            cmd.Parameters.AddWithValue("@WindowsLenght7", project.WindowsLenght7);
            cmd.Parameters.AddWithValue("@WindowsLenght8", project.WindowsLenght8);
            cmd.Parameters.AddWithValue("@WindowsLenght9", project.WindowsLenght9);
            cmd.Parameters.AddWithValue("@WindowsLenght10", project.WindowsLenght10);
            cmd.Parameters.AddWithValue("@WindowsLenght11", project.WindowsLenght11);
            cmd.Parameters.AddWithValue("@WindowsLenght12", project.WindowsLenght12);
            cmd.Parameters.AddWithValue("@WindowsLenght13", project.WindowsLenght13);
            cmd.Parameters.AddWithValue("@WindowsLenght14", project.WindowsLenght14);
            cmd.Parameters.AddWithValue("@WindowsLenght15", project.WindowsLenght15);
            cmd.Parameters.AddWithValue("@WindowsLenght16", project.WindowsLenght16);
            cmd.Parameters.AddWithValue("@WindowsLenght17", project.WindowsLenght17);
            cmd.Parameters.AddWithValue("@WindowsLenght18", project.WindowsLenght18);
            cmd.Parameters.AddWithValue("@WindowsLenght19", project.WindowsLenght19);
            cmd.Parameters.AddWithValue("@WindowsLenght20", project.WindowsLenght20);

            int projectId = (int)cmd.ExecuteScalar();
            if (projectId > 0)
            {
                Console.WriteLine("Huset projekt er oprettet.");
            }

            DBConnector.DisconnectToDB();

            return projectId;
        }

        // jeg mangler at lave en innerjoin to ProjectHouseChoices
        public ProjectHouse Read(int? id, int? projectId)
        {
            DBConnector.ConnectToDB();

            string sqlComm = @"Select
                            ProjectHouseId,
                            Name,
                            LenghtOfHouse,
                            HouseOverallM2,
                            AmountOfWindowsM2,
                            AmountOfDoorsM2,
                            HouseHeight,
                            AmountWindowSaalBaenk,
                            AmountOfSpidsGavl,
                            AmountOfUdhaengGavl,
                            HeightOfGavl,
                            AmountOfSojler ,
                            AmountOfHjorner,
                            AmountOfCarlsberg,
                            AmountOfDoubleOverligger,
                            HeightOfSojler,
                            WindowsLenght1,
                            WindowsLenght2,
                            WindowsLenght3,
                            WindowsLenght4,
                            WindowsLenght5,
                            WindowsLenght6,
                            WindowsLenght7,
                            WindowsLenght8,
                            WindowsLenght9,
                            WindowsLenght10,
                            WindowsLenght11,
                            WindowsLenght12,
                            WindowsLenght13,
                            WindowsLenght14,
                            WindowsLenght15,
                            WindowsLenght16,
                            WindowsLenght17,
                            WindowsLenght18,
                            WindowsLenght19,
                            WindowsLenght20

                            from Murer.ProjectHouse
                            where PersonId = @id  and ProjectHouseId=@ProjectHouseId ";

            SqlCommand cmd = new SqlCommand(sqlComm, DBConnector.sqlConnection);

            cmd.Parameters.AddWithValue(@"id", id);
            cmd.Parameters.AddWithValue(@"ProjectHouseId", projectId);

            SqlDataReader reader = cmd.ExecuteReader();

            reader.Read();
            ProjectHouse project = new();
            project.ProjectHouseId = reader.GetInt32(0);
            project.Name = reader.GetString(1);
            project.LenghtOfHouse = reader.GetDouble(2);
            project.HouseOverAllM2 = reader.GetDouble(3);
            project.AmountOfWindowsM2 = reader.GetDouble(4);
            project.AmountOfDoorsM2 = reader.GetDouble(5);
            project.HouseHeight = reader.GetDouble(6);
            project.AmountOfWindowsForSaalBaenk = reader.GetDouble(7);
            project.AmountOfSpidsGavl = reader.GetDouble(8);
            project.AmountOfUdhaengGavl = reader.GetDouble(9);
            project.HeightOfGavl = reader.GetDouble(10);
            project.AmountOfSojler = reader.GetDouble(11);
            project.AmountOfHjorner = reader.GetDouble(12);
            project.AmountOfCarlsberg = reader.GetDouble(13);
            project.AmountOfDoubleOverligger = reader.GetDouble(14);
            project.HeightOfSojler = reader.GetDouble(15);
            project.WindowsLenght1 = reader.GetDouble(16);
            project.WindowsLenght2 = reader.GetDouble(17);
            project.WindowsLenght3 = reader.GetDouble(18);
            project.WindowsLenght4 = reader.GetDouble(19);
            project.WindowsLenght5 = reader.GetDouble(20);
            project.WindowsLenght6 = reader.GetDouble(21);
            project.WindowsLenght7 = reader.GetDouble(22);
            project.WindowsLenght8 = reader.GetDouble(23);
            project.WindowsLenght9 = reader.GetDouble(24);
            project.WindowsLenght10 = reader.GetDouble(25);
            project.WindowsLenght11 = reader.GetDouble(26);
            project.WindowsLenght12 = reader.GetDouble(27);
            project.WindowsLenght13 = reader.GetDouble(28);
            project.WindowsLenght14 = reader.GetDouble(29);
            project.WindowsLenght15 = reader.GetDouble(30);
            project.WindowsLenght16 = reader.GetDouble(31);
            project.WindowsLenght17 = reader.GetDouble(32);
            project.WindowsLenght18 = reader.GetDouble(33);
            project.WindowsLenght19 = reader.GetDouble(34);
            project.WindowsLenght20 = reader.GetDouble(35);

            reader.Close();
            DBConnector.DisconnectToDB();

            return project;
        }

        public List<ProjectHouse> ReadAsList(int? id)
        {
            DBConnector.ConnectToDB();

            string sqlComm = @"Select
                            ProjectHouseId,
                            Name,
                            LenghtOfHouse,
                            HouseOverallM2,
                            AmountOfWindowsM2,
                            AmountOfDoorsM2,
                            HouseHeight,
                            AmountWindowSaalBaenk,
                            AmountOfSpidsGavl,
                            AmountOfUdhaengGavl,
                            HeightOfGavl,
                            AmountOfSojler ,
                            AmountOfHjorner,
                            AmountOfCarlsberg,
                            AmountOfDoubleOverligger,
                            HeightOfSojler,
                            WindowsLenght1,
                            WindowsLenght2,
                            WindowsLenght3,
                            WindowsLenght4,
                            WindowsLenght5,
                            WindowsLenght6,
                            WindowsLenght7,
                            WindowsLenght8,
                            WindowsLenght9,
                            WindowsLenght10,
                            WindowsLenght11,
                            WindowsLenght12,
                            WindowsLenght13,
                            WindowsLenght14,
                            WindowsLenght15,
                            WindowsLenght16,
                            WindowsLenght17,
                            WindowsLenght18,
                            WindowsLenght19,
                            WindowsLenght20,
                            ProjectHouseChoicesId

                            from Murer.ProjectHouse
                            where PersonId = @id";

            SqlCommand cmd = new SqlCommand(sqlComm, DBConnector.sqlConnection);

            cmd.Parameters.AddWithValue(@"id", id);

            List<ProjectHouse> emptyList = new();
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                ProjectHouse project = new();
                project.ProjectHouseId = reader.GetInt32(0);
                project.Name = reader.GetString(1);
                project.LenghtOfHouse = reader.GetDouble(2);
                project.HouseOverAllM2 = reader.GetDouble(3);
                project.AmountOfWindowsM2 = reader.GetDouble(4);
                project.AmountOfDoorsM2 = reader.GetDouble(5);
                project.HouseHeight = reader.GetDouble(6);
                project.AmountOfWindowsForSaalBaenk = reader.GetDouble(7);
                project.AmountOfSpidsGavl = reader.GetDouble(8);
                project.AmountOfUdhaengGavl = reader.GetDouble(9);
                project.HeightOfGavl = reader.GetDouble(10);
                project.AmountOfSojler = reader.GetDouble(11);
                project.AmountOfHjorner = reader.GetDouble(12);
                project.AmountOfCarlsberg = reader.GetDouble(13);
                project.AmountOfDoubleOverligger = reader.GetDouble(14);
                project.HeightOfSojler = reader.GetDouble(15);
                project.WindowsLenght1 = reader.GetDouble(16);
                project.WindowsLenght2 = reader.GetDouble(17);
                project.WindowsLenght3 = reader.GetDouble(18);
                project.WindowsLenght4 = reader.GetDouble(19);
                project.WindowsLenght5 = reader.GetDouble(20);
                project.WindowsLenght6 = reader.GetDouble(21);
                project.WindowsLenght7 = reader.GetDouble(22);
                project.WindowsLenght8 = reader.GetDouble(23);
                project.WindowsLenght9 = reader.GetDouble(24);
                project.WindowsLenght10 = reader.GetDouble(25);
                project.WindowsLenght11 = reader.GetDouble(26);
                project.WindowsLenght12 = reader.GetDouble(27);
                project.WindowsLenght13 = reader.GetDouble(28);
                project.WindowsLenght14 = reader.GetDouble(29);
                project.WindowsLenght15 = reader.GetDouble(30);
                project.WindowsLenght16 = reader.GetDouble(31);
                project.WindowsLenght17 = reader.GetDouble(32);
                project.WindowsLenght18 = reader.GetDouble(33);
                project.WindowsLenght19 = reader.GetDouble(34);
                project.WindowsLenght20 = reader.GetDouble(35);
                project.ProjectHouseChoicesId = reader.GetInt32(36);
                emptyList.Add(project);
            }

            reader.Close();
            DBConnector.DisconnectToDB();

            return emptyList;
        }

        public void Update(ProjectHouse project, int personid, int projectId)
        {
            DBConnector.ConnectToDB();
            string sqlComm = @"update Murer.ProjectHouse
                                Set

                                Name=@Name,
                                LenghtOfHouse=@LenghtOfHouse,
                                HouseOverallM2=@HouseOverallM2,
                                AmountOfWindowsM2=@AmountOfWindowsM2,
                                AmountOfDoorsM2=@AmountOfDoorsM2,
                                HouseHeight=@HouseHeight,
                                AmountWindowSaalBaenk =@AmountWindowSaalBaenk,
                                AmountOfSpidsGavl=@AmountOfSpidsGavl,
                                AmountOfUdhaengGavl=@AmountOfUdhaengGavl,
                                HeightOfGavl=@HeightOfGavl,
                                AmountOfSojler=@AmountOfSojler,
                                AmountOfHjorner=@AmountOfHjorner,
                                AmountOfCarlsberg=@AmountOfCarlsberg,
                                AmountOfDoubleOverligger =@AmountOfDoubleOverligger,
                                HeightOfSojler=@HeightOfSojler

                                Where PersonId =@personid and ProjectHouseId=@projectId";

            SqlCommand cmd = new(sqlComm, DBConnector.sqlConnection);

            cmd.Parameters.AddWithValue(@"personid", personid);
            cmd.Parameters.AddWithValue(@"projectId", projectId);
            cmd.Parameters.AddWithValue(@"Name", project.Name);
            cmd.Parameters.AddWithValue(@"LenghtOfHouse", project.LenghtOfHouse);
            cmd.Parameters.AddWithValue(@"HouseOverallM2", project.HouseOverAllM2);
            cmd.Parameters.AddWithValue(@"AmountOfWindowsM2", project.AmountOfWindowsM2);
            cmd.Parameters.AddWithValue(@"AmountOfDoorsM2", project.AmountOfDoorsM2);
            cmd.Parameters.AddWithValue(@"HouseHeight", project.HouseHeight);
            cmd.Parameters.AddWithValue(@"AmountWindowSaalBaenk", project.AmountOfWindowsForSaalBaenk);
            cmd.Parameters.AddWithValue(@"AmountOfSpidsGavl", project.AmountOfSpidsGavl);
            cmd.Parameters.AddWithValue(@"AmountOfUdhaengGavl", project.AmountOfUdhaengGavl);
            cmd.Parameters.AddWithValue(@"HeightOfGavl", project.HeightOfGavl);
            cmd.Parameters.AddWithValue(@"AmountOfSojler", project.AmountOfSojler);
            cmd.Parameters.AddWithValue(@"AmountOfHjorner", project.AmountOfHjorner);
            cmd.Parameters.AddWithValue(@"AmountOfCarlsberg", project.AmountOfCarlsberg);
            cmd.Parameters.AddWithValue(@"AmountOfDoubleOverligger", project.AmountOfDoubleOverligger);
            cmd.Parameters.AddWithValue(@"HeightOfSojler", project.HeightOfSojler);

            if (cmd.ExecuteNonQuery() > 0)
            {
                Console.WriteLine("Huset er updateret.");
            }
            DBConnector.DisconnectToDB();
        }
    }
}