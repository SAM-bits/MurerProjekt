using Microsoft.Data.SqlClient;
using MurerProjekt.Model;
using MurerProjekt.Repository;
using System;
using System.Collections.Generic;
using System.Security.AccessControl;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace MurerProjekt.Service
{
    public class AmountService
    {
        private readonly Materials _materials;
        private readonly MaterialsRepo _getItemNumber;
        private readonly ProjectHouse _projectHouse;
        private readonly AdditionRepo _addition;
        

        public AmountService(MaterialsRepo getItemNumber, ProjectHouse project, AdditionRepo addition)
        {
            _getItemNumber = getItemNumber;
            _projectHouse = project;
            _addition = addition;
        }

        #region Mursten sektion

        //mursten antal og pris og DB
        public double AmountOfBrickByM2(ProjectHouse amount)
        {
            double result = amount.HouseOverAllM2 * 66;
            return Math.Round(result);
        }

        public double BrickPrice(string itemNumber, double amount)
        {
            decimal price = 0;
            foreach (Materials item in _getItemNumber.ReadItemNumber(itemNumber))
            {
                price = (decimal)amount * item.Price;
            }
            return (double)price;
        }

        public void AddBrickAmountPriceDB(int? id, double brikcAmout, double brickPrice)
        {
            DBConnector.ConnectToDB();

            string sqlComm = @"insert into Murer.AmountRegister (ProjectHouseId,BrickAmount,BrickPrice)
                               Select ProjectHouseId, @BrickAmount,@BrickPrice
                               from murer.ProjectHouse
                               where ProjectHouseId = @ProjectHouseId";
            SqlCommand cmd = new(sqlComm, DBConnector.sqlConnection);

            cmd.Parameters.AddWithValue(@"ProjectHouseId", id);
            cmd.Parameters.AddWithValue(@"BrickAmount", brikcAmout);
            cmd.Parameters.AddWithValue(@"BrickPrice", brickPrice);

            if (cmd.ExecuteNonQuery() > 0)
            {
                Console.WriteLine("Register oprettet. ");
            }

            DBConnector.DisconnectToDB();
        }

        #endregion Mursten sektion

        #region Bakkemørtel sektion

        public double AmountOfBakkeMortelByM2(ProjectHouse amount)
        {
            double result = amount.HouseOverAllM2 * 35;
            return result;
            // det er taget med de 5 pct spild
        }

        public double BakkeMortelPrice(string itemNumber, double amount)
        {
            decimal price = 0;
            foreach (Materials item in _getItemNumber.ReadItemNumber(itemNumber))
            {
                price = (decimal)amount * item.Price;
            }
            return (double)price;
        }

        public bool AddBakkeMortelAmountPriceDB(int? id, double amount, double price)
        {
            DBConnector.ConnectToDB();

            string sqlComm = @"insert into Murer.AmountRegister (ProjectHouseId,BakkeMortelAmount,BakkeMortelPrice)

                               Output inserted.BakkeMortelPrice

                               Select ProjectHouseId, @BakkeMortelAmount,@BakkeMortelPrice
                               from murer.ProjectHouse
                               where ProjectHouseId = @ProjectHouseId";
            SqlCommand cmd = new(sqlComm, DBConnector.sqlConnection);

            cmd.Parameters.AddWithValue(@"ProjectHouseId", id);
            cmd.Parameters.AddWithValue(@"BakkeMortelAmount", amount);
            cmd.Parameters.AddWithValue(@"BakkeMortelPrice", price);

            double isBakke = (double)cmd.ExecuteScalar();

            bool isBak = false;

            if (isBakke > 1)
            {
                isBak = true;
            }

            DBConnector.DisconnectToDB();
            return isBak;
        }

        #endregion Bakkemørtel sektion

        #region Funktionmørtel sektion

        public double AmountOfFunktionsMortel(ProjectHouse amount)
        {
            double result = amount.HouseOverAllM2 * 70;
            return Math.Ceiling(result);
        }

        public double FunktionsMortelPrice(string itemNumber, double amount)
        {
            decimal price = 0;
            foreach (Materials item in _getItemNumber.ReadItemNumber(itemNumber))
            {
                price = (decimal)amount * item.Price;
            }
            return (double)price;
        }

        public void AddFunktionsMortelPriceDB(int? id, double amount, double price)
        {
            DBConnector.ConnectToDB();

            string sqlComm = @"insert into Murer.AmountRegister (ProjectHouseId,FunktionsMortelAmount,FunktionsMortelPrice)
                               Select ProjectHouseId, @Amount,@Price
                               from murer.ProjectHouse
                               where ProjectHouseId = @ProjectHouseId";
            SqlCommand cmd = new(sqlComm, DBConnector.sqlConnection);

            cmd.Parameters.AddWithValue(@"ProjectHouseId", id);
            cmd.Parameters.AddWithValue(@"Amount", amount);
            cmd.Parameters.AddWithValue(@"Price", price);

            if (cmd.ExecuteNonQuery() > 0)
            {
                Console.WriteLine("Register oprettet. ");
            }

            DBConnector.DisconnectToDB();
        }

        #endregion Funktionmørtel sektion

        #region Cement sektion

        public double AmountOfMortelCementByM2(ProjectHouse amount)
        {
            double result = amount.HouseOverAllM2 * 35 / 12.5 / 10;

            return Math.Ceiling(result);
        }

        public double BakkeMortelCementPrice(string itemNumber, double amount)
        {
            decimal price = 0;
            foreach (Materials item in _getItemNumber.ReadItemNumber(itemNumber))
            {
                price = (decimal)amount * item.Price;
            }
            return (double)price;
        }

        public void AddCementPriceDB(int? id, double amount, double price)
        {
            DBConnector.ConnectToDB();

            string sqlComm = @"insert into Murer.AmountRegister (ProjectHouseId,CementAmount,CementPrice)
                               Select ProjectHouseId, @Amount,@Price
                               from murer.ProjectHouse
                               where ProjectHouseId = @ProjectHouseId";
            SqlCommand cmd = new(sqlComm, DBConnector.sqlConnection);

            cmd.Parameters.AddWithValue(@"ProjectHouseId", id);
            cmd.Parameters.AddWithValue(@"Amount", amount);
            cmd.Parameters.AddWithValue(@"Price", price);

            if (cmd.ExecuteNonQuery() > 0)
            {
                Console.WriteLine("Register oprettet. ");
            }

            DBConnector.DisconnectToDB();
        }

        #endregion Cement sektion

        #region Husets højde og stillads
        public decimal GetStilladsPriceFromHouseHeight(ProjectHouse amount)
        {
            string stillads = "";
            double hojde = amount.HouseHeight;
            decimal price = 0;
            if (hojde >= 3 && hojde < 4)
            {
                stillads = "Stillads3m";
            }
            if (hojde >= 4 && hojde < 5)
            {
                stillads = "Stillads4m";
            }
            if (hojde >= 5 && hojde < 6)
            {
                stillads = "Stillads5m";
            }
            if (hojde >= 6 && hojde < 7)
            {
                stillads = "Stillads6m";
            }
            if (hojde >= 7)
            {
                stillads = "KontaktFirma";
            }
            price = _addition.ReadByAdditionIdPriceOnly(stillads);

            return price;
        }

        #endregion Husets højde og stillads

        #region

        #endregion

        #region

        #endregion

        #region

        #endregion

        #region

        #endregion

        #region

        #endregion

        #region

        #endregion

        /// Windows section

        public double GetAmountOfFalsIsoleringByDoorM2(ProjectHouse amount)
        {
            double result = amount.AmountOfDoorsM2 * 2.7 / 1.2;

            return Math.Ceiling(result);  //2.1 m2 dør skal give 4.7 tilbage
        }

        public double GetAmountOfFalsIsoleringByWindowsM2(ProjectHouse amount)
        {
            double result = amount.AmountOfWindowsM2 * 3.2 / 1.2;

            return Math.Ceiling(result);  //2.1 m2 vindue skal give 5,5
        }

        //filts
        public double GetAmountOfFilt(ProjectHouse amount)
        {
            double result = amount.HouseOverAllM2 * 2.1 / 20;
            return Math.Ceiling(result);
        }

        //house lenght calculation

        //tjær
        public double GetAmoutOfTjear300(ProjectHouse amount)
        {
            double result = amount.LenghtOfHouse / 2.2;
            return Math.Ceiling(result);
        }

        public double GetAmoutOfTjear600(ProjectHouse amount)
        {
            double result = amount.LenghtOfHouse / 4.4;
            return Math.Ceiling(result);
        }

        public double GetAmountOfGrusCement(ProjectHouse amount)
        {
            double result = amount.LenghtOfHouse * 0.25 * 0.022 * 1000 / 75;
            return Math.Ceiling(result);
        }

        public double GetAmountOfGrus(ProjectHouse amount)
        {
            double result = amount.LenghtOfHouse * 0.25 * 0.022 * 1000;
            return Math.Ceiling(result);
        }

        public double GetAmountOfMurerFolie(ProjectHouse amount)
        {
            return Math.Ceiling(amount.LenghtOfHouse / 47);
        }

        public double GetAmountOfMurerPap(ProjectHouse amount)
        {
            return Math.Ceiling(amount.LenghtOfHouse / 14);
        }

        public double GetAmountOfStudsVentil(ProjectHouse amount)
        {
            return Math.Round(amount.LenghtOfHouse * 0.96 / 2.6);
        }

        //værktøj slide dele
        public double GetAmountOfVaskeBreadderByM2(ProjectHouse amount)
        {
            return Math.Round(amount.HouseOverAllM2 * 66 / 800);
        }

        public double GetAmountOfPresenning40M2ByM2(ProjectHouse amount)
        {
            return Math.Ceiling(amount.HouseOverAllM2 * 66 / 80 / 4 / 40); // her ganger jeg med antal sten og presenning som er 40m2 i alt .
        }

        public double GetAmountOfAfdaekningPlastByM2(ProjectHouse amount)
        {
            double byDoorM2 = Math.Ceiling(amount.AmountOfDoorsM2 / 50);
            double byWindowM2 = Math.Ceiling(amount.AmountOfWindowsM2 / 50);
            return byDoorM2 + byWindowM2;
        }

        public double GetAmountOfBinderByBrickAmount(ProjectHouse amount)
        {
            return Math.Ceiling(amount.HouseOverAllM2 * 5);
        }
    }
}