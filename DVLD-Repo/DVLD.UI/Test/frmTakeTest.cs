using DVLD.Business;
using DVLD_PROJECT.Global;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_PROJECT.Test.TakeTests
{
    public partial class frmTakeTest : Form
    {
        public int _AppointmentID = -1;
        clsTestType.enTestType _TestType;
        public clsTestAppointment _Appointment;
        private clsTest _Test;
        public frmTakeTest(int AppointmentID, clsTestType.enTestType TestType)
        {
            InitializeComponent();
            _AppointmentID = AppointmentID;
            _TestType = TestType;

        }



        private void frmTakeTest_Load(object sender, EventArgs e)
        {
            _Loaddata();
        }

        void _Loaddata()
        
        
        {
            ctrlScheduledTest1.LoadData(_AppointmentID, _TestType);
            rbPass.Checked = true;


            if (_AppointmentID == -1)
                btnSave.Enabled = false;
            else
                btnSave.Enabled = true;

            int _TestID = ctrlScheduledTest1.TestID;
            if (_TestID != -1)
            {
                _Test = clsTest.Find(_TestID);

                btnSave.Enabled = false;
                txtNotes.Text = _Test.Notes;
                lblUserMessage.Visible = true;

                if (_Test.TestResult)
                    rbPass.Checked = true;
                else
                    rbFail.Checked = false;

            }
            else
                _Test = new clsTest();

        }
      
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnClose_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSave_Click_1(object sender, EventArgs e)
        {

            if (MessageBox.Show("Are You Sure You Want To Take The Test ?", "Confirm", MessageBoxButtons.OKCancel) != DialogResult.OK)
            {
                return;
            }
            clsTest test = new clsTest();
            test.Notes = txtNotes.Text;
            test.TestResult = rbPass.Checked ? true : false;
            test.CreatedByUserID = clsGlobal.CurrentUser.UserID;
            test.TestAppointmentID = _AppointmentID;

            if (test.Save())
            {

                MessageBox.Show("This Test Has been Taken successfuly", "Success", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                return;
            }
            MessageBox.Show("This Appointment Has been Failed to be Taken", "error", MessageBoxButtons.OK, MessageBoxIcon.Error);

        }
    }
}
