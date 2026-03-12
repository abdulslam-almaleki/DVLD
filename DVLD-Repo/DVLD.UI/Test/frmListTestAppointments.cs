using DVLD.Business;
using DVLD_PROJECT.Properties;
using DVLD_PROJECT.Test.TakeTests;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_PROJECT.Test
{
    public partial class frmListTestAppointments : Form
    {
        private DataTable _dtLicenseTestAppointments;
        private int _LocalDrivingLicenseApplicationID;
        private clsTestType.enTestType _TestType = clsTestType.enTestType.VisionTest;
        public frmListTestAppointments(int LocalDrivingLicenseID, clsTestType.enTestType testType)
        {
            InitializeComponent();
            _LocalDrivingLicenseApplicationID = LocalDrivingLicenseID;
            _TestType = testType;
        }

        private void frmListTestAppointments_Load(object sender, EventArgs e)
        {
            _LoadTestTypeImageAndTitle();


            ctrlApplicationInfo1.LoadLocalDriverLicenseInformationByLocalDrivingLicenseApplicationID(_LocalDrivingLicenseApplicationID);
            _dtLicenseTestAppointments = clsTestAppointment.GetApplicationTestAppointmentsPerTestType(_LocalDrivingLicenseApplicationID, _TestType);

            dgvShowAppointments.DataSource = _dtLicenseTestAppointments;
            lblRecordsCount.Text = dgvShowAppointments.Rows.Count.ToString();

            if (dgvShowAppointments.Rows.Count > 0)
            {
                dgvShowAppointments.Columns[0].HeaderText = "Appointment ID";
                dgvShowAppointments.Columns[0].Width = 150;

                dgvShowAppointments.Columns[1].HeaderText = "Appointment Date";
                dgvShowAppointments.Columns[1].Width = 200;

                dgvShowAppointments.Columns[2].HeaderText = "Paid Fees";
                dgvShowAppointments.Columns[2].Width = 90;

                dgvShowAppointments.Columns[3].HeaderText = "Is Locked";
                dgvShowAppointments.Columns[3].Width = 200;
            }


        }
        private void _LoadTestTypeImageAndTitle()
        {
            switch (_TestType)
            {

                case clsTestType.enTestType.VisionTest:
                    {
                        lblMode.Text = "Vision Test Appointments";
                        this.Text = lblMode.Text;
                        pbLogo.Image = Resources.Main1;
                        break;
                    }

                case clsTestType.enTestType.WrittenTest:
                    {
                        lblMode.Text = "Written Test Appointments";
                        this.Text = lblMode.Text;
                        pbLogo.Image = Resources.updated;
                        break;
                    }
                case clsTestType.enTestType.StreetTest:
                    {
                        lblMode.Text = "Street Test Appointments";
                        this.Text = lblMode.Text;
                        pbLogo.Image = Resources.AddUser;
                        break;
                    }
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnAddNew_Click(object sender, EventArgs e)
        {

        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmScheduleTest frm = new frmScheduleTest(_LocalDrivingLicenseApplicationID, _TestType, (int)dgvShowAppointments.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
            frmListTestAppointments_Load(null, null);

        }

        private void takeTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmTakeTest frm = new frmTakeTest((int)dgvShowAppointments.CurrentRow.Cells[0].Value, _TestType);
            frm.ShowDialog();
            frmListTestAppointments_Load(null, null);

        }

        private void btnClose_Click_1(object sender, EventArgs e)
        {

            this.Close();
        }

        private void btnAddNew_Click_1(object sender, EventArgs e)
        {

            clsLocalDrivingLicenseApplication localDrivingLicenseApplication = clsLocalDrivingLicenseApplication.Find(_LocalDrivingLicenseApplicationID);
          
            if (localDrivingLicenseApplication.IsThereActiveScheduledTest((int)_TestType))
            {
                MessageBox.Show("Person Already Has an active appointment!", "error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            clsTest LastTest = localDrivingLicenseApplication.GetLastTestbyPerTestType(_TestType);

            if (LastTest == null)
            {
                frmScheduleTest frm = new frmScheduleTest(_LocalDrivingLicenseApplicationID, _TestType);
                frm.ShowDialog();
                frmListTestAppointments_Load(null, null);
                return;
            }

            if(LastTest.TestResult==true)
            {
                MessageBox.Show("Person Already Has an passed the test!", "error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;

            }

            frmScheduleTest frm1 = new frmScheduleTest(_LocalDrivingLicenseApplicationID, _TestType);
            frm1.ShowDialog();
            frmListTestAppointments_Load(null, null);
            return;
        }
    }
}
