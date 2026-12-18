using Microsoft.Data.SqlClient;
using MurerProjekt.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace MurerProjekt.Repository
{
    public class ProjectHouseChoicesRepo
    {
        public int CreateChoices(ProjectHouseChoices choices, int? personId)
        {
            DBConnector.ConnectToDB();

            string sqlComm = @"INSERT INTO Murer.ProjectHouseChoices
                           (
                            PersonId,
                            IsUdhaeng,
                            HasGavl,
                            IsKingSpan,
                            IsGlasuld,
                            IsFugningDoorWindows,
                            IsGesims,
                            IsSojler,
                            IsKvader,
                            HasSkraldspandSkjuler,
                            HasCarlsberg,
                            IsSkifer,
                            IsRulleSkifte,
                            IsbrandteFuge,
                            IsfladskaarenFuge,
                            IsHamborgFuge,
                            IsHulFuge,
                            IsIndadkeletFuge,
                            IsRygFuge,
                            IsSkrabeFuge,
                            IsTilbageliggendeFuge,
                            IsTrykketFuge,
                            IsVandfaldsFuge,
                            IsKrydsforbandt,
                            IsLoberforbandt1,
                            IsLoberforbandt2,
                            Is1_4StensforbandtA,
                            Is1_4StensforbandtB,
                            Is1_2Stensforbandt,
                            IsBlokforbandt,
                            AmountOfWindows,
                            IsBakkeMortel,
                            IsFunktionsMortel,
                            IsMurpap,
                            IsMurfolie,
                            IsParcelHus,
                            IsBoksHus,
                            IsEtageHus,
                            HasBinder,
                            IsFilt,
                            HasDoubleOverLigger
                             )
                        output inserted.ProjectHouseChoicesId
                        VALUES
                        (
                            @PersonId,
                            @IsUdhaeng,
                            @HasGavl,
                            @IsKingSpan,
                            @IsGlasuld,
                            @IsFugningDoorWindows,
                            @IsGesims,
                            @IsSojler,
                            @IsKvader,
                            @HasSkraldspandSkjuler,
                            @HasCarlsberg,
                            @IsSkifer,
                            @IsRulleSkifte,
                            @IsbrandteFuge,
                            @IsfladskaarenFuge,
                            @IsHamborgFuge,
                            @IsHulFuge,
                            @IsIndadkeletFuge,
                            @IsRygFuge,
                            @IsSkrabeFuge,
                            @IsTilbageliggendeFuge,
                            @IsTrykketFuge,
                            @IsVandfaldsFuge,
                            @IsKrydsforbandt,
                            @IsLoberforbandt1,
                            @IsLoberforbandt2,
                            @Is1_4StensforbandtA,
                            @Is1_4StensforbandtB,
                            @Is1_2Stensforbandt,
                            @IsBlokforbandt,
                            @AmountOfWindows,
                            @IsBakkeMortel,
                            @IsFunktionsMortel,
                            @IsMurpap,
                            @IsMurfolie,
                            @IsParcelHus,
                            @IsBoksHus,
                            @IsEtageHus,
                            @HasBinder,
                            @IsFilt,
                            @HasDoubleOverLigger
                        )";

            SqlCommand cmd = new(sqlComm, DBConnector.sqlConnection);

            cmd.Parameters.AddWithValue("@PersonId", personId);

            cmd.Parameters.AddWithValue("@IsUdhaeng", choices.IsUdhaeng);
            cmd.Parameters.AddWithValue("@HasGavl", choices.HasGavl);
            cmd.Parameters.AddWithValue("@IsKingSpan", choices.IsKingSpan);
            cmd.Parameters.AddWithValue("@IsGlasuld", choices.IsGlasuld);
            cmd.Parameters.AddWithValue("@IsFugningDoorWindows", choices.IsFugningDoorWindows);
            cmd.Parameters.AddWithValue("@IsGesims", choices.IsGesims);
            cmd.Parameters.AddWithValue("@IsSojler", choices.IsSojler);
            cmd.Parameters.AddWithValue("@IsKvader", choices.IsKvader);
            cmd.Parameters.AddWithValue("@HasSkraldspandSkjuler", choices.HasSkraldspandSkjuler);
            cmd.Parameters.AddWithValue("@HasCarlsberg", choices.HasCarlsberg);
            cmd.Parameters.AddWithValue("@IsSkifer", choices.IsSkifer);
            cmd.Parameters.AddWithValue("@IsRulleSkifte", choices.IsRulleSkifte);
            cmd.Parameters.AddWithValue("@AmountOfWindows", choices.AmountOfWindows);
            cmd.Parameters.AddWithValue("@IsBakkeMortel", choices.IsBakkeMortel);
            cmd.Parameters.AddWithValue("@IsFunktionsMortel", choices.IsFunktionsMortel);
            cmd.Parameters.AddWithValue("@IsMurpap", choices.IsMurpap);
            cmd.Parameters.AddWithValue("@IsMurfolie", choices.IsMurfolie);
            cmd.Parameters.AddWithValue("@IsParcelHus", choices.IsParcelHus);
            cmd.Parameters.AddWithValue("@IsBoksHus", choices.IsBoksHus);
            cmd.Parameters.AddWithValue("@IsEtageHus", choices.IsEtageHus);
            cmd.Parameters.AddWithValue("@HasBinder", choices.HasBinder);
            cmd.Parameters.AddWithValue("@IsFilt", choices.IsFilt);
            cmd.Parameters.AddWithValue("@HasDoubleOverLigger", choices.HasDoubleOverLigger);

            // Fugetyper
            cmd.Parameters.AddWithValue("@IsbrandteFuge", choices.IsbrandteFuge);
            cmd.Parameters.AddWithValue("@IsfladskaarenFuge", choices.IsfladskaarenFuge);
            cmd.Parameters.AddWithValue("@IsHamborgFuge", choices.IsHamborgFuge);
            cmd.Parameters.AddWithValue("@IsHulFuge", choices.IsHulFuge);
            cmd.Parameters.AddWithValue("@IsIndadkeletFuge", choices.IsIndadkeletFuge);
            cmd.Parameters.AddWithValue("@IsRygFuge", choices.IsRygFuge);
            cmd.Parameters.AddWithValue("@IsSkrabeFuge", choices.IsSkrabeFuge);
            cmd.Parameters.AddWithValue("@IsTilbageliggendeFuge", choices.IsTilbageliggendeFuge);
            cmd.Parameters.AddWithValue("@IsTrykketFuge", choices.IsTrykketFuge);
            cmd.Parameters.AddWithValue("@IsVandfaldsFuge", choices.IsVandfaldsFuge);

            //løberforbandt
            cmd.Parameters.AddWithValue("@IsKrydsforbandt", choices.IsKrydsforbandt);
            cmd.Parameters.AddWithValue("@IsLoberforbandt1", choices.IsLoberforbandt1);
            cmd.Parameters.AddWithValue("@IsLoberforbandt2", choices.IsLoberforbandt2);
            cmd.Parameters.AddWithValue("@Is1_4StensforbandtA", choices.Is1_4StensforbandtA);
            cmd.Parameters.AddWithValue("@Is1_4StensforbandtB", choices.Is1_4StensforbandtB);
            cmd.Parameters.AddWithValue("@Is1_2Stensforbandt", choices.Is1_2Stensforbandt);
            cmd.Parameters.AddWithValue("@IsBlokforbandt", choices.IsBlokforbandt);

            int chociesId = (int)cmd.ExecuteScalar();

            if (chociesId > 0)
            {
                Console.WriteLine("Valgmuligheder er tilføjet ");
            }
            DBConnector.DisconnectToDB();
            return chociesId;
        }

        public ProjectHouseChoices ReadChoicesById(int? personId, int? choiseId)
        {
            DBConnector.ConnectToDB();

            string sqlComm = @"select * from Murer.ProjectHouseChoices where PersonId=@personId and ProjectHouseChoicesId=@choiceId ";

            SqlCommand cmd = new(sqlComm, DBConnector.sqlConnection);

            cmd.Parameters.AddWithValue(@"personId", personId);
            cmd.Parameters.AddWithValue(@"choiceId", choiseId);

            SqlDataReader reader = cmd.ExecuteReader();

            ProjectHouseChoices list = new();
            while (reader.Read())
            {
                list.IsUdhaeng = reader.GetBoolean(2);
                list.HasGavl = reader.GetBoolean(3);
                list.IsKingSpan = reader.GetBoolean(4);
                list.IsGlasuld = reader.GetBoolean(5);
                list.IsFugningDoorWindows = reader.GetBoolean(6);
                list.IsGesims = reader.GetBoolean(7);
                list.IsSojler = reader.GetBoolean(8);
                list.IsKvader = reader.GetBoolean(9);
                list.HasSkraldspandSkjuler = reader.GetBoolean(10);
                list.HasCarlsberg = reader.GetBoolean(11);
                list.IsSkifer = reader.GetBoolean(12);
                list.IsRulleSkifte = reader.GetBoolean(13);

                // Fugetyper
                list.IsbrandteFuge = reader.GetBoolean(14);
                list.IsfladskaarenFuge = reader.GetBoolean(15);
                list.IsHamborgFuge = reader.GetBoolean(16);
                list.IsHulFuge = reader.GetBoolean(17);
                list.IsIndadkeletFuge = reader.GetBoolean(18);
                list.IsRygFuge = reader.GetBoolean(19);
                list.IsSkrabeFuge = reader.GetBoolean(20);
                list.IsTilbageliggendeFuge = reader.GetBoolean(21);
                list.IsTrykketFuge = reader.GetBoolean(22);
                list.IsVandfaldsFuge = reader.GetBoolean(23);

                // Forbandt
                list.IsKrydsforbandt = reader.GetBoolean(24);
                list.IsLoberforbandt1 = reader.GetBoolean(25);
                list.IsLoberforbandt2 = reader.GetBoolean(26);
                list.Is1_4StensforbandtA = reader.GetBoolean(27);
                list.Is1_4StensforbandtB = reader.GetBoolean(28);
                list.Is1_2Stensforbandt = reader.GetBoolean(29);
                list.IsBlokforbandt = reader.GetBoolean(30);

                //nye tilføjet , husk at følge rækkefølgen
                list.IsFilt = reader.GetBoolean(31);
                list.HasDoubleOverLigger = reader.GetBoolean(32);
                list.AmountOfWindows = reader.GetInt32(33);
                list.IsBakkeMortel = reader.GetBoolean(34);
                list.IsFunktionsMortel = reader.GetBoolean(35);
                list.IsMurpap = reader.GetBoolean(36);
                list.IsMurfolie = reader.GetBoolean(37);
                list.IsBoksHus = reader.GetBoolean(38);
                list.IsEtageHus = reader.GetBoolean(39);
                list.IsParcelHus = reader.GetBoolean(40);
                list.HasBinder = reader.GetBoolean(41);
            }

            reader.Close();

            DBConnector.DisconnectToDB();
            return list;
        }
    }
}