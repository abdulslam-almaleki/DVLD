using DVLD.DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD.Business
{
    public class clsLicenseClass
    {
        public enum enMode { Update = 0, AddNew = 1 };
        public enMode _Mode = enMode.AddNew;
        public int LicenseClassID { set; get; }
        public string ClassName { set; get; }
        public string ClassDescription { set; get; }
        public byte MinimumAllowedAge { set; get; }
        public byte DefaultValidityLength { set; get; }
        public decimal ClassFees { set; get; }
        public clsLicenseClass()
        {
            LicenseClassID = -1;
            ClassName = "";
            ClassDescription = "";
            MinimumAllowedAge = 0;
            DefaultValidityLength = 0;
            ClassFees = 0;
            _Mode = enMode.AddNew;
        }
        public clsLicenseClass(int LicenseClassID, string ClassName, string ClassDescription,
                              byte MinimumAllowedAge, byte DefaultValidityLength, decimal ClassFees)
        {
            this.LicenseClassID = LicenseClassID;
            this.ClassName = ClassName;
            this.ClassDescription = ClassDescription;
            this.MinimumAllowedAge = MinimumAllowedAge;
            this.DefaultValidityLength = DefaultValidityLength;
            this.ClassFees = ClassFees;
            this._Mode = enMode.Update;
        }
        public static DataTable GetAll()
        {
            return LicenseClassDataAccess.GetAll();
        }
        private bool _AddNew()
        {
            this.LicenseClassID = LicenseClassDataAccess.AddNew(ClassName, ClassDescription, MinimumAllowedAge, DefaultValidityLength, ClassFees);
            return this.LicenseClassID != -1;
        }
        private bool _Update()
        {
            return LicenseClassDataAccess.Update(this.LicenseClassID, this.ClassName, this.ClassDescription, this.MinimumAllowedAge, this.DefaultValidityLength, this.ClassFees);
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
        public static clsLicenseClass FindByLicenseClassID(int LicenseClassID)
        {
            string ClassName = "";
            string ClassDescription = "";
            byte MinimumAllowedAge = 0;
            byte DefaultValidityLength = 0;
            decimal ClassFees = 0;

            if (LicenseClassDataAccess.FindByLicenseClassID(LicenseClassID, ref ClassName, ref ClassDescription,
                ref MinimumAllowedAge, ref DefaultValidityLength, ref ClassFees))
            {
                return new clsLicenseClass(LicenseClassID, ClassName, ClassDescription,
                                         MinimumAllowedAge, DefaultValidityLength, ClassFees);
            }
            return null;
        }
        public static clsLicenseClass FindByLicenseClassName(string ClassName)
        {
            int LicenseClassID = -1;
            string ClassDescription = "";
            byte MinimumAllowedAge = 0;
            byte DefaultValidityLength = 0;
            decimal ClassFees = 0;

            if (LicenseClassDataAccess.FindByLicenseClassID(LicenseClassID, ref ClassName, ref ClassDescription,
                ref MinimumAllowedAge, ref DefaultValidityLength, ref ClassFees))
            {
                return new clsLicenseClass(LicenseClassID, ClassName, ClassDescription,
                                         MinimumAllowedAge, DefaultValidityLength, ClassFees);
            }
            return null;
        }
        public static bool Delete(int LicenseClassID)
        {
            return LicenseClassDataAccess.Delete(LicenseClassID);
        }
        public bool Delete()
        {
            return LicenseClassDataAccess.Delete(this.LicenseClassID);
        }
        public static bool IsLicenseClassExists(int LicenseClassID)
        {
            return LicenseClassDataAccess.IsLicenseCLassExists(LicenseClassID);
        }
    }
}
