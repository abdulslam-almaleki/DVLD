using DVLD.DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static DVLD.Business.clsApplication;

namespace DVLD.Business
{
    public class clsApplication
    {
        public enum enMode { AddNew = 0, Update = 1 };
        public enum enApplicationType
        {
            NewLocalDrivingLicenseService = 1, RenewDrivingLicenseService = 2, ReplacementforALostDrivingLicense = 3
                , ReplacementforaDamagedDrivingLicense = 4, ReleaseDetainedDrivingLicsense = 5, NewInternationalLicense = 6, RetakeTest = 7
        }
        public enum enApplicationStatus { New = 1, Cancelled = 2, Compeleted = 3 };

        public enMode _Mode = enMode.AddNew;
        public int ApplicationID { set; get; }
        public int ApplicantPersonID { set; get; }
        public clsPerson PersonInfo { set; get; }
        public int CreatedByUserID { set; get; }
        public clsUser UserInfo { set; get; }
        public int ApplicationTypeID { set; get; }
        public clsApplicationType ApplicationTypeInfo { set; get; }
        public int ApplicationStatus { set; get; }
        public string ApplicationStatusText
        {
            get
            {
                switch (ApplicationStatus)
                {
                    case (int)enApplicationStatus.New:
                        return "New";
                       
                    case (int)enApplicationStatus.Cancelled:
                        return "Cancelled";
                       
                    case (int)enApplicationStatus.Compeleted:
                        return "Completed";
                           
                    default:
                        return "Unknown";
                       
                }
            }
        }
        public decimal PaidFees { set; get; }
        public DateTime ApplicationDate { set; get; }
        public DateTime LastStatusDate { set; get; }
        public clsApplication()
        {
            ApplicationID = -1;
            ApplicationTypeID = -1;
            ApplicationStatus =(int) enApplicationStatus.New;
            ApplicationDate = DateTime.MinValue;
            LastStatusDate = DateTime.MinValue;
            ApplicationDate = DateTime.MinValue;
            LastStatusDate = DateTime.MinValue;
            ApplicationDate = DateTime.MinValue;
            _Mode = enMode.AddNew;
        }
        public clsApplication(int ApplicationID, int ApplicantPersonID, DateTime ApplicationDate,
                                 int ApplicationTypeID, enApplicationStatus ApplicationStatus, DateTime LastStatusDate,
                                 decimal PaidFees, int CreatedByUserID)
        {
            this.ApplicationID = ApplicationID;
            this.ApplicantPersonID = ApplicantPersonID;
            this.ApplicationDate = ApplicationDate;
            this.ApplicationTypeID = ApplicationTypeID;
            this.ApplicationStatus =(int) ApplicationStatus;
            this.LastStatusDate = LastStatusDate;
            this.PaidFees = PaidFees;
            this.CreatedByUserID = CreatedByUserID;
            this.ApplicationTypeInfo = clsApplicationType.Find(ApplicationTypeID);
            this.UserInfo = clsUser.Find(CreatedByUserID);
            this.PersonInfo=clsPerson.Find(ApplicantPersonID);

            this._Mode = enMode.Update;
        }

        public static DataTable GetAll()
        {
            return ApplicationDataAccess.GetAll();
        }
        private bool _AddNew()
        {
            this.ApplicationID = ApplicationDataAccess.AddNew(ApplicantPersonID, ApplicationDate, ApplicationTypeID,(int) ApplicationStatus, LastStatusDate, PaidFees, CreatedByUserID);
            return this.ApplicationID != -1;
        }
        private bool _Update()
        {
            return ApplicationDataAccess.Update(this.ApplicationID, this.ApplicantPersonID, this.ApplicationDate, this.ApplicationTypeID,(int) this.ApplicationStatus, this.LastStatusDate, this.PaidFees, this.CreatedByUserID);
        }
        public static bool Delete(int ApplicationID)
        {
            return ApplicationDataAccess.Delete(ApplicationID);
        }
        public bool Save()
        {
            switch (_Mode)
            {
                case enMode.AddNew:
                    if (_AddNew())
                    {
                        _Mode = enMode.Update;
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
        public static clsApplication FindBaseApplication(int ApplicationID)
        {
            int ApplicantPersonID = -1;
            int ApplicationStatus = 1;
            int ApplicationTypeID = -1;
            int CreatedByUserID = -1;
            DateTime ApplicationDate = DateTime.Now;
            DateTime LastStatusDate = DateTime.Now;
            Decimal PaidFees = 0;
            if (ApplicationDataAccess.GetApplicationInfoByID(ApplicationID, ref ApplicantPersonID, ref ApplicationDate, ref ApplicationTypeID, ref ApplicationStatus, ref LastStatusDate, ref PaidFees, ref CreatedByUserID))
            {
                return new clsApplication(ApplicationID, ApplicantPersonID, ApplicationDate, ApplicationTypeID,(enApplicationStatus) ApplicationStatus, LastStatusDate, PaidFees, CreatedByUserID);
            }
            return null;

        }
        public static bool IsApplicationExists(int ApplicantPersonID)
        {
            return ApplicationDataAccess.IsApplicationExists(ApplicantPersonID);
        }
        public static bool DosePersonHaveActiveApplication(int PersonID,int ApplicationTypeID)
        {
            return ApplicationDataAccess.DosePersonHaveActiveApplication(PersonID, ApplicationTypeID);
        } 
        public static bool DosePersonHaveActiveApplicationWithLicenseClass(int PersonID,int LicenseClass)
        {
            return ApplicationDataAccess.DosePersonHaveActiveApplicationWithLicenseClass(PersonID, LicenseClass);
        }
        public static int GetActiveApplicationIDForLicenseClass(int PersonID, enApplicationType ApplicationType, int LicenseClass)
        {
            int ActiveApplicationID = ApplicationDataAccess.GetActiveApplicationIDForLicenseClass(PersonID, (int)ApplicationType, LicenseClass);
            return ActiveApplicationID;
        }
        public bool DosePersonHaveActiveApplication(int PersonID)
        {
            return ApplicationDataAccess.DosePersonHaveActiveApplication(PersonID,this.ApplicationTypeID);
        }
        //public static int GetActiveApplicationIDForLicenseClass(int PersonID,)
        //{
        //    return ApplicationDataAccess.GetActiveApplicationIDForLicenseClass(PersonID,)
        //}
        public bool Cancel()
        {
            return ApplicationDataAccess.UpdateStatus(this.ApplicationID, (int)enApplicationStatus.Cancelled);
        }  
        public bool SetComplete()
        {
            return ApplicationDataAccess.UpdateStatus(this.ApplicationID, (int)enApplicationStatus.Compeleted);
        }
    }
}
