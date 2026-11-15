using Microsoft.Data.SqlClient;
using MurerProjekt.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace MurerProjekt.Repository
{
    public class AdditionRepo
    {
        // CREATE
        public void CreateAddition(Addition addition)
        {
            DBConnector.ConnectToDB();

            string sqlComm = @"INSERT INTO Murer.Addition
        (
            ProjectHouseId,
            ParcelHus, BoksHusTillaeg, EtageHusTillaeg, StilladsTillaeg,
            DobbelOverlaegger, EnkeltOverlaegger,
            SaalbaenkSkiferPrMeter, SaalbaenkOpmuringPrMeter,
            FalsIsolering, OprydningTillaeg,
            BakkeMoertelOpmuringTillaeg,
            GavlTillaeg, SojleTillaeg, Gesims, Filtsning,
            KvaderHjorner, TilbagelagtOpmuring,
            BraendteFuge, FladskaarenFuge, HamborgFuge,
            Hulfuge, IndadkeletFuge, RygFuge, SkrabeFuge,
            TilbageliggendeFuge, TrykketFuge, VandfaldsFuge,
            Binder, BinderKingspan,
            PudsningSokkelPrMeter,
            OpSaetningAfKingspan, OpSaetningAfKingspanBinder,
            Glasuld
        )
        VALUES
        (
            @ProjectHouseId,
            @ParcelHus, @BoksHusTillaeg, @EtageHusTillaeg,@Stilladstillaeg
            @DobbelOverlaegger, @EnkeltOverlaegger,
            @SaalbaenkSkiferPrMeter, @SaalbaenkOpmuringPrMeter,
            @FalsIsolering, @OprydningTillaeg,
            @BakkeMoertelOpmuringTillaeg,
            @GavlTillaeg, @SojleTillaeg, @Gesims, @Filtsning,
            @KvaderHjorner, @TilbagelagtOpmuring,
            @BraendteFuge, @FladskaarenFuge, @HamborgFuge,
            @Hulfuge, @IndadkeletFuge, @RygFuge, @SkrabeFuge,
            @TilbageliggendeFuge, @TrykketFuge, @VandfaldsFuge,
            @Binder, @BinderKingspan,
            @PudsningSokkelPrMeter,
            @OpSaetningAfKingspan, @OpSaetningAfKingspanBinder,
            @Glasuld
        )";

            SqlCommand cmd = new(sqlComm, DBConnector.sqlConnection);

            AddAdditionParameters(cmd, addition);

            if (cmd.ExecuteNonQuery() > 0)
            {
                Console.WriteLine("Addition er oprettet!");
            }

            DBConnector.DisconnectToDB();
        }

        // READ
        public List<Addition> ReadAddition(int projectHouseId)
        {
            DBConnector.ConnectToDB();

            string sqlComm = @"SELECT * FROM Murer.Addition
                           WHERE ProjectHouseId = @ProjectHouseId";

            SqlCommand cmd = new(sqlComm, DBConnector.sqlConnection);

            cmd.Parameters.AddWithValue("@ProjectHouseId", projectHouseId);

            SqlDataReader reader = cmd.ExecuteReader();

            List<Addition> emptyList = new();

            while (reader.Read())
            {
                Addition addition = new();

                addition.AdditionId = reader.GetInt32(0);
                addition.ProjectHouseId = reader.GetInt32(1);

                addition.ParcelHus = reader.GetDouble(2);
                addition.BoksHusTillaeg = reader.GetDouble(3);
                addition.EtageHusTillaeg = reader.GetDouble(4);

                addition.DobbelOverlaegger = reader.GetDouble(5);
                addition.EnkeltOverlaegger = reader.GetDouble(6);

                addition.SaalbaenkSkiferPrMeter = reader.GetDouble(7);
                addition.SaalbaenkOpmuringPrMeter = reader.GetDouble(8);

                addition.FalsIsolering = reader.GetDouble(9);
                addition.OprydningTillaeg = reader.GetDouble(10);

                addition.BakkeMoertelOpmuringTillaeg = reader.GetDouble(11);

                addition.GavlTillaeg = reader.GetDouble(12);
                addition.SojleTillaeg = reader.GetDouble(13);
                addition.Gesims = reader.GetDouble(14);
                addition.Filtsning = reader.GetDouble(15);
                addition.KvaderHjorner = reader.GetDouble(16);
                addition.TilbagelagtOpmuring = reader.GetDouble(17);

                addition.BraendteFuge = reader.GetDouble(18);
                addition.FladskaarenFuge = reader.GetDouble(19);
                addition.HamborgFuge = reader.GetDouble(20);
                addition.Hulfuge = reader.GetDouble(21);
                addition.IndadkeletFuge = reader.GetDouble(22);
                addition.RygFuge = reader.GetDouble(23);
                addition.SkrabeFuge = reader.GetDouble(24);
                addition.TilbageliggendeFuge = reader.GetDouble(25);
                addition.TrykketFuge = reader.GetDouble(26);
                addition.VandfaldsFuge = reader.GetDouble(27);

                addition.Binder = reader.GetDouble(28);
                addition.BinderKingspan = reader.GetDouble(29);

                addition.PudsningSokkelPrMeter = reader.GetDouble(30);

                addition.OpSaetningAfKingspan = reader.GetDouble(31);
                addition.OpSaetningAfKingspanBinder = reader.GetDouble(32);

                addition.Glasuld = reader.GetDouble(33);

                emptyList.Add(addition);
            }

            reader.Close();

            DBConnector.DisconnectToDB();

            return emptyList;
        }

        // UPDATE
        public void UpdateAddition(Addition addition)
        {
            DBConnector.ConnectToDB();

            string sqlComm = @"UPDATE Murer.Addition SET

            ProjectHouseId = @ProjectHouseId,
            ParcelHus = @ParcelHus,
            BoksHusTillaeg = @BoksHusTillaeg,
            EtageHusTillaeg = @EtageHusTillaeg,

            DobbelOverlaegger = @DobbelOverlaegger,
            EnkeltOverlaegger = @EnkeltOverlaegger,

            SaalbaenkSkiferPrMeter = @SaalbaenkSkiferPrMeter,
            SaalbaenkOpmuringPrMeter = @SaalbaenkOpmuringPrMeter,

            FalsIsolering = @FalsIsolering,
            OprydningTillaeg = @OprydningTillaeg,

            BakkeMoertelOpmuringTillaeg = @BakkeMoertelOpmuringTillaeg,

            GavlTillaeg = @GavlTillaeg,
            SojleTillaeg = @SojleTillaeg,
            Gesims = @Gesims,
            Filtsning = @Filtsning,
            KvaderHjorner = @KvaderHjorner,
            TilbagelagtOpmuring = @TilbagelagtOpmuring,

            BraendteFuge = @BraendteFuge,
            FladskaarenFuge = @FladskaarenFuge,
            HamborgFuge = @HamborgFuge,
            Hulfuge = @Hulfuge,
            IndadkeletFuge = @IndadkeletFuge,
            RygFuge = @RygFuge,
            SkrabeFuge = @SkrabeFuge,
            TilbageliggendeFuge = @TilbageliggendeFuge,
            TrykketFuge = @TrykketFuge,
            VandfaldsFuge = @VandfaldsFuge,

            Binder = @Binder,
            BinderKingspan = @BinderKingspan,

            PudsningSokkelPrMeter = @PudsningSokkelPrMeter,

            OpSaetningAfKingspan = @OpSaetningAfKingspan,
            OpSaetningAfKingspanBinder = @OpSaetningAfKingspanBinder,

            Glasuld = @Glasuld

            WHERE AdditionId = @AdditionId";

            SqlCommand cmd = new(sqlComm, DBConnector.sqlConnection);

            AddAdditionParameters(cmd, addition);

            cmd.Parameters.AddWithValue("@AdditionId", addition.AdditionId);

            if (cmd.ExecuteNonQuery() > 0)
            {
                Console.WriteLine("Addition er opdateret!");
            }

            DBConnector.DisconnectToDB();
        }

        // DELETE
        public void DeleteAddition(int id)
        {
            DBConnector.ConnectToDB();

            string sqlComm = @"DELETE FROM Murer.Addition
                           WHERE AdditionId = @AdditionId";

            SqlCommand cmd = new(sqlComm, DBConnector.sqlConnection);

            cmd.Parameters.AddWithValue("@AdditionId", id);

            if (cmd.ExecuteNonQuery() > 0)
            {
                Console.WriteLine("Addition er slettet!");
            }

            DBConnector.DisconnectToDB();
        }

        // PARAMETERS
        private void AddAdditionParameters(SqlCommand cmd, Addition addition)
        {
            cmd.Parameters.AddWithValue("@ProjectHouseId", addition.ProjectHouseId);

            cmd.Parameters.AddWithValue("@ParcelHus", addition.ParcelHus);
            cmd.Parameters.AddWithValue("@BoksHusTillaeg", addition.BoksHusTillaeg);
            cmd.Parameters.AddWithValue("@EtageHusTillaeg", addition.EtageHusTillaeg);
            cmd.Parameters.AddWithValue("@Stilladstillaeg", addition.Stilladstillaeg);

            cmd.Parameters.AddWithValue("@DobbelOverlaegger", addition.DobbelOverlaegger);
            cmd.Parameters.AddWithValue("@EnkeltOverlaegger", addition.EnkeltOverlaegger);

            cmd.Parameters.AddWithValue("@SaalbaenkSkiferPrMeter", addition.SaalbaenkSkiferPrMeter);
            cmd.Parameters.AddWithValue("@SaalbaenkOpmuringPrMeter", addition.SaalbaenkOpmuringPrMeter);

            cmd.Parameters.AddWithValue("@FalsIsolering", addition.FalsIsolering);
            cmd.Parameters.AddWithValue("@OprydningTillaeg", addition.OprydningTillaeg);

            cmd.Parameters.AddWithValue("@BakkeMoertelOpmuringTillaeg", addition.BakkeMoertelOpmuringTillaeg);

            cmd.Parameters.AddWithValue("@GavlTillaeg", addition.GavlTillaeg);
            cmd.Parameters.AddWithValue("@SojleTillaeg", addition.SojleTillaeg);
            cmd.Parameters.AddWithValue("@Gesims", addition.Gesims);
            cmd.Parameters.AddWithValue("@Filtsning", addition.Filtsning);
            cmd.Parameters.AddWithValue("@KvaderHjorner", addition.KvaderHjorner);
            cmd.Parameters.AddWithValue("@TilbagelagtOpmuring", addition.TilbagelagtOpmuring);

            cmd.Parameters.AddWithValue("@BraendteFuge", addition.BraendteFuge);
            cmd.Parameters.AddWithValue("@FladskaarenFuge", addition.FladskaarenFuge);
            cmd.Parameters.AddWithValue("@HamborgFuge", addition.HamborgFuge);
            cmd.Parameters.AddWithValue("@Hulfuge", addition.Hulfuge);
            cmd.Parameters.AddWithValue("@IndadkeletFuge", addition.IndadkeletFuge);
            cmd.Parameters.AddWithValue("@RygFuge", addition.RygFuge);
            cmd.Parameters.AddWithValue("@SkrabeFuge", addition.SkrabeFuge);
            cmd.Parameters.AddWithValue("@TilbageliggendeFuge", addition.TilbageliggendeFuge);
            cmd.Parameters.AddWithValue("@TrykketFuge", addition.TrykketFuge);
            cmd.Parameters.AddWithValue("@VandfaldsFuge", addition.VandfaldsFuge);

            cmd.Parameters.AddWithValue("@Binder", addition.Binder);
            cmd.Parameters.AddWithValue("@BinderKingspan", addition.BinderKingspan);

            cmd.Parameters.AddWithValue("@PudsningSokkelPrMeter", addition.PudsningSokkelPrMeter);

            cmd.Parameters.AddWithValue("@OpSaetningAfKingspan", addition.OpSaetningAfKingspan);
            cmd.Parameters.AddWithValue("@OpSaetningAfKingspanBinder", addition.OpSaetningAfKingspanBinder);

            cmd.Parameters.AddWithValue("@Glasuld", addition.Glasuld);
        }
    }
}