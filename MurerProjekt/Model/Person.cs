using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Net.Cache;
using System.Text;

namespace MurerProjekt.Model
{
    public class Person
    {
        public int PersonId { get; set; }
        private int _isAdmin;
        private int _isEmployee;
        private string _firstName;
        private string _lastName;
        private string _email;
        private string _phoneNumber;
        private string _address;
        private string _cityName;
        private int _postCode;
        public DateOnly DateOfBirth { get; set; }
        public int Age { get; set; }
        private string _userName;
        private string _userPassword;
        private string _userPasswordConfirm;

        /// <summary>
        /// properties
        /// </summary>

        public int IsEmployee
        {
            get { return _isEmployee; }
            set
            {
                if (value == 1990)
                {
                    _isEmployee = 1;
                }
                else
                {
                    _isEmployee = 0;
                }
            }
        }

        public int IsAdmin
        {
            get { return _isAdmin; }
            set
            {
                if (value == 2007)
                {
                    _isAdmin = 1;
                }
                else
                {
                    _isAdmin = 0;
                }
            }
        }

        public string FirstName
        {
            get { return char.ToUpper(_firstName[0]) + _firstName.Substring(1).ToLower(); }
            set
            {
                if (string.IsNullOrWhiteSpace(value) || value.Trim().Length < 2)
                {
                    throw new ArgumentException("Navn skal være min. 2 bogstaver ");
                }

                foreach (char name in value.Trim())
                {
                    if (char.IsLetter(name) == false && name != '-')
                    {
                        throw new ArgumentException("Navn må kun indeholde bogstaver og bindstreg (-) ");
                    }
                }

                _firstName = value.Trim();
            }
        }

        public string LastName
        {
            get { return char.ToUpper(_lastName[0]) + _lastName.Substring(1).ToLower(); }
            set
            {
                if (string.IsNullOrWhiteSpace(value) || value.Trim().Length < 2)
                {
                    throw new ArgumentException("Navn skal være min. 2 bogstaver ");
                }

                foreach (char name in value.Trim())
                {
                    if (char.IsLetter(name) == false && name != '-')
                    {
                        throw new ArgumentException("Navn må kun indeholde bogstaver og bindstreg (-) ");
                    }
                }
                _lastName = value;
            }
        }

        public string Email
        {
            get { return _email; }
            set
            {
                if (string.IsNullOrWhiteSpace(value) || value.Trim().Length < 5 || !value.Contains('@') || !value.Contains('.'))
                {
                    throw new ArgumentException("Email skal indeholde (@) og (.), prøv igen. ");
                }
                _email = value;
            }
        }

        public string PhoneNumber
        {
            get { return _phoneNumber; }
            set
            {
                if (string.IsNullOrWhiteSpace(value) || value.Trim().Length < 8)
                {
                    throw new ArgumentException("Telefon nummer skal min. indeholde 8 tal, prøv igen!");
                }
                foreach (char phone in value)
                {
                    if (char.IsNumber(phone) == false && phone != '+')
                    {
                        throw new ArgumentException("kun tal tilladt, prøv igen!");
                    }
                }
                _phoneNumber = value;
            }
        }

        public string Address
        {
            get { return char.ToUpper(_address[0]) + _address.Substring(1).ToLower(); }
            set
            {
                if (string.IsNullOrWhiteSpace(value) || value.Trim().Length < 2)
                {
                    throw new ArgumentException("Navn skal være min. 2 bogstaver ");
                }
                _address = value;
            }
        }

        public string CityName
        {
            get { return _cityName; }
            set
            {
                if (string.IsNullOrWhiteSpace(value) || value.Trim().Length < 2)
                {
                    throw new ArgumentException("Bynavn skal være min. 2 bogstaver ");
                }
                foreach (char name in value)
                {
                    if (char.IsLetter(name) == false && char.IsSeparator(name) == false)
                    {
                        throw new ArgumentException("Navn må kun indeholde bogstaver og bindstreg (-) ");
                    }
                }
                _cityName = value;
            }
        }

        public int PostCode
        {
            get { return _postCode; }
            set
            {
                if (value > 9999 && value > 0000)
                {
                    throw new ArgumentException("Post nummer har 3-4 cifre , prøv igen . ");
                }
                _postCode = value;
            }
        }

        public string UserName
        {
            get { return _userName; }
            set
            {
                if (string.IsNullOrWhiteSpace(value) || value.Trim().Length < 2)
                {
                    throw new ArgumentException("Navn skal være min. 2 bogstaver ");
                }

                _userName = value;
            }
        }

        public string UserPassword
        {
            get { return _userPassword; }
            set
            {
                bool hasSymbol = false;
                bool hasLetter = false;
                bool hasNumber = false;
                bool isUpper = false;
                bool isLower = false;
                if (string.IsNullOrWhiteSpace(value) || value.Trim().Length < 8)
                {
                    throw new ArgumentException("kodet skal indeholde min. 8 tegn består af bogstaver , cifre og symbol.");
                }

                foreach (char pass in value)
                {
                    if (char.IsSymbol(pass) || char.IsPunctuation(pass))
                    {
                        hasSymbol = true;
                    }
                    if (char.IsLetter(pass))
                    {
                        hasLetter = true;
                    }
                    if (char.IsNumber(pass))
                    {
                        hasNumber = true;
                    }
                    if (char.IsUpper(pass))
                    {
                        isUpper = true;
                    }
                    if (char.IsLower(pass))
                    {
                        isLower = true;
                    }
                }

                if (hasSymbol == false)
                {
                    throw new ArgumentException("koden mangler symbol. ");
                }
                if (hasLetter == false)
                {
                    throw new ArgumentException("koden mangler bogstaver , prøv igen. ");
                }
                if (hasNumber == false)
                {
                    throw new ArgumentException("koden mangler tal , prøv igen. ");
                }
                if (isUpper == false)
                {
                    throw new ArgumentException("koden skal indeholde stor bogstaver, prøv igen. ");
                }
                if (isLower == false)
                {
                    throw new ArgumentException("koden skal indeholde små bogstaver, prøv igen. ");
                }
                _userPassword = value;
            }
        }

        public string UserPasswordConfirm
        {
            get { return _userPasswordConfirm; }
            set
            {
                bool isIdentical = false;
                if (UserPassword == value)
                {
                    isIdentical = true;
                }
                if (isIdentical == false)
                {
                    throw new ArgumentException("kodeordet er ikke identisk");
                }

                _userPasswordConfirm = value;
            }
        }

        /// <summary>
        /// Constructor
        /// </summary>
        public Person()
        {
        }

        public override string ToString()
        {
            string admin = "";
            string employee = "";
            if (IsAdmin > 0)
            {
                admin = "Ja";
            }
            if (IsAdmin < 1)
            {
                admin = "Nej";
            }
            if (IsEmployee > 0)
            {
                employee = "Ja";
            }
            if (IsEmployee < 1)
            {
                employee = "Nej";
            }
            return $"Er adminstrator : {admin}\n" +
                        $"Er Medarbejder : {employee}\n" +
                        $"Fornavn: {FirstName}\n" +
                        $"Efternavn: {LastName}\n" +
                        $"Email: {Email}\n" +
                        $"Telefon nummber: {PhoneNumber}\n" +
                        $"Adresse: {Address}\n" +
                        $"Bynavn: {CityName}\n" +
                        $"Postnummer: {PostCode}\n" +
                        $"Alder: {Age}\n" +
                        $"Brugernavn: {UserName}\n" +
                        $"Kodetordet: {UserPassword}\n";
        }
    }
}