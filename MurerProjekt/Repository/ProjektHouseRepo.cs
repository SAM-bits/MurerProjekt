using Microsoft.Data.SqlClient;
using MurerProjekt.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace MurerProjekt.Repository
{
    public class ProjektHouseRepo
    {
        public int CreateProjekt(ProjectHouse project, int? Id)
        {
            DBConnector.ConnectToDB();

            string sqlComm = @"Insert into Murer.ProjectHouse (
                            Name,
                            LenghtOfHouse,
                            HouseOverallM2,
                            AmountOfWindowsM2,
                            AmountOfDoorsM2,
                            PersonId,
                            HouseHeight,)
                            
                                
                            
                                    
                            
                                                        
                                
                            
                                    
                            
                            
                            Output inserted.ProjectHouseId
            values (@Name,@LenghtOfHouse,@HouseOverallM2,@AmountOfWindowsM2,@AmountOfDoorsM2,@PersonId)";

            SqlCommand cmd = new(sqlComm, DBConnector.sqlConnection);

            cmd.Parameters.AddWithValue(@"Name", project.Name);
            cmd.Parameters.AddWithValue(@"LenghtOfHouse", project.LenghtOfHouse);
            cmd.Parameters.AddWithValue(@"HouseOverallM2", project.HouseOverAllM2);
            cmd.Parameters.AddWithValue(@"AmountOfWindowsM2", project.AmountOfWindowsM2);
            cmd.Parameters.AddWithValue(@"AmountOfDoorsM2", project.AmountOfDoorsM2);
            cmd.Parameters.AddWithValue(@"Personid", Id);

            int projectId = (int)cmd.ExecuteScalar();
            if (projectId > 0)
            {
                Console.WriteLine("Huset projekt er oprettet.");
            }

            DBConnector.DisconnectToDB();

            return projectId;
        }

        public ProjectHouse Read(int? id, int? projectId)
        {
            DBConnector.ConnectToDB();

            string sqlComm = @"Select ProjectHouseId,Name,LenghtOfHouse,HouseOverallM2,AmountOfWindowsM2,AmountOfDoorsM2 from Murer.ProjectHouse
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

            reader.Close();
            DBConnector.DisconnectToDB();

            return project;
        }

        public List<ProjectHouse> ReadList(int personid)
        {
            DBConnector.ConnectToDB();

            string sqlComm = @"Select ProjectHouseId,Name,LenghtOfHouse,HouseOverallM2,AmountOfWindowsM2,AmountOfDoorsM2 from Murer.ProjectHouse
                              where PersonId = @id ";

            SqlCommand cmd = new SqlCommand(sqlComm, DBConnector.sqlConnection);

            cmd.Parameters.AddWithValue(@"id", personid);

            SqlDataReader reader = cmd.ExecuteReader();
            List<ProjectHouse> emptylist = new();

            while (reader.Read())
            {
                ProjectHouse project = new();
                project.ProjectHouseId = reader.GetInt32(0);
                project.Name = reader.GetString(1);
                project.LenghtOfHouse = reader.GetDouble(2);
                project.HouseOverAllM2 = reader.GetDouble(3);
                project.AmountOfWindowsM2 = reader.GetDouble(4);
                project.AmountOfDoorsM2 = reader.GetDouble(5);

                emptylist.Add(project);
            }

            reader.Close();
            DBConnector.DisconnectToDB();

            return emptylist;
        }

        public void Update(ProjectHouse project, int personid, int projectId)
        {
            DBConnector.ConnectToDB();
            string sqlComm = @"update Murer.ProjectHouse
                                Set Name=@Name,LenghtOfHouse=@LenghtOfHouse,HouseOverallM2=@HouseOverallM2,AmountOfWindowsM2=@AmountOfWindowsM2,AmountOfDoorsM2=@AmountOfDoorsM2
                                Where PersonId =@personid and ProjectHouseId=@projectId";

            SqlCommand cmd = new(sqlComm, DBConnector.sqlConnection);

            cmd.Parameters.AddWithValue(@"personid", personid);
            cmd.Parameters.AddWithValue(@"projectId", projectId);
            cmd.Parameters.AddWithValue(@"Name", project.Name);
            cmd.Parameters.AddWithValue(@"LenghtOfHouse", project.LenghtOfHouse);
            cmd.Parameters.AddWithValue(@"HouseOverallM2", project.HouseOverAllM2);
            cmd.Parameters.AddWithValue(@"AmountOfWindowsM2", project.AmountOfDoorsM2);
            cmd.Parameters.AddWithValue(@"AmountOfDoorsM2", project.AmountOfDoorsM2);

            if (cmd.ExecuteNonQuery() > 0)
            {
                Console.WriteLine("Huset er updateret.");
            }
            DBConnector.DisconnectToDB();
        }
    }
}