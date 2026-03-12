using DVLD_PROJECT.Applications.International_License;
using DVLD_PROJECT.Applications.NewLocalDriverLicense;
using DVLD_PROJECT.Applications.Replacement_License;
using DVLD_PROJECT.ApplicationTypes;
using DVLD_PROJECT.Detain___Release_Licenses;
using DVLD_PROJECT.Driver;
using DVLD_PROJECT.Global;
using DVLD_PROJECT.License.International_License;
using DVLD_PROJECT.TestTypes;
using DVLD_PROJECT.Users;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_PROJECT.People
{
    public partial class frmMain : Form
    {
        frmLogin _frmLogin;
        public frmMain(frmLogin frmLogin)
        {
            InitializeComponent();
            _frmLogin = frmLogin;
        }
        private void gfjfgjhToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmManagePeople frmManagePeople = new frmManagePeople();
            frmManagePeople.ShowDialog();
        }
        private void toolStripContainer1_ContentPanel_Load(object sender, EventArgs e)
        {

        }
        private void peopleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmManagePeople frm = new frmManagePeople();
            frm.ShowDialog();
        }
        private void signOutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            clsGlobal.CurrentUser = null;
            this.Close();
            _frmLogin.Show();
        }
        private void usersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmManageUsers frm = new frmManageUsers();
            frm.ShowDialog();
        }
        private void userInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmUserInfo UsrInfo = new frmUserInfo(clsGlobal.CurrentUser.UserID);
            UsrInfo.ShowDialog();
        }
        private void changePasswordToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmChangePassword UsrInfo = new frmChangePassword(clsGlobal.CurrentUser.UserID);
            UsrInfo.ShowDialog();
        }
        private void toolStripMenuItem4_Click(object sender, EventArgs e)
        {

        }
        private void applicationTypesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmListApplicationTypes frm = new frmListApplicationTypes();
            frm.ShowDialog();
        }
        private void manageTestTypeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmListTestTypes frm = new frmListTestTypes();
            frm.ShowDialog();
        }
        private void localLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddEditNewLocalDriverLicenseApplicationcs frm = new frmAddEditNewLocalDriverLicenseApplicationcs();
            frm.ShowDialog();
        }
        private void frmMain_FormClosed(object sender, FormClosedEventArgs e)
        {
            clsGlobal.CurrentUser = null;
            this.Close();
            _frmLogin.Show();
        }
        private void newDrivingLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }
        private void localDrivingLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmListLocalDrivingLicenseApplication frm = new frmListLocalDrivingLicenseApplication();
            frm.ShowDialog();
        }
        private void gunaPictureBox1_Click(object sender, EventArgs e)
        {

        }
        private void driversToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmListDrivers frm = new frmListDrivers();
            frm.ShowDialog();
        }
        private void localDrivingLicenseToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frmListInternationalLicense frm = new frmListInternationalLicense();
            frm.ShowDialog();
        }
        private void renewDrivingLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmRenewLocalDrivingLicense frm = new frmRenewLocalDrivingLicense();
            frm.ShowDialog();
        }
        private void replacementForLostOrDamagedLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmReplacementForDamageOrLost frm = new frmReplacementForDamageOrLost();
            frm.ShowDialog();
        }
        private void retakeTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmListLocalDrivingLicenseApplication frm = new frmListLocalDrivingLicenseApplication();
            frm.ShowDialog();
        }
        private void releaseDetaindeDriverLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {

            frmReleaseLicense frm = new frmReleaseLicense();
            frm.ShowDialog();
        }
        private void internationalLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmNewInternationalDrivingLicense frm = new frmNewInternationalDrivingLicense
                ();
            frm.ShowDialog();

        }
        private void manageDetainedLicensesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmListDetainedLicenses frm = new frmListDetainedLicenses();
            frm.ShowDialog();
        }
        private void detainLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmDetainLicense frm = new frmDetainLicense();
            frm.ShowDialog();
        }
        private void releaseDetainedLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {

            frmReleaseLicense frm = new frmReleaseLicense();
            frm.ShowDialog();
        }
    }
}
