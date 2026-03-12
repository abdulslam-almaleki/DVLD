using System;
using System.Data;
using DetainedLicenses.DataAccess;
using DVLD.Business;

namespace DetainedLicenses
{
    public class clsDetainedLicenses
    {
        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;

        public int DetainID { get; set; }
        public int LicenseID { get; set; }
        public object DetainDate { get; set; }
        public object FineFees { get; set; }
        public int CreatedByUserID { get; set; }
        public bool IsReleased { get; set; }
        public object ReleaseDate { get; set; }
        public int ReleasedByUserID { get; set; }
        public int ReleaseApplicationID { get; set; }
        public clsUser CreatedByUserInfo {  get; set; }
        public clsUser ReleasedByUserInfo {  get; set; }

        public clsDetainedLicenses()
        {
            this.DetainID = -1;
            this.LicenseID = default(int);
            this.DetainDate = default(object);
            this.FineFees = default(object);
            this.CreatedByUserID = default(int);
            this.IsReleased = default(bool);
            this.ReleaseDate = default(object);
            this.ReleasedByUserID = -1;
            this.ReleaseApplicationID = -1;
            Mode = enMode.AddNew;
        }

        private clsDetainedLicenses(int DetainID, int LicenseID, object DetainDate, object FineFees, int CreatedByUserID, bool IsReleased, object ReleaseDate, int ReleasedByUserID, int ReleaseApplicationID)
        {
            this.DetainID = DetainID;
            this.LicenseID = LicenseID;
            this.DetainDate = DetainDate;
            this.FineFees = FineFees;
            this.CreatedByUserID = CreatedByUserID;
            this.IsReleased = IsReleased;
            this.ReleaseDate = ReleaseDate;
            this.ReleasedByUserID = ReleasedByUserID;
            this.ReleaseApplicationID = ReleaseApplicationID;
            this.CreatedByUserInfo = clsUser.Find(CreatedByUserID);
            this.ReleasedByUserInfo = clsUser.Find(ReleasedByUserID);
            Mode = enMode.Update;
        }

        public static clsDetainedLicenses Find(int DetainID)
        {
            int _LicenseID = default(int);
            object _DetainDate = default(object);
            object _FineFees = default(object);
            int _CreatedByUserID = default(int);
            bool _IsReleased = default(bool);
            object _ReleaseDate = default(object);
            int _ReleasedByUserID = default(int);
            int _ReleaseApplicationID = default(int);

            bool isFound = DetainedLicensesDataAccess.GetDetainedLicensesInfoByID(DetainID, ref _LicenseID, ref _DetainDate, ref _FineFees, ref _CreatedByUserID, ref _IsReleased, ref _ReleaseDate, ref _ReleasedByUserID, ref _ReleaseApplicationID);

            if (isFound)
                return new clsDetainedLicenses(DetainID, _LicenseID, _DetainDate, _FineFees, _CreatedByUserID, _IsReleased, _ReleaseDate, _ReleasedByUserID, _ReleaseApplicationID);
            else
                return null;
        }
        public static clsDetainedLicenses FindByLicenseID(int LicenseID)
        {
            int DetainID = default(int);
            object _DetainDate = default(object);
            object _FineFees = default(object);
            int _CreatedByUserID = default(int);
            bool _IsReleased = default(bool);
            object _ReleaseDate = default(object);
            int _ReleasedByUserID = default(int);
            int _ReleaseApplicationID = default(int);

            bool isFound = DetainedLicensesDataAccess.GetDetainedLicensesInfoByLicenseID(ref DetainID, LicenseID, ref _DetainDate, ref _FineFees, ref _CreatedByUserID, ref _IsReleased, ref _ReleaseDate, ref _ReleasedByUserID, ref _ReleaseApplicationID);

            if (isFound)
                return new clsDetainedLicenses(DetainID, LicenseID, _DetainDate, _FineFees, _CreatedByUserID, _IsReleased, _ReleaseDate, _ReleasedByUserID, _ReleaseApplicationID);
            else
                return null;
        }

        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew: if (_AddNew()) { Mode = enMode.Update; return true; } return false;
                case enMode.Update: return _Update();
            }
            return false;
        }

        private bool _AddNew()
        {
            this.DetainID = DetainedLicensesDataAccess.AddNew(this.LicenseID, this.DetainDate,
                this.FineFees, this.CreatedByUserID, this.IsReleased, this.ReleaseDate, this.ReleasedByUserID,
                this.ReleaseApplicationID); return (this.DetainID != -1);
        }
        private bool _Update() => DetainedLicensesDataAccess.Update(this.DetainID, this.LicenseID, this.DetainDate, this.FineFees, this.CreatedByUserID, this.IsReleased, this.ReleaseDate, this.ReleasedByUserID, this.ReleaseApplicationID);

        public static DataTable GetAll() => DetainedLicensesDataAccess.GetAll();
        public static bool Delete(int DetainID) => DetainedLicensesDataAccess.Delete(DetainID);

        public static bool IsLicenseDetained(int LicenseID)
        {
             return DetainedLicensesDataAccess.IsLicenseDetained(LicenseID);    
        }

        public bool ReleaseLicense(int ReleasedByUserID,int ReleaseApplicationID)
        {
            return DetainedLicensesDataAccess.ReleaseLicense(this.DetainID,DateTime.Now, ReleasedByUserID, ReleaseApplicationID);
        }
    }
}
