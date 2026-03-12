using Driver.Business;
using DVLD.DataAccess;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD.Business
{
    public class clsLocalDrivingLicenseApplication : clsApplication
    {
        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;
        public int LocalDrivingLicenseApplicationID { get; set; }
        public int LicenseClassID { get; set; }
        public string PersonFullName
        {
            get
            {
                return clsPerson.Find(ApplicantPersonID).FullName;
            }

        }
        public clsApplication ApplicationInfo { get; set; }
        public clsLicenseClass LicenseClassInfo { get; set; }
        public clsLocalDrivingLicenseApplication()
        {
            this.LocalDrivingLicenseApplicationID = -1;
            this.ApplicationID = -1;
            this.LicenseClassID = -1;
            Mode = enMode.AddNew;
        }
        private clsLocalDrivingLicenseApplication(int LocalDrivingLicenseApplicationID, int ApplicationID, int LicenseClassID, int ApplicantPersonID, DateTime ApplicationDate,
                                 int ApplicationTypeID, enApplicationStatus ApplicationStatus, DateTime LastStatusDate,
                                 decimal PaidFees, int CreatedByUserID)
        {
            this.LocalDrivingLicenseApplicationID = LocalDrivingLicenseApplicationID;
            this.ApplicationID = ApplicationID;
            this.ApplicantPersonID = ApplicantPersonID;
            this.ApplicationDate = ApplicationDate;
            this.ApplicationTypeID = ApplicationTypeID;
            this.ApplicationStatus = (int)ApplicationStatus;
            this.LastStatusDate = LastStatusDate;
            this.PaidFees = PaidFees;
            this.CreatedByUserID = CreatedByUserID;
            this.LicenseClassID = LicenseClassID;
            this.LicenseClassInfo = clsLicenseClass.FindByLicenseClassID(LicenseClassID);
            Mode = enMode.Update;
        }
        private bool _AddNew()
        {
            this.LocalDrivingLicenseApplicationID = LocalDrivingLicenseApplicationDataAccess.AddNew(
                this.ApplicationID,
                this.LicenseClassID
            );
            return (this.LocalDrivingLicenseApplicationID != -1);
        }
        private bool _Update()
        {
            return LocalDrivingLicenseApplicationDataAccess.Update(
                this.LocalDrivingLicenseApplicationID,
                this.ApplicationID,
                this.LicenseClassID
            );
        }
        public static clsLocalDrivingLicenseApplication Find(int LocalDrivingLicenseApplicationID)
        {
            int ApplicationID = -1;
            int LicenseClassID = -1;
            bool IsFound = LocalDrivingLicenseApplicationDataAccess.FindByID(LocalDrivingLicenseApplicationID, ref ApplicationID, ref LicenseClassID);
            if (IsFound)
            {
                clsApplication application = clsApplication.FindBaseApplication(ApplicationID);
                return new clsLocalDrivingLicenseApplication(LocalDrivingLicenseApplicationID, ApplicationID, LicenseClassID, application.ApplicantPersonID, application.ApplicationDate,
                              application.ApplicationTypeID, (enApplicationStatus)application.ApplicationStatus, application.LastStatusDate,
                              application.PaidFees, application.CreatedByUserID);
            }
            else
            {
                return null;
            }
        }
        public bool Save()
        {
            base._Mode = (clsApplication.enMode)_Mode;
            if (!base.Save()) return false;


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
        public static clsLocalDrivingLicenseApplication FindByApplicationID(int ApplicationID)
        {
            int LocalDrivingLicenseApplicationID = -1;
            int LicenseClassID = -1;
            bool IsFound = LocalDrivingLicenseApplicationDataAccess.FindByApplicationID(ApplicationID, ref LocalDrivingLicenseApplicationID, ref LicenseClassID);
            if (IsFound)
            {
                clsApplication application = clsApplication.FindBaseApplication(ApplicationID);
                return new clsLocalDrivingLicenseApplication(LocalDrivingLicenseApplicationID, ApplicationID, LicenseClassID, application.ApplicantPersonID, application.ApplicationDate,
                              application.ApplicationTypeID, (enApplicationStatus)application.ApplicationStatus, application.LastStatusDate,
                              application.PaidFees, application.CreatedByUserID);
            }
            else
            {
                return null;
            }
        }
        public static bool Delete(int LocalDrivingLicenseApplicationID)
        {
            return LocalDrivingLicenseApplicationDataAccess.Delete(LocalDrivingLicenseApplicationID);
        }
        public static DataTable GetAll()
        {
            return LocalDrivingLicenseApplicationDataAccess.GetAll();
        }
        public bool IsLicenseIssued()
        {
            return (GetActiveLicenseID() != -1);
        }
        public int GetActiveLicenseID()
        {
            return LicenseDataAccess.GetActiveLicenseIDByPersonID(this.ApplicantPersonID, this.LicenseClassID);
        }
        public bool DosePassedTestType(clsTestType.enTestType TestTypeID)
        {
            return LocalDrivingLicenseApplicationDataAccess.DoesPassTestType(this.LocalDrivingLicenseApplicationID, (int)TestTypeID);
        }
        public bool DosePassedAllTests()
        {
            return clsTest.GetPassedTestCount(this.LocalDrivingLicenseApplicationID)==3;
        }
        public bool DoesAttendedTest(clsTestType.enTestType TestTypeID)
        {
            return LocalDrivingLicenseApplicationDataAccess.DoesAttendedTest(this.LocalDrivingLicenseApplicationID,(int) TestTypeID);
        }
        public byte TotalTrialsPerTest(clsTestType.enTestType TestType)
        {
            return LocalDrivingLicenseApplicationDataAccess.TotalTrialsPerTest(this.LocalDrivingLicenseApplicationID,(int) TestType);
        }
        public static bool IsThereActiveScheduledTest(int LocalDrivingLicenseApplicationID, int TestTypeID)
        {
            return LocalDrivingLicenseApplicationDataAccess.IsThereActiveScheduledTest(LocalDrivingLicenseApplicationID, TestTypeID);
        }
        public  bool IsThereActiveScheduledTest( int TestTypeID)
        {
            return LocalDrivingLicenseApplicationDataAccess.IsThereActiveScheduledTest(this.LocalDrivingLicenseApplicationID, TestTypeID);
        }
        public clsTest GetLastTestbyPerTestType(clsTestType.enTestType TestType)
        {
            return clsTest.FindLastTestPerPersonAndLicenseClass(this.ApplicantPersonID, this.LicenseClassID, TestType);
        }
        public  int IssuedLicenseForFirstTime(string Note,int CreatedUserID)
        {
            clsDrivers Driver = clsDrivers.FindByPersonID(this.ApplicantPersonID);
            int _DriverID = -1;
            if (Driver == null)
            {
                Driver=new clsDrivers();
                Driver.CreatedDate = DateTime.Now;
                Driver.CreatedByUserID = CreatedUserID;
                Driver.PersonID = this.ApplicantPersonID;

                if (!Driver.Save())
                {
                    return _DriverID;
                }
                _DriverID=Driver.DriverID;

            }
            else
            {
                _DriverID = Driver.DriverID;
            }

            clsLicense License = new clsLicense();
            License.ApplicationID = this.ApplicationID;
            License.CreatedByUserID = CreatedUserID;
            License.DriverID = _DriverID;
            License.ExpirationDate = DateTime.Now.AddYears(this.LicenseClassInfo.DefaultValidityLength);
            License.Fees = this.PaidFees;
            License.IsActive = true;
            License.IssueReason = clsLicense.enIssueReason.FirstTime;
            License.Notes = Note;
            License.IssueDate = DateTime.Now;
            License.LicenseClass = this.LicenseClassID;
            if (!License.Save())
            {
                return -1;
            }
            else
            {
                this.SetComplete();
                return License.LicenseID;

            }

        }
    }

}