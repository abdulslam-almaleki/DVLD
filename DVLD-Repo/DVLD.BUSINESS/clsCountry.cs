using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer
{
    public class clsCountry
    {
        enum enMode { Updated = 1, AddNewCountry = 2 };
        enMode _Mode = enMode.AddNewCountry;
        public int ID { set; get; }
        public string CountryName { set; get; }
        public clsCountry()
        {
            ID = -1;
            CountryName = string.Empty;
            _Mode = enMode.AddNewCountry;

        }
        public clsCountry(string CountryName)
        {
            this.ID = -1;
            this.CountryName = CountryName;

            _Mode = enMode.AddNewCountry;
        }
        public clsCountry(int ID, string CountryName)
        {
            this.ID = ID;
            this.CountryName = CountryName;

            _Mode = enMode.Updated;
        }
        public static DataTable GetAllCountries()
        {
            return DataLayer.CountryDataAccess.GetAllCountries();
        }
        private bool _AddNewCountry()
        {
            this.ID = DataLayer.CountryDataAccess.AddNewCountry(this.CountryName);
            Console.WriteLine("Inserted Country ID: " + this.ID);
            return this.ID != -1;
        }
        private bool Update()
        {

            return DataLayer.CountryDataAccess.Update(this.ID, this.CountryName);

        }
        public static clsCountry Find(int ID)
        {
            string CountryName = string.Empty;


            if (DataLayer.CountryDataAccess.GetCountryByID(ID, ref CountryName))
            {
                return new clsCountry(ID, CountryName);
            }

            return null;
        }
        public static clsCountry Find(string CountryName)
        {
            int CountryId = -1;


            if (DataLayer.CountryDataAccess.GetCountryByName(ref CountryId, CountryName))
            {
                return new clsCountry(CountryId, CountryName);
            }

            return null;
        }
        public bool Save()
        {

            switch (_Mode)
            {
                case enMode.AddNewCountry:
                    if (_AddNewCountry())
                    {

                        _Mode = enMode.Updated;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.Updated:

                    return Update();

            }




            return false;
        }
        public static bool Delete(int ID)
        {
            return DataLayer.CountryDataAccess.Delete(ID);
        }
    }
}
