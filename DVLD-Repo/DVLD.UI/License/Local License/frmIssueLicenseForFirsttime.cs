using Driver.Business;
using DVLD.Business;
using DVLD_PROJECT.Global;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_PROJECT.License
{
    public partial class frmIssueLicenseForFirsttime : Form
    {
        int _LocalDrivingLicenseApplicationID = -1;
        clsLocalDrivingLicenseApplication _LocalDrivingLicenseApplication;
        public frmIssueLicenseForFirsttime(int LocalDrivingLicenseApplicationID)
        {
            InitializeComponent();
            _LocalDrivingLicenseApplicationID = LocalDrivingLicenseApplicationID;
        }

        private void frmIssueLicenseForFirsttime_Load(object sender, EventArgs e)
        {
            txtNote.Focus();
            _LocalDrivingLicenseApplication = clsLocalDrivingLicenseApplication.Find(_LocalDrivingLicenseApplicationID);
            if (_LocalDrivingLicenseApplication == null)
            {
                MessageBox.Show("Error: This Application is not Found !", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this .Close();
                return;
            }
            if(!_LocalDrivingLicenseApplication.DosePassedAllTests())
            {
                MessageBox.Show("Error: This Person Should Pass All Three Tests !", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }


            int LicenseID = _LocalDrivingLicenseApplication.GetActiveLicenseID();
            if (LicenseID != -1)
            {

                MessageBox.Show("Person already has License before with License ID=" + LicenseID.ToString(), "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;

            }

            ctrlApplicationInfo1.LoadLocalDriverLicenseInformationByLocalDrivingLicenseApplicationID(_LocalDrivingLicenseApplicationID);

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnIssue_Click(object sender, EventArgs e)
        {


            int LicenseID =  _LocalDrivingLicenseApplication.IssuedLicenseForFirstTime(txtNote.Text, clsGlobal.CurrentUser.UserID);



            if (LicenseID != -1)
            {
                MessageBox.Show("Success:The License is Saved Successfuly", "Success", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                this.Close();
                return;
            }
            else
            {
                
                    MessageBox.Show("Error: This Application is not Found !", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
            }

        }

        private void ctrlApplicationInfo1_Load(object sender, EventArgs e)
        {

        }
    }
}
