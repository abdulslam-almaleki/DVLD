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

namespace DVLD_PROJECT.Applications.NewLocalDriverLicense
{
    public partial class ctrlLDLAppInformation : UserControl
    {
        clsLocalDrivingLicenseApplication _LDLA;
        int _LocalDrivingLicenseApplicationID = -1;
        public ctrlLDLAppInformation()
        {
            InitializeComponent();
        }
        
        public int LocalDrivingLicenseApplicationID { get { return _LocalDrivingLicenseApplicationID; } }
        private void ctrlLDLAppInformation_Load(object sender, EventArgs e)
        {
        }
        public void LoadLocalDrivingLicenseAppInfo(int LDLAID)
        {
            _LocalDrivingLicenseApplicationID=LDLAID;
            _LDLA = clsLocalDrivingLicenseApplication.Find(LDLAID);
            if (_LDLA == null)
            {
                _ResetDefaultValues();
                MessageBox.Show("This Application Not Exist!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            _FillLocalDrivingLicenseApplicationInformation();
        }
        private void _ResetDefaultValues()
        {
            lblID.Text = "[????]";
            lblStatus.Text = "[????]";
            lblFees.Text = "[$$$$]";
            lblType.Text = "[????]";
            lblDate.Text = "[??/??/??]";
            lblStatusDate.Text = "[??/??/??]";
            lblCreatedBy.Text = "[????]";
            lblApplicant.Text = "[????]";
        }
        private void _FillLocalDrivingLicenseApplicationInformation()
        {
            lblID.Text = _LDLA.ApplicationID.ToString();
            lblStatus.Text = _LDLA.ApplicationStatusText;
            lblFees.Text = _LDLA.PaidFees.ToString();
            lblType.Text = clsApplicationType.Find(_LDLA.ApplicationTypeID).ApplicationTypeTitle;
            lblDate.Text = _LDLA.ApplicationDate.ToString();
            lblStatusDate.Text = _LDLA.LastStatusDate.ToString();
            lblCreatedBy.Text = clsGlobal.CurrentUser.UserName;
            lblApplicant.Text = clsPerson.Find(_LDLA.ApplicantPersonID).FullName;
        }

        private void llViewPersonInformation_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmPersonDetails frm = new frmPersonDetails(_LDLA.ApplicantPersonID);
            frm.ShowDialog();
            LoadLocalDrivingLicenseAppInfo(_LocalDrivingLicenseApplicationID);
        }

        private void gunaGroupBox2_Click(object sender, EventArgs e)
        {

        }
    }
}
