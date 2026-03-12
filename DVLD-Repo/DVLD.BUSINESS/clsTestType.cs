using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DVLD.DataAccess;
namespace DVLD.Business
{
    public class clsTestType
    {
        public enum enMode { Update = 0, AddNew = 1 };
        public enMode _Mode = enMode.Update;
        public enum enTestType { VisionTest = 1, WrittenTest = 2, StreetTest = 3 };


        public clsTestType.enTestType TestTypeID { set; get; }
        public decimal TestFees { set; get; }
        public string TestTypeTitle { set; get; }
        public string TestTypeDescription { set; get; }
        public clsTestType()
        {
            clsTestType.enTestType TestTypeID = 0;
            TestFees = -1;
            TestTypeTitle = "";
            TestTypeDescription = "";
            _Mode = enMode.AddNew;
        }

        public clsTestType(clsTestType.enTestType TestTypeID, string Title, string TestTypeDesc, decimal Fee)
        {
            this.TestTypeID = TestTypeID;
            TestFees = Fee;
            TestTypeTitle = Title;
            TestTypeDescription = TestTypeDesc;
            _Mode = enMode.Update;
        }
        public static DataTable GetAll()
        {
            return TestTypesDataAccess.GetAll();
        }
        public static clsTestType Find( int TestTypeID)
        {
            string Title = "";
            string Description = "";
            decimal Fee = 0;
            if (TestTypesDataAccess.Find((int)TestTypeID, ref Title,ref Description, ref Fee))
            {
                return new clsTestType((enTestType)TestTypeID, Title,Description, Fee);
            }
            return null;
        }
        private bool _Update()
        {

            return TestTypesDataAccess.Update((int)TestTypeID, this.TestTypeTitle,this.TestTypeDescription, this.TestFees);
        }
        private bool _AddNew()
        {
             this.TestTypeID=( clsTestType.enTestType )TestTypesDataAccess.AddNew(this.TestTypeTitle,this.TestTypeDescription, this.TestFees);
            return (this.TestTypeTitle!="");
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
