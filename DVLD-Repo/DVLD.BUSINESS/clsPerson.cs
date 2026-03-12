using BusinessLayer;
using DVLD.DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD.Business
{
    public class clsPerson
    {
        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;
        public int PersonID { get; set; }
        public string NationalNo { get; set; }
        public string FirstName { get; set; }
        public string SecondName { get; set; }
        public string ThirdName { get; set; }
        public string LastName { get; set; }
        public string FullName { get { return FirstName + " " + SecondName + " " + LastName; } }

        public DateTime DateOfBirth { get; set; }
        public int Gendor { get; set; }
        public string Address { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public int CountryID { get; set; }
        public string ImagePath { get; set; }
        public clsCountry CountryInfo { get; set; }
        public clsPerson()
        {
            this.PersonID = -1;
            this.NationalNo = "";
            this.FirstName = "";
            this.SecondName = "";
            this.ThirdName = "";
            this.LastName = "";
            this.DateOfBirth = DateTime.MinValue;
            this.Gendor = -1;
            this.Address = "";
            this.Phone = "";
            this.Email = "";
            this.CountryID = -1;
            this.ImagePath = "";
            Mode = enMode.AddNew;
        }
        private clsPerson(int PersonID, string NationalNo, string FirstName, string SecondName,
                      string ThirdName, string LastName, DateTime DateOfBirth, int Gendor,
                      string Address, string Phone, string Email, int CountryID,
                      string ImagePath)
        {
            this.PersonID = PersonID;
            this.NationalNo = NationalNo;
            this.FirstName = FirstName;
            this.SecondName = SecondName;
            this.ThirdName = ThirdName;
            this.LastName = LastName;
            this.DateOfBirth = DateOfBirth;
            this.Gendor = Gendor;
            this.Address = Address;
            this.Phone = Phone;
            this.Email = Email;
            this.CountryID = CountryID;
            this.ImagePath = ImagePath;
            this.CountryInfo = clsCountry.Find(CountryID);
            Mode = enMode.Update;
        }
        private bool _AddNew()
        {
            this.PersonID = PersonDataAccess.AddNew(
                this.NationalNo,
                this.FirstName,
                this.SecondName,
                this.ThirdName,
                this.LastName,
                this.DateOfBirth,
                this.Gendor,
                this.Address,
                this.Phone,
                this.Email,
                this.CountryID,
                this.ImagePath
            );
            return (this.PersonID != -1);
        }
        private bool _Update()
        {
            return PersonDataAccess.Update(
                this.PersonID,
                this.NationalNo,
                this.FirstName,
                this.SecondName,
                this.ThirdName,
                this.LastName,
                this.DateOfBirth,
                this.Gendor,
                this.Address,
                this.Phone,
                this.Email,
                this.CountryID,
                this.ImagePath
            );
        }
        public static clsPerson Find(int ID)
        
        {
            int Gendor = -1;
            string NationalNo = "", FirstName = "", SecondName = "", ThirdName = "", LastName = "",
                  Address = "", Phone = "", Email = "", ImagePath = "";
            DateTime DateOfBirth = DateTime.MinValue;
            int CountryID = -1;

            if (PersonDataAccess.GetPeopleInfoByID(ID, ref NationalNo, ref FirstName, ref SecondName,
                                         ref ThirdName, ref LastName, ref DateOfBirth, ref Gendor,
                                         ref Address, ref Phone, ref Email, ref CountryID,
                                         ref ImagePath))
                return new clsPerson(ID, NationalNo, FirstName, SecondName, ThirdName, LastName,
                                 DateOfBirth, Gendor, Address, Phone, Email, CountryID,
                                 ImagePath);
            else
                return null;
        }
        public static clsPerson Find(string NationalNo)
        {
            int Gendor = -1;
            int ID = -1;
            string  FirstName = "", SecondName = "", ThirdName = "", LastName = "",
                  Address = "", Phone = "", Email = "", ImagePath = "";
            DateTime DateOfBirth = DateTime.MinValue;
            int CountryID = -1;

            if (PersonDataAccess.FindByNo(ref ID,  NationalNo, ref FirstName, ref SecondName,
                                         ref ThirdName, ref LastName, ref DateOfBirth, ref Gendor,
                                         ref Address, ref Phone, ref Email, ref CountryID,
                                         ref ImagePath))
                return new clsPerson(ID, NationalNo, FirstName, SecondName, ThirdName, LastName,
                                 DateOfBirth, Gendor, Address, Phone, Email, CountryID,
                                 ImagePath);
            else
                return null;
        }
        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNew())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.Update:
                    return _Update();
            }
            return false;
        }
        public static DataTable GetAll()
        {
            return PersonDataAccess.GetAll();
        }
        public static bool Delete(int ID)
        {
            return PersonDataAccess.Delete(ID);
        }
        public static bool IsPersonExist(int ID)
        {
            return PersonDataAccess.IsPersonExist(ID);
        }
        public static bool IsPersonExist(string NationalNo)
        {
            return PersonDataAccess.IsPersonExist(NationalNo);
        }
    }
}