using DVLD.Business;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static DVLD.Business.clsTestType;

namespace DVLD_PROJECT.Test
{
    public partial class frmScheduleTest : Form
    {
        int _AppointmentID = -1;
        int _LocalDrivingLicenseApplicationIDint = -1;
        clsTestType.enTestType _TestType;
        public frmScheduleTest(int LocalDrivingLicenseApplicationIDint,clsTestType.enTestType TestType,int AppointmentID=-1)
        {
            InitializeComponent();
            _TestType = TestType;
            _AppointmentID=AppointmentID;   
            _LocalDrivingLicenseApplicationIDint = LocalDrivingLicenseApplicationIDint;
        }

        private void frmScheduleTest_Load(object sender, EventArgs e)
        {
            ctrlSchedulTest1.TestTypeID = _TestType;
           ctrlSchedulTest1.LoadData(_LocalDrivingLicenseApplicationIDint, _AppointmentID);
        }

        private void ctrlScheduleTest1_Load(object sender, EventArgs e)
        {

        }

        private void ctrlSchedulTest1_Load(object sender, EventArgs e)
        {

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            this.Close();   
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
