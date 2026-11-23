using Microsoft.Data.SqlClient;
using MurerProjekt.Model;
using MurerProjekt.Repository;
using System;
using System.Collections;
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

        private double GetAnyPriceFromItemNumberMaterials(string itemnumber)
        {
            double price = 0;
            foreach (Materials item in _getItemNumber.ReadItemNumber(itemnumber))
            {
                price = (double)item.Price;
            }

            return price;
        }

        /// <summary>
        /// den her skal du kalde på og den vil retunere listen tilbage med alt indhold.
        /// bruge det når du er i en if statmen og den vil retunere uden at lave en foreach .
        /// </summary>
        /// <param name="itemnumber"></param>
        /// <returns></returns>
        private List<Materials> ShowMaterials(string itemnumber)
        {
            foreach (Materials item in _getItemNumber.ReadItemNumber(itemnumber))
            {
                Console.WriteLine(item);
            }

            return _getItemNumber.ReadItemNumber(itemnumber);
        }

        private double GetAnyPriceFromItemAmountMaterials(string itemnumber, double amount)
        {
            double price = 0;
            foreach (Materials item in _getItemNumber.ReadItemNumber(itemnumber))
            {
                price = amount * (double)item.Price;
            }

            return price;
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
                Console.WriteLine("BrickPrice oprettet. ");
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
                Console.WriteLine("FunktionsMortelPrice oprettet. ");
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
                Console.WriteLine("CementPrice oprettet. ");
            }

            DBConnector.DisconnectToDB();
        }

        #endregion Cement sektion

        #region Husets højde og stillads samt gavl

        /// <summary>
        /// Hvis huset er højere end 3 meter vil der komme stillads tillæg.
        /// </summary>
        /// <param name="amount"></param>
        /// <returns></returns>
        public decimal GetStilladsPriceFromHouseHeight(ProjectHouse amount)
        {
            string stillads = "";
            double hojde = amount.HouseHeight;
            decimal price = 0;
            if (hojde < 3)
            {
                stillads = "Stillads2m";
            }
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

        /// <summary>
        /// Hvis husets højde er under 3 meter og har højere kan du bruge den her methode.
        /// </summary>
        /// <param name="amount"></param>
        /// <returns></returns>
        public decimal GetStilladsPriceFromGavlHeight(ProjectHouse amount)
        {
            string stillads = "";
            double hojde = amount.HeightOfGavl;
            decimal price = 0;
            if (hojde < 3)
            {
                stillads = "Gavlstillads2m";
            }
            if (hojde >= 3 && hojde < 4)
            {
                stillads = "Gavlstillads3m";
            }
            if (hojde >= 4 && hojde < 5)
            {
                stillads = "Gavlstillads4m";
            }
            if (hojde >= 5 && hojde < 6)
            {
                stillads = "Gavlstillads5m";
            }
            if (hojde >= 7)
            {
                stillads = "KontaktFirma";
            }

            price = _addition.ReadByAdditionIdPriceOnly(stillads);

            return price;
        }

        /// <summary>
        /// Du få pris retur udfra antal gavle med udhæng som bruger har angivet .
        /// </summary>
        /// <param name="amount"></param>
        /// <returns></returns>
        public decimal AmountOfUdhaengsGavlByUserPrice(ProjectHouse amount)
        {
            string gavl = "UdhaengsGavl";
            decimal total = 0;
            decimal priceOfGavl = _addition.ReadByAdditionIdPriceOnly(gavl);
            double gavlAmount = amount.AmountOfUdhaengGavl;
            if (gavlAmount > 0)
            {
                total = (decimal)gavlAmount * priceOfGavl;
            }

            return total;
        }

        /// <summary>
        /// Du få pris retur udfra antal Spids gavl som bruger har angivet. det er ink. gavl tillæg og skæring
        /// </summary>
        /// <param name="amount"></param>
        /// <returns></returns>
        public decimal AmountOfSpidsGavlByUserPrice(ProjectHouse amount)
        {
            string gavl = "SpidsGavlInkSkaering";
            decimal total = 0;
            decimal priceOfGavl = _addition.ReadByAdditionIdPriceOnly(gavl);
            double gavlAmount = amount.AmountOfSpidsGavl;
            if (gavlAmount > 0)
            {
                total = (decimal)gavlAmount * priceOfGavl;
            }

            return total;
        }

        /// <summary>
        /// Dette er Spidsgavl tillæg  .
        /// </summary>
        /// <param name="id"></param>
        /// <param name="amount"></param>
        /// <param name="price"></param>
        public void AddSpidsGavlAdditionPriceToDB(int? id, double amount, double price)
        {
            DBConnector.ConnectToDB();

            string sqlComm = @"insert into Murer.AmountRegister (ProjectHouseId,SpidsGavlAmount,SpidsGavlPrice)
                               Select ProjectHouseId, @Amount,@Price
                               from murer.ProjectHouse
                               where ProjectHouseId = @ProjectHouseId";
            SqlCommand cmd = new(sqlComm, DBConnector.sqlConnection);

            cmd.Parameters.AddWithValue(@"ProjectHouseId", id);
            cmd.Parameters.AddWithValue(@"Amount", amount);
            cmd.Parameters.AddWithValue(@"Price", price);

            if (cmd.ExecuteNonQuery() > 0)
            {
                Console.WriteLine("SpidsGavlPrice oprettet. ");
            }
            DBConnector.DisconnectToDB();
        }

        /// <summary>
        /// Dette er Udhængs gavl tillæg.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="amount"></param>
        /// <param name="price"></param>
        public void AddUdhaengsGavlAdditionPriceToDB(int? id, double amount, double price)
        {
            DBConnector.ConnectToDB();

            string sqlComm = @"insert into Murer.AmountRegister (ProjectHouseId,UdhaengsGavlAmount,UdhaengsGavlPrice)
                               Select ProjectHouseId, @Amount,@Price
                               from murer.ProjectHouse
                               where ProjectHouseId = @ProjectHouseId";
            SqlCommand cmd = new(sqlComm, DBConnector.sqlConnection);

            cmd.Parameters.AddWithValue(@"ProjectHouseId", id);
            cmd.Parameters.AddWithValue(@"Amount", amount);
            cmd.Parameters.AddWithValue(@"Price", price);

            if (cmd.ExecuteNonQuery() > 0)
            {
                Console.WriteLine("UdhaengsGavlPrice oprettet. ");
            }
            DBConnector.DisconnectToDB();
        }

        /// <summary>
        /// det her tillægs stillads for hele huset
        /// </summary>
        /// <param name="id"></param>
        /// <param name="amount"></param>
        /// <param name="price"></param>
        public void AddStilladsPriceToDB(int? id, double price)
        {
            DBConnector.ConnectToDB();

            string sqlComm = @"insert into Murer.AmountRegister (ProjectHouseId,StilladsAllPrice)
                               Select ProjectHouseId,@Price
                               from murer.ProjectHouse
                               where ProjectHouseId = @ProjectHouseId";
            SqlCommand cmd = new(sqlComm, DBConnector.sqlConnection);

            cmd.Parameters.AddWithValue(@"ProjectHouseId", id);
            cmd.Parameters.AddWithValue(@"Price", price);

            if (cmd.ExecuteNonQuery() > 0)
            {
                Console.WriteLine("StilladsAllPrice oprettet. ");
            }

            DBConnector.DisconnectToDB();
        }

        /// <summary>
        /// det her er hvis huset er under 3 meter og gavl er højrer end 3 meter .
        /// </summary>
        /// <param name="id"></param>
        /// <param name="amount"></param>
        /// <param name="price"></param>
        public void AddGavlStilladsPriceToDB(int? id, double price)
        {
            DBConnector.ConnectToDB();

            string sqlComm = @"insert into Murer.AmountRegister (ProjectHouseId,StilladsGavlOnly)
                               Select ProjectHouseId,@Price
                               from murer.ProjectHouse
                               where ProjectHouseId = @ProjectHouseId";
            SqlCommand cmd = new(sqlComm, DBConnector.sqlConnection);

            cmd.Parameters.AddWithValue(@"ProjectHouseId", id);
            cmd.Parameters.AddWithValue(@"Price", price);

            if (cmd.ExecuteNonQuery() > 0)
            {
                Console.WriteLine("StilladsGavlOnly oprettet. ");
            }

            DBConnector.DisconnectToDB();
        }

        #endregion Husets højde og stillads samt gavl

        #region Pris på fugning hvis bruger har valgt ja (fals fugning ) samt alt beregninger til fals isolering

        /// <summary>
        /// pris bliver beregnet udfra m2 fra både vinduer og dør
        /// </summary>
        /// <param name="amount"></param>
        /// <returns></returns>
        public double GetPriceOfIsFugningDoorsAndWindow(ProjectHouse amount)
        {
            string fugning = "FugningDoorsAndWindowPrM";
            double price = 0;
            double door = GetAmountOfFalsIsoleringByDoorM2(amount);
            double windows = GetAmountOfFalsIsoleringByWindowsM2(amount);

            price = door + windows * (double)_addition.ReadByAdditionIdPriceOnly(fugning);

            return price;
        }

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

        public void AddFugningDoorsAndWindowPrMPriceToDB(int? id, double price)
        {
            DBConnector.ConnectToDB();

            string sqlComm = @"insert into Murer.AmountRegister (ProjectHouseId,FugningDoorsAndWindowPricePrM)
                               Select ProjectHouseId,@Price
                               from murer.ProjectHouse
                               where ProjectHouseId = @ProjectHouseId";
            SqlCommand cmd = new(sqlComm, DBConnector.sqlConnection);

            cmd.Parameters.AddWithValue(@"ProjectHouseId", id);
            cmd.Parameters.AddWithValue(@"Price", price);

            if (cmd.ExecuteNonQuery() > 0)
            {
                Console.WriteLine("FugningDoorsAndWindowPricePrM oprettet. ");
            }

            DBConnector.DisconnectToDB();
        }

        #endregion Pris på fugning hvis bruger har valgt ja (fals fugning ) samt alt beregninger til fals isolering

        #region filt

        /// <summary>
        /// her smides igen reader med personid og project id ved hjælp af reader(id,project)
        /// </summary>
        /// <param name="amount"></param>
        /// <returns></returns>
        public double GetAmountOfFilt(ProjectHouse amount)
        {
            double result = amount.HouseOverAllM2 * 2.1 / 20;
            return Math.Ceiling(result);
        }

        public double FiltsPriceMaterial(string itemnumber, double amount)
        {
            double price = 0;
            foreach (Materials item in _getItemNumber.ReadItemNumber(itemnumber))
            {
                price = amount * (double)item.Price;
            }
            return price;
        }

        public double FiltPriceAddition(double amount)
        {
            string filts = "FiltsningPrM2";
            double price = 0;
            price = amount * (double)_addition.ReadByAdditionIdPriceOnly(filts);

            return price;
        }

        public void AddFiltsPriceToDB(int? id, double price)
        {
            DBConnector.ConnectToDB();

            string sqlComm = @"insert into Murer.AmountRegister (FiltsningPrM2,FugningDoorsAndWindowPricePrM)
                               Select ProjectHouseId,@Price
                               from murer.ProjectHouse
                               where ProjectHouseId = @ProjectHouseId";
            SqlCommand cmd = new(sqlComm, DBConnector.sqlConnection);

            cmd.Parameters.AddWithValue(@"ProjectHouseId", id);
            cmd.Parameters.AddWithValue(@"Price", price);

            if (cmd.ExecuteNonQuery() > 0)
            {
                Console.WriteLine("FugningDoorsAndWindowPricePrM oprettet. ");
            }

            DBConnector.DisconnectToDB();
        }

        #endregion filt

        #region Kvaderhjørne beregner

        public double GetAmountOfKvaderHjorner(ProjectHouse amount)
        {
            double kvaderamount = 0;
            kvaderamount = amount.HouseHeight * amount.AmountOfHjorner / 40;

            return kvaderamount;
        }

        public double GetAmountOfKvaderHjornerPrice(ProjectHouse amount)
        {
            string kvader = "KvaderHjoner"; // skal hentes fra Addition i sql
            double totalPrice = 0;
            double kvaderamount = 0;
            kvaderamount = GetAmountOfKvaderHjorner(amount);
            totalPrice = kvaderamount * (double)_addition.ReadByAdditionIdPriceOnly(kvader);
            return totalPrice;
        }

        public void AddKvaderHjornerPriceToDB(int? personid, double amount, double price)
        {
            DBConnector.ConnectToDB();

            string sqlComm = @"insert into Murer.AmountRegister (ProjectHouseId,KvaderHjorneAmount,KvaderHjornePrice)
                               Select ProjectHouseId, @Amount,@Price
                               from murer.ProjectHouse
                               where ProjectHouseId = @ProjectHouseId";
            SqlCommand cmd = new(sqlComm, DBConnector.sqlConnection);

            cmd.Parameters.AddWithValue(@"ProjectHouseId", personid);
            cmd.Parameters.AddWithValue(@"Amount", amount);
            cmd.Parameters.AddWithValue(@"Price", price);

            if (cmd.ExecuteNonQuery() > 0)
            {
                Console.WriteLine("Kvaderhjørne er tilføjet. ");
            }

            DBConnector.DisconnectToDB();
        }

        #endregion Kvaderhjørne beregner

        #region Skifer Sektion

        /// <summary>
        /// her skal du smide i razor reader med id og projekt id for at fange de rigtige mål .
        /// </summary>
        /// <param name="amount"></param>
        /// <returns></returns>
        public double GetAmountOfSkifer(ProjectHouse amount)
        {
            double total =
            amount.WindowsLenght1 +
            amount.WindowsLenght2 +
            amount.WindowsLenght3 +
            amount.WindowsLenght4 +
            amount.WindowsLenght5 +
            amount.WindowsLenght6 +
            amount.WindowsLenght7 +
            amount.WindowsLenght8 +
            amount.WindowsLenght9 +
            amount.WindowsLenght10 +
            amount.WindowsLenght11 +
            amount.WindowsLenght12 +
            amount.WindowsLenght13 +
            amount.WindowsLenght14 +
            amount.WindowsLenght15 +
            amount.WindowsLenght16 +
            amount.WindowsLenght17 +
            amount.WindowsLenght18 +
            amount.WindowsLenght19 +
            amount.WindowsLenght20;

            return total / 1000;
        }

        /// <summary>
        /// min paramter skal være fra razor som beregner skifer ved hjælp af personid og projektid  , så i razor smider du bare AmountOfSkifer i methoden .
        /// </summary>
        /// <param name="amount"></param>
        /// <returns></returns>
        public double GetSkiferPriceAddition(double amount)
        {
            string addition = "SaalbaenkSkiferPrMeter";
            double price = 0;

            price = amount * (double)_addition.ReadByAdditionIdPriceOnly(addition);

            return Math.Round(price, 2);
        }

        public double SkiferPriceMaterials(ProjectHouse amount)
        {
            double price = 0;
            int counter = 20;

            for (int i = 0; i < counter; ++i)
            {
                double windowLength = 0;

                switch (i)
                {
                    case 0:
                        windowLength = amount.WindowsLenght1;
                        break;

                    case 1:
                        windowLength = amount.WindowsLenght2;
                        break;

                    case 2:
                        windowLength = amount.WindowsLenght3;
                        break;

                    case 3:
                        windowLength = amount.WindowsLenght4;
                        break;

                    case 4:
                        windowLength = amount.WindowsLenght5;
                        break;

                    case 5:
                        windowLength = amount.WindowsLenght6;
                        break;

                    case 6:
                        windowLength = amount.WindowsLenght7;
                        break;

                    case 7:
                        windowLength = amount.WindowsLenght8;
                        break;

                    case 8:
                        windowLength = amount.WindowsLenght9;
                        break;

                    case 9:
                        windowLength = amount.WindowsLenght10;
                        break;

                    case 10:
                        windowLength = amount.WindowsLenght11;
                        break;

                    case 11:
                        windowLength = amount.WindowsLenght12;
                        break;

                    case 12:
                        windowLength = amount.WindowsLenght13;
                        break;

                    case 13:
                        windowLength = amount.WindowsLenght14;
                        break;

                    case 14:
                        windowLength = amount.WindowsLenght15;
                        break;

                    case 15:
                        windowLength = amount.WindowsLenght16;
                        break;

                    case 16:
                        windowLength = amount.WindowsLenght17;
                        break;

                    case 17:
                        windowLength = amount.WindowsLenght18;
                        break;

                    case 18:
                        windowLength = amount.WindowsLenght19;
                        break;

                    case 19:
                        windowLength = amount.WindowsLenght20;
                        break;
                }

                if (windowLength > 100 && windowLength < 1210)
                {
                    //Console.WriteLine("du er i 1 ");
                    price += GetAnyPriceFromItemNumberMaterials("68202164592");
                    ShowMaterials("68202164592");
                }

                if (windowLength > 1210 && windowLength < 1330)
                {
                    //Console.WriteLine("du er i 2 ");
                    price += GetAnyPriceFromItemNumberMaterials("68202164593");
                }

                if (windowLength > 1330 && windowLength < 1450)
                {
                    //Console.WriteLine("du er i 3");
                    price += GetAnyPriceFromItemNumberMaterials("68202164594");
                }

                if (windowLength > 1450 && windowLength < 1550)
                {
                    //Console.WriteLine("du er i 4 ");
                    price += GetAnyPriceFromItemNumberMaterials("68202164595");
                }
                if (windowLength > 1550 && windowLength < 1800)
                {
                    //Console.WriteLine("du er i 5 ");
                    price += GetAnyPriceFromItemNumberMaterials("68202164597");
                }
                if (windowLength > 1800 && windowLength < 2000)
                {
                    //Console.WriteLine("du er i 6 ");
                    price += GetAnyPriceFromItemNumberMaterials("68202164599");
                }
                if (windowLength > 2000 && windowLength < 2200)
                {
                    //Console.WriteLine("du er i 7 ");
                    price += GetAnyPriceFromItemNumberMaterials("68202164600");
                }
                if (windowLength > 2200 && windowLength < 2420)
                {
                    //Console.WriteLine("du er i mellem 2200-2420 som der vil blive bestilt 2x1210 ");
                    price += GetAnyPriceFromItemNumberMaterials("68202164592") * 2;
                }
                if (windowLength > 2420 && windowLength < 2660)
                {
                    //Console.WriteLine("du er i 2420-2660 som bestiler 2x1330mm  ");
                    price += GetAnyPriceFromItemNumberMaterials("68202164593") * 2;
                }
                if (windowLength > 2660 && windowLength < 2900)
                {
                    //Console.WriteLine("du er i 2660-2900 som bestiler 2x1554mm  ");
                    price += GetAnyPriceFromItemNumberMaterials("68202164594") * 2;
                }
                if (windowLength > 2900 && windowLength < 3600)
                {
                    //Console.WriteLine("du er i 2900-3600 som bestiler 2x1554mm  ");
                    price += GetAnyPriceFromItemNumberMaterials("68202164597") * 2;
                }
                if (windowLength > 3600 && windowLength < 4400)
                {
                    //Console.WriteLine("du er i 3600-4400 som bestiler 2x2200  ");
                    price += GetAnyPriceFromItemNumberMaterials("68202164600") * 2;
                }
                if (windowLength > 4400 && windowLength < 5400)
                {
                    //Console.WriteLine("du er i 4400-5400 som bestiler 3x1800  ");
                    price += GetAnyPriceFromItemNumberMaterials("68202164597") * 2;
                }
            }

            return price;
        }

        #endregion

        #region

        #endregion

        #region

        #endregion

        /// Windows section

        //filts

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