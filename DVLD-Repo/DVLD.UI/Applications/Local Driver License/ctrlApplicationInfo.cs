using DVLD.Business;
using DVLD_PROJECT.Global;
using DVLD_PROJECT.License;
using Guna.UI.WinForms;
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
    public partial class ctrlApplicationInfo : UserControl
    {
        private int _LocalDrivingLicenseApplicationID = -1;
        private int _LicenseID = -1;
        clsLocalDrivingLicenseApplication _LDLA;

        public int LocalDrivingLicenseApplicationID { get { return  _LocalDrivingLicenseApplicationID; } }
        public ctrlApplicationInfo()
        {
            InitializeComponent();
        }
      
        private void ctrlApplicationInfo_Load(object sender, EventArgs e)
        {
           
        }
        public void LoadLocalDriverLicenseInformationByLocalDrivingLicenseApplicationID(int  LDLAID)
        {
            _LDLA = clsLocalDrivingLicenseApplication.Find(LDLAID);
            _LocalDrivingLicenseApplicationID = LDLAID;
            if (_LDLA == null)
            {
                _ResetDefaultValues();
                MessageBox.Show("This Application Not Exist!","Error",MessageBoxButtons.OK,MessageBoxIcon.Error);
                return;
            }
            _LicenseID = _LDLA.GetActiveLicenseID();
            _FillLocalDrivingLicenseApplicationInformation();


        }
        public void LoadLocalDriverLicenseInformationByApplicationID(int ApplicationID)
        {
            _LDLA = clsLocalDrivingLicenseApplication.FindByApplicationID(ApplicationID);
            if (_LDLA == null)
            {
                _ResetDefaultValues();
                MessageBox.Show("This Application Not Exist!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            _FillLocalDrivingLicenseApplicationInformation();
        }
        private void _FillLocalDrivingLicenseApplicationInformation()
        {

            lblShowLicenseInfo.Enabled = (_LicenseID != -1);
            lblLDLAID.Text = _LDLA.LocalDrivingLicenseApplicationID.ToString();
            lblAppliedForLicense.Text = clsLicenseClass.FindByLicenseClassID(_LDLA.LicenseClassID).ClassName;
            lblPassedTest.Text = clsTest.GetPassedTestCount(_LocalDrivingLicenseApplicationID).ToString();

            ctrlLDLAppInformation1.LoadLocalDrivingLicenseAppInfo(_LDLA.LocalDrivingLicenseApplicationID);
        }
        private void _ResetDefaultValues()
        {

            lblLDLAID.Text = "[????]";
            lblAppliedForLicense.Text = "[????]";
            lblPassedTest.Text = "[????]";

        }
        private void ctrlLDLAppInformation1_Load(object sender, EventArgs e)
        {

        }

        private void lblShowLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmShowDriverLicenseInfo frm = new frmShowDriverLicenseInfo(_LicenseID);
            frm.ShowDialog();
        }
    }
}
