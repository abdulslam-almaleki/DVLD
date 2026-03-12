using System;
using System.Data;
using DriverDataAccess;
using DVLD.Business;

namespace Driver.Business
{
    public class clsDrivers
    {
        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;

        public int DriverID { get; set; }
        public int PersonID { get; set; }
        public int CreatedByUserID { get; set; }
        public object CreatedDate { get; set; }

        public clsPerson PersonInfo;
        public clsDrivers()
        {
            this.DriverID = -1;
            this.PersonID = default(int);
            this.CreatedByUserID = default(int);
            this.CreatedDate = default(object);
            Mode = enMode.AddNew;
        }

        private clsDrivers(int DriverID, int PersonID, int CreatedByUserID, object CreatedDate)
        {
            this.DriverID = DriverID;
            this.PersonID = PersonID;
            this.CreatedByUserID = CreatedByUserID;
            this.CreatedDate = CreatedDate;
            PersonInfo = clsPerson.Find(PersonID);

            Mode = enMode.Update;
        }

        public static clsDrivers FindByID(int DriverID)
        {
            int _PersonID = default(int);
            int _CreatedByUserID = default(int);
            object _CreatedDate = default(object);

            bool isFound = DriversDataAccess.GetDriversInfoByID(DriverID, ref _PersonID, ref _CreatedByUserID, ref _CreatedDate);

            if (isFound)
                return new clsDrivers(DriverID, _PersonID, _CreatedByUserID, _CreatedDate);
            else
                return null;
        }
        public static clsDrivers FindByPersonID(int PersonID)
        {
            int _DriverID = default(int);
            int _CreatedByUserID = default(int);
            object _CreatedDate = default(object);

            bool isFound = DriversDataAccess.GetDriversInfoByPersonID(ref _DriverID,  PersonID, ref _CreatedByUserID, ref _CreatedDate);

            if (isFound)
                return new clsDrivers(_DriverID, PersonID, _CreatedByUserID, _CreatedDate);
            else
                return null;
        }

        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew: if (_AddNew()) { Mode = enMode.Update; return true; } return false;
                case enMode.Update: return _Update();
            } return false;
        }

        private bool _AddNew() { this.DriverID = DriversDataAccess.AddNew(this.PersonID, this.CreatedByUserID, this.CreatedDate); return (this.DriverID != -1); }
        private bool _Update() => DriversDataAccess.Update(this.DriverID, this.PersonID, this.CreatedByUserID, this.CreatedDate);

        public static DataTable GetAll() => DriversDataAccess.GetAll();
        public static bool Delete(int DriverID) => DriversDataAccess.Delete(DriverID);
        public static DataTable GetLicenses(int DriverID)
        {
            return clsLicense.GetLicensesByDriver(DriverID);
        }
        public static DataTable GetInternationalLicenses(int DriverID)
        {
            return clsInternationalLicense.GetDriverInternationalLicenses(DriverID);
        }

    }
}
