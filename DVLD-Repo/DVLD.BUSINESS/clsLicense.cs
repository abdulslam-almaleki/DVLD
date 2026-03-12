using DetainedLicenses;
using Driver.Business;
using DVLD.DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD.Business
{
    public class clsLicense
    {
        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;

        public enum enIssueReason { FirstTime = 1, Renew = 2, DamagedReplacement=3, LostReplacement = 4 }
        public int LicenseID { get; set; }
        public int ApplicationID { get; set; }
        public int DriverID { get; set; }
        public int LicenseClass { get; set; }
        public DateTime IssueDate { get; set; }
        public DateTime ExpirationDate { get; set; }
        public string Notes { get; set; }
        public decimal Fees { get; set; }
        public bool IsActive { get; set; }
        public int CreatedByUserID { get; set; }
        public enIssueReason IssueReason { get; set; }
        public string IssueReasonText { get { return GetIssueReasonText(this.IssueReason); } }
        public bool IsDetained
        {
            get { return clsDetainedLicenses.IsLicenseDetained(this.LicenseID); }
        }
        public clsApplication ApplicationInfo;
        public clsDrivers DriverInfo;
        public clsLicenseClass LicenseClassInfo;
        public clsDetainedLicenses DetainedInfo;

        public clsLicense()
        {
            this.LicenseID = -1;
            this.ApplicationID = -1;
            this.DriverID = -1;
            this.LicenseClass = -1;
            this.IssueDate = DateTime.MinValue;
            this.ExpirationDate = DateTime.MinValue;
            this.Notes = "";
            this.Fees = 0;
            this.IsActive = false;
            this.IssueReason = enIssueReason.FirstTime;
            this.CreatedByUserID = -1;
            Mode = enMode.AddNew;
        }

        private clsLicense(int LicenseID, int ApplicationID, int DriverID, int LicenseClass,
                          DateTime IssueDate, DateTime ExpirationDate, string Notes,
                          decimal Fees, bool IsActive, enIssueReason IssueReason, int CreatedByUserID)
        {
            this.LicenseID = LicenseID;
            this.ApplicationID = ApplicationID;
            this.DriverID = DriverID;
            this.LicenseClass = LicenseClass;
            this.IssueDate = IssueDate;
            this.ExpirationDate = ExpirationDate;
            this.Notes = Notes;
            this.Fees = Fees;
            this.IsActive = IsActive;
            this.IssueReason = IssueReason;
            this.CreatedByUserID = CreatedByUserID;

            DriverInfo = clsDrivers.FindByID(this.DriverID);
            LicenseClassInfo = clsLicenseClass.FindByLicenseClassID(this.LicenseClass);
            ApplicationInfo = clsApplication.FindBaseApplication(this.ApplicationID);
            DetainedInfo = clsDetainedLicenses.FindByLicenseID(this.LicenseID);

            Mode = enMode.Update;
        }

        private bool _AddNew()
        {
            this.LicenseID = LicenseDataAccess.AddNew(
                this.ApplicationID,
                this.DriverID,
                this.LicenseClass,
                this.IssueDate,
                this.ExpirationDate,
                this.Notes,
                this.Fees,
                this.IsActive,
               (int)this.IssueReason,
                this.CreatedByUserID
            );
            return (this.LicenseID != -1);
        }

        private bool _Update()
        {
            return LicenseDataAccess.Update(
                this.LicenseID,
                this.ApplicationID,
                this.DriverID,
                this.LicenseClass,
                this.IssueDate,
                this.ExpirationDate,
                this.Notes,
                this.Fees,
                this.IsActive,
                (int)this.IssueReason,
                this.CreatedByUserID
            );
        }

        public static clsLicense Find(int LicenseID)
        {
            int ApplicationID = -1, DriverID = -1, LicenseClass = -1;
            DateTime IssueDate = DateTime.MinValue, ExpirationDate = DateTime.MinValue;
            string Notes = "";
            decimal Fees = 0;
            bool IsActive = false;
            int IssueReason = (int)enIssueReason.FirstTime;
            int CreatedByUserID = -1;

            if (LicenseDataAccess.FindByID(LicenseID, ref ApplicationID, ref DriverID, ref LicenseClass,
                                          ref IssueDate, ref ExpirationDate, ref Notes, ref Fees,
                                          ref IsActive, ref IssueReason, ref CreatedByUserID))
            {
                return new clsLicense(LicenseID, ApplicationID, DriverID, LicenseClass,
                                    IssueDate, ExpirationDate, Notes, Fees, IsActive,
                                   (enIssueReason) IssueReason, CreatedByUserID);
            }
            else
            {
                return null;
            }
        }

        public static clsLicense FindByApplicationID(int ApplicationID)
        {
            int LicenseID = -1, DriverID = -1, LicenseClass = -1;
            DateTime IssueDate = DateTime.MinValue, ExpirationDate = DateTime.MinValue;
            string Notes = "";
            decimal Fees = 0;
            bool IsActive = false;
            int IssueReason = -1, CreatedByUserID = -1;

            if (LicenseDataAccess.FindByApplicationID(ApplicationID, ref LicenseID, ref DriverID,
                                                     ref LicenseClass, ref IssueDate, ref ExpirationDate,
                                                     ref Notes, ref Fees, ref IsActive, ref IssueReason,
                                                     ref CreatedByUserID))
            {
                return new clsLicense(LicenseID, ApplicationID, DriverID, LicenseClass,
                                    IssueDate, ExpirationDate, Notes, Fees, IsActive,
                                    (enIssueReason)IssueReason, CreatedByUserID);
            }
            else
            {
                return null;
            }
        }

        public static clsLicense FindByDriverID(int DriverID)
        {
            int LicenseID = -1, ApplicationID = -1, LicenseClass = -1;
            DateTime IssueDate = DateTime.MinValue, ExpirationDate = DateTime.MinValue;
            string Notes = "";
            decimal Fees = 0;
            bool IsActive = false;
            int IssueReason = -1, CreatedByUserID = -1;

            if (LicenseDataAccess.FindByDriverID(DriverID, ref LicenseID, ref ApplicationID,
                                               ref LicenseClass, ref IssueDate, ref ExpirationDate,
                                               ref Notes, ref Fees, ref IsActive, ref IssueReason,
                                               ref CreatedByUserID))
            {
                return new clsLicense(LicenseID, ApplicationID, DriverID, LicenseClass,
                                    IssueDate, ExpirationDate, Notes, Fees, IsActive,
                                    (enIssueReason)IssueReason, CreatedByUserID);
            }
            else
            {
                return null;
            }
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
            return LicenseDataAccess.GetAll();
        }

        public static DataTable GetActiveLicenses()
        {
            return LicenseDataAccess.GetActiveLicenses();
        }

        public static DataTable GetLicensesByDriver(int DriverID)
        {
            return LicenseDataAccess.GetLicensesByDriver(DriverID);
        }

        public static DataTable GetLicensesByApplicationType(int ApplicationTypeID)
        {
            return LicenseDataAccess.GetLicensesByApplicationType(ApplicationTypeID);
        }

        public static bool Delete(int LicenseID)
        {
            return LicenseDataAccess.Delete(LicenseID);
        }

        public static bool Deactivate(int LicenseID)
        {
            return LicenseDataAccess.Deactivate(LicenseID);
        }
        public  bool DeactivateCurrentLicense()
        {
            return LicenseDataAccess.Deactivate(this.LicenseID);
        }

        public static bool IsLicenseExist(int ApplicationID, int LicenseClass)
        {
            return LicenseDataAccess.IsLicenseExist(ApplicationID, LicenseClass);
        }
        public static bool IsLicenseExistByPersonID(int PersonID, int LicenseClass)
        {
            return LicenseDataAccess.IsLicenseExist(PersonID, LicenseClass);
        }

        public static bool IsActiveLicenseExist(int DriverID)
        {
            return LicenseDataAccess.IsActiveLicenseExist(DriverID);
        }
        public static bool IsLicenseExist(int DriverID)
        {
            return LicenseDataAccess.IsLicenseExist(DriverID);
        }

        public bool IsExpired()
        {
            return DateTime.Now > this.ExpirationDate;
        }

        public int DaysUntilExpiration()
        {
            return (this.ExpirationDate - DateTime.Now).Days;
        }

        public bool CanRenew()
        {
            return !this.IsActive && this.IsExpired() && this.DaysUntilExpiration() >= -30;
        }
        public static int GetActiveLicenseIDByPersonID(int PersonID, int LicenseClassID)
        {
            return LicenseDataAccess.GetActiveLicenseIDByPersonID(PersonID, LicenseClassID);
        }
        public static string GetIssueReasonText(enIssueReason IssueReason)
        {
            switch (IssueReason)
            {
                case enIssueReason.FirstTime:
                    return "First Time";
                case enIssueReason.LostReplacement:
                    return "Lost Replacement";
                case enIssueReason.DamagedReplacement:
                    return "Damaged Replacement";
                case enIssueReason.Renew:
                    return "Renew";
                default:
                    return "First Time";


            }
        }

        public int Detain(float FineFees,int CreatedByUserID)
        {
            clsDetainedLicenses detainedLicenses = new clsDetainedLicenses();
            detainedLicenses.DetainDate = DateTime.Now;
            detainedLicenses.FineFees= FineFees;
            detainedLicenses.CreatedByUserID = CreatedByUserID;
            detainedLicenses.LicenseID = this.LicenseID;
            detainedLicenses.IsReleased = false;

            if (!detainedLicenses.Save()){
                return -1;
            }

            return detainedLicenses.DetainID;
        }
      
         public bool ReleaseDetainedLicense(int ReleasedByUserID, ref int ApplicationID)
        {

            //First Create Applicaiton 
            clsApplication Application = new clsApplication();

            Application.ApplicantPersonID = this.DriverInfo.PersonID;
            Application.ApplicationDate = DateTime.Now;
            Application.ApplicationTypeID = (int)clsApplication.enApplicationType.ReleaseDetainedDrivingLicsense;
            Application.ApplicationStatus =(int) clsApplication.enApplicationStatus.Compeleted;
            Application.LastStatusDate = DateTime.Now;
            Application.PaidFees = clsApplicationType.Find((int)clsApplication.enApplicationType.ReleaseDetainedDrivingLicsense).ApplicationFees;
            Application.CreatedByUserID = ReleasedByUserID;

            if (!Application.Save())
            {
                ApplicationID = -1;
                return false;
            }

            ApplicationID = Application.ApplicationID;


            return this.DetainedInfo.ReleaseLicense(ReleasedByUserID, Application.ApplicationID);

        }
        
        public clsLicense RenewLicense(string Notes,int CreatedByUserID)
        {
            clsApplication Application = new clsApplication();
            Application.ApplicationDate = DateTime.Now;
            Application.PaidFees = clsApplicationType.Find((int)clsApplication.enApplicationType.RenewDrivingLicenseService).ApplicationFees;
            Application.ApplicantPersonID =this.DriverInfo.PersonID;
            Application.ApplicationStatus = (int)clsApplication.enApplicationStatus.New;
            Application.ApplicationTypeID=(int)clsApplication.enApplicationType.RenewDrivingLicenseService;
            Application.CreatedByUserID= CreatedByUserID;
            Application.LastStatusDate = DateTime.Now;
            

            if (!Application.Save()){
                return null;
            }

            clsLicense NewLicense = new clsLicense();
            NewLicense.ApplicationID = Application.ApplicationID;
            NewLicense.Notes = Notes;
            NewLicense.CreatedByUserID= CreatedByUserID;
            NewLicense.DriverID= this.DriverID;
            NewLicense.ExpirationDate = DateTime.Now.AddYears(this.LicenseClassInfo.DefaultValidityLength);
            NewLicense.IssueDate = DateTime.Now;
            NewLicense.Fees = this.LicenseClassInfo.ClassFees;
            NewLicense.IsActive = this.IsActive;
            NewLicense.IssueReason = this.IssueReason;
            NewLicense.LicenseClass = this.LicenseClass; 

            if(!NewLicense.Save())
            {  return null; }
            DeactivateCurrentLicense();

            return NewLicense;

        }
        public clsLicense Replace( enIssueReason IssueReason,int CreatedByUserID)
        {
            clsApplication Application = new clsApplication();
            Application.ApplicationDate = DateTime.Now;
            Application.PaidFees = clsApplicationType.Find((int)clsApplication.enApplicationType.ReplacementforALostDrivingLicense).ApplicationFees;
            Application.ApplicantPersonID = this.DriverInfo.PersonID;
            Application.ApplicationStatus = (int)clsApplication.enApplicationStatus.New;
            Application.ApplicationTypeID =(IssueReason==enIssueReason.DamagedReplacement)?
                (int)clsApplication.enApplicationType.ReplacementforALostDrivingLicense:
                (int)clsApplication.enApplicationType.ReplacementforaDamagedDrivingLicense;
            Application.CreatedByUserID = CreatedByUserID;
            Application.LastStatusDate = DateTime.Now;


            if (!Application.Save())
            {
                return null;
            }


            clsLicense NewLicense = new clsLicense();
            NewLicense.ApplicationID = this.ApplicationID;
            NewLicense.Notes = Notes;
            NewLicense.CreatedByUserID= CreatedByUserID;
            NewLicense.DriverID= this.DriverID;
            NewLicense.ExpirationDate = DateTime.Now.AddYears(this.LicenseClassInfo.DefaultValidityLength);
            NewLicense.IssueDate = DateTime.Now;
            NewLicense.Fees = 0;
            NewLicense.IsActive = true;
            NewLicense.IssueReason = IssueReason;
            NewLicense.LicenseClass = this.LicenseClass; 

            if(!NewLicense.Save())
            {  return null; }
            DeactivateCurrentLicense();

            return NewLicense;

        }

        //public bool IsCurrentLicenseDetained()
        //{
        //    return clsDetainedLicenses.GetDetainedLicenseByLicenseID(this.LicenseID);
        //}

    }
}