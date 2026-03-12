using Driver.Business;
using DVLD.Business;
using DVLD_PROJECT.Applications.International_License;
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
using static System.Net.Mime.MediaTypeNames;

namespace DVLD_PROJECT.License.International_License
{
    public partial class frmNewInternationalDrivingLicense : Form
    {
        int _LicenseID = -1;
        int _InternationalID = -1;
        public frmNewInternationalDrivingLicense()
        {
            InitializeComponent();
        }

        private void ctrlDriverLicenseInfoWithFilter1_OnLicenseSelect(int obj)
        {
            _LicenseID = obj;
            lblLocalLicenseID.Text = _LicenseID.ToString();


            if (_LicenseID == -1 || clsLicense.Find(_LicenseID) == null) { return; }


            if (ctrlDriverLicenseInfoWithFilter1.SelectedLicenseInfo.LicenseClass != 3)
            {
                MessageBox.Show("Error : This  License Is Not Ordinary Class Class! ", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            int ActiveInternationallicenseID = clsInternationalLicense.GetActiveInternationalLicenseIDByDriverID(_LicenseID);
            if (ActiveInternationallicenseID != -1)
            {
                MessageBox.Show("Error : He Has Already International License With ID : " + ActiveInternationallicenseID, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblInternationalLicenseID.Text = ActiveInternationallicenseID.ToString();
                btnIssue.Enabled = false;

                return;
            }


            btnIssue.Enabled = true;

        }

        private void btnIssue_Click(object sender, EventArgs e)
        {


            if (MessageBox.Show("Are you sure you want to issue the license?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                return;
            }


            clsInternationalLicense internationalLicenses = new clsInternationalLicense();

            internationalLicenses.ApplicationStatus = (int)clsApplication.enApplicationStatus.Compeleted;
            internationalLicenses.ApplicantPersonID = ctrlDriverLicenseInfoWithFilter1.SelectedLicenseInfo.DriverInfo.PersonID;
            internationalLicenses.ApplicationDate = DateTime.Now;
            internationalLicenses.ApplicationTypeID = (int)clsApplication.enApplicationType.NewInternationalLicense;
            internationalLicenses.CreatedByUserID = clsGlobal.CurrentUser.UserID;
            internationalLicenses.LastStatusDate = DateTime.Now;
            internationalLicenses.PaidFees = Convert.ToDecimal(lblFees.Text);


            internationalLicenses.CreatedByUserID = clsGlobal.CurrentUser.UserID;
            internationalLicenses.DriverID = ctrlDriverLicenseInfoWithFilter1.SelectedLicenseInfo.DriverInfo.DriverID;
            internationalLicenses.ExpirationDate = DateTime.Now.AddYears(1);
            internationalLicenses.IssueDate = DateTime.Now;
            internationalLicenses.IssuedUsingLocalLicenseID = _LicenseID;

            if (internationalLicenses.Save())
            {
                lblApplicationID.Text = internationalLicenses.ApplicationID.ToString();
                lblInternationalLicenseID.Text = internationalLicenses.InternationalLicenseID.ToString();
                lblLocalLicenseID.Text = _LicenseID.ToString();
                llShowLicenseHistory.Enabled = true;
                llShowLicenseHistory.Enabled = false;
                MessageBox.Show("Success : New International Aplication Is Saved Successfly ! ", "Success", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                _InternationalID = internationalLicenses.InternationalLicenseID;
                llShowLicenseInfo.Enabled = true;
                btnIssue.Enabled = false;
                //ctrlDriverLicenseInfoWithFilter1.FiltEnable = false;
                return;
            }
            else
            {
                MessageBox.Show("Error : The International License Cant be Saved ! ", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                clsApplication.Delete(internationalLicenses.ApplicationID);
                return;

            }




        }





        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        void _ResetData()
        {
            lblApplicationDate.Text = DateTime.Now.ToShortDateString(); 
            lblIssueDate.Text = DateTime.Now.ToShortDateString(); 
             lblCreatedBy.Text = clsGlobal.CurrentUser.UserName;
            lblExpirDate.Text = DateTime.Now.AddYears(1).ToShortDateString();
            lblFees.Text = clsApplicationType.Find((int)clsApplication.enApplicationType.NewInternationalLicense).ApplicationFees.ToString();
        }
        private void frmNewInternationalDrivingLicense_Load(object sender, EventArgs e)
        {
            _ResetData();
        }

        private void llShowLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmShowInternationalLicenseInfo frm=new frmShowInternationalLicenseInfo(_InternationalID);
            frm.ShowDialog();
        }

        private void llShowLicenseHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {

            frmShowPersonLicenseHistory frm =
                new frmShowPersonLicenseHistory(ctrlDriverLicenseInfoWithFilter1.SelectedLicenseInfo.DriverInfo.PersonID);
            frm.ShowDialog();
        }
    }
}
