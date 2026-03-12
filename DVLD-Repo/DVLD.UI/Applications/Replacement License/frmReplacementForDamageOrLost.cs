using DVLD.Business;
using DVLD_PROJECT.Global;
using DVLD_PROJECT.License;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_PROJECT.Applications.Replacement_License
{
    public partial class frmReplacementForDamageOrLost : Form
    {
        int _NewLicenseID = -1;
        public frmReplacementForDamageOrLost()
        {
            InitializeComponent();
        }


        private void ctrlDriverLicenseInfoWithFilter1_OnLicenseSelect(int obj)
        {
            int NewLiceneID = obj;

            lblOldLicenseID.Text=NewLiceneID.ToString();
            if (NewLiceneID == -1) { return; }
             
            lblApplicationFees.Text = ctrlDriverLicenseInfoWithFilter1.SelectedLicenseInfo.Fees.ToString();
           
            lblLocalReplacementApplicationID.Text = "[????]";
            lblReplacedLicenseID.Text = "[????]";

            llShowLicenseHistory.Enabled = (NewLiceneID != -1);
            

            if (!ctrlDriverLicenseInfoWithFilter1.SelectedLicenseInfo.IsActive)
            {

                MessageBox.Show("Sorry: This License Is Not Active !", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnIssue.Enabled = false;
                return;
            }

            if (ctrlDriverLicenseInfoWithFilter1.SelectedLicenseInfo.IsExpired())
            {

                MessageBox.Show("Sorry: This License Is Expired !", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnIssue.Enabled = false;
                return;
            }


            btnIssue.Enabled = true;


        }

        private void btnIssue_Click(object sender, EventArgs e)
        {


            if (MessageBox.Show("Are you sure you want to Replace the license?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                return;
            }

            clsLicense.enIssueReason issueReason = rbDamageLicense.Checked ? clsLicense.enIssueReason.DamagedReplacement : clsLicense.enIssueReason.LostReplacement;

            clsLicense newLicense=ctrlDriverLicenseInfoWithFilter1.SelectedLicenseInfo.Replace(issueReason, clsGlobal.CurrentUser.UserID);
            if (newLicense == null)
            {
                MessageBox.Show("Sorry: Faile to Replace This License !", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnIssue.Enabled=false;
                return;
            }

            _NewLicenseID= newLicense.LicenseID;

            MessageBox.Show("Success:  Replacement For This License Done Successfuly with ID : "+_NewLicenseID, "Success", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
            btnIssue.Enabled = false;
            lblLocalReplacementApplicationID.Text = newLicense.ApplicationID.ToString();
            lblReplacedLicenseID.Text = newLicense.LicenseID.ToString();


            ctrlDriverLicenseInfoWithFilter1.FiltEnable = false;
            llShowLicenseHistory.Enabled = true;


        }

        private void llShowLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmShowDriverLicenseInfo frm = new frmShowDriverLicenseInfo(_NewLicenseID);
            frm.ShowDialog();
        }

        private void frmReplacementForDamageOrLost_Load(object sender, EventArgs e)
        {
            lblApplicationDate.Text = DateTime.Now.ToShortDateString();
            lblCreatedBy.Text = clsGlobal.CurrentUser.UserName;
            rbDamageLicense.Checked = true;

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void rbDamageLicense_CheckedChanged(object sender, EventArgs e)
        {
            lblTitle.Text = "Replacement For Damage License ";
            lblApplicationFees.Text =clsApplicationType.Find((int)clsApplication.enApplicationType.ReplacementforaDamagedDrivingLicense).ApplicationFees.ToString();
        }

        private void rbLostLicense_CheckedChanged(object sender, EventArgs e)
        {
            lblTitle.Text = "Replacement For Lost License ";
            lblApplicationFees.Text = clsApplicationType.Find((int)clsApplication.enApplicationType.ReplacementforALostDrivingLicense).ApplicationFees.ToString();

        }

        private void llShowLicenseHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmShowPersonLicenseHistory frm =
             new frmShowPersonLicenseHistory(ctrlDriverLicenseInfoWithFilter1.SelectedLicenseInfo.DriverInfo.PersonID);
            frm.ShowDialog();
        }
    }
}
