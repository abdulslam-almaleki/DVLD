using DVLD.DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace DVLD.Business
{
    public class clsApplicationType
    {
        enum enMode { Update = 0, AddNew = 1 };
        enMode _Mode = enMode.Update;
        public int ApplicationTypeID { set; get; }
        public decimal ApplicationFees { set; get; }
        public string ApplicationTypeTitle { set; get; }
        public clsApplicationType()
        {
            ApplicationTypeID = -1;
            ApplicationFees = -1;
            ApplicationTypeTitle = "";
            _Mode = enMode.AddNew;
        }

        public clsApplicationType(int ID, string Title, decimal Fee)
        {
            ApplicationTypeID = ID;
            ApplicationFees = Fee;
            ApplicationTypeTitle = Title;
            _Mode = enMode.Update;
        }
        public static DataTable GetAll()
        {
            return ApplicationTypeDataAccess.GetAll();
        }
        public static clsApplicationType Find(int applicationTypeID)
        {
            string Title = "";
            decimal Fee = 0;
            if (ApplicationTypeDataAccess.Find(applicationTypeID, ref Title, ref Fee))
            {
                return new clsApplicationType(applicationTypeID, Title, Fee);
            }
            return null;
        }
        private bool _Update()
        {

            return ApplicationTypeDataAccess.Update(ApplicationTypeID, this.ApplicationTypeTitle, this.ApplicationFees);
        }
        private bool _AddNew()
        {

            this.ApplicationTypeID = ApplicationTypeDataAccess.AddNew(this.ApplicationTypeTitle, this.ApplicationFees);
            return ApplicationTypeID > -1;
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
    }
}
