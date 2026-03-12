using Driver.Business;
using DVLD.Business;
using DVLD_PROJECT.License;
using DVLD_PROJECT.Test;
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
    public partial class frmListLocalDrivingLicenseApplication : Form
    {
        
        private DataTable _dtAllLocalDrivingLicenseApplications = clsLocalDrivingLicenseApplication.GetAll();
       
        public frmListLocalDrivingLicenseApplication()
        {
            InitializeComponent();
        }
        
        private void frmListLocalDrivingLicenseApplication_Load(object sender, EventArgs e)
        {
            _LoadData();
        }

        private void _LoadData()
        {
            _dtAllLocalDrivingLicenseApplications = clsLocalDrivingLicenseApplication.GetAll();
            dgvLocalDrivingLicenseApplications.DataSource = _dtAllLocalDrivingLicenseApplications;

            lblRecordsCount.Text = dgvLocalDrivingLicenseApplications.Rows.Count.ToString();
            if (dgvLocalDrivingLicenseApplications.Rows.Count > 0)
            {

                dgvLocalDrivingLicenseApplications.Columns[0].HeaderText = "L.D.L.AppID";
                dgvLocalDrivingLicenseApplications.Columns[0].Width = 120;

                dgvLocalDrivingLicenseApplications.Columns[1].HeaderText = "Driving Class";
                dgvLocalDrivingLicenseApplications.Columns[1].Width = 300;

                dgvLocalDrivingLicenseApplications.Columns[2].HeaderText = "National No.";
                dgvLocalDrivingLicenseApplications.Columns[2].Width = 150;

                dgvLocalDrivingLicenseApplications.Columns[3].HeaderText = "Full Name";
                dgvLocalDrivingLicenseApplications.Columns[3].Width = 350;

                dgvLocalDrivingLicenseApplications.Columns[4].HeaderText = "Application Date";
                dgvLocalDrivingLicenseApplications.Columns[4].Width = 170;

                dgvLocalDrivingLicenseApplications.Columns[5].HeaderText = "Passed Tests";
                dgvLocalDrivingLicenseApplications.Columns[5].Width = 80;
            }

            cbFilterBy.SelectedIndex = 0;




        }

        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbFilterBy.SelectedIndex == 0)
            {
                txtFilter.Text = "";
                txtFilter.Visible = false;
                return;
            }
            else
            {
                txtFilter.Text = "";
                txtFilter.Visible = true;
                txtFilter.Focus();
                return;
            }
        }

        private void txtFilter_TextChanged(object sender, EventArgs e)
        {
            string FilterColumn = "";

            switch (cbFilterBy.Text)
            {

                case "L.D.L.AppID":
                    FilterColumn = "LocalDrivingLicenseApplicationID";
                    break;

                case "National No.":
                    FilterColumn = "NationalNo";
                    break;


                case "Full Name":
                    FilterColumn = "FullName";
                    break;

                case "Status":
                    FilterColumn = "Status";
                    break;


                default:
                    FilterColumn = "None";
                    break;


            }

            if (cbFilterBy.Text == "None" || txtFilter.Text == "")
            {
                _dtAllLocalDrivingLicenseApplications.DefaultView.RowFilter = "";
                lblRecordsCount.Text = dgvLocalDrivingLicenseApplications.Rows.Count.ToString();

                return;
            }
            if (FilterColumn == "LocalDrivingLicenseApplicationID")
            {
                _dtAllLocalDrivingLicenseApplications.DefaultView.RowFilter = string.Format("[{0}]={1}", FilterColumn, Convert.ToInt32(txtFilter.Text.Trim()));
            }
            else
            {
                _dtAllLocalDrivingLicenseApplications.DefaultView.RowFilter = string.Format("[{0}] like '{1}%'", FilterColumn, txtFilter.Text.Trim());
            }
            lblRecordsCount.Text = dgvLocalDrivingLicenseApplications.Rows.Count.ToString();

        }

        private void showApplicationDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {

            frmApplicationInfo frm = new frmApplicationInfo((int)dgvLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
            _LoadData();
        }

        private void editApplicationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddEditNewLocalDriverLicenseApplicationcs frm = new frmAddEditNewLocalDriverLicenseApplicationcs((int)dgvLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
            _LoadData();
        }

        private void txtFilter_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cbFilterBy.SelectedIndex == 1)

                e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }

        private void btnClose_Click_1(object sender, EventArgs e)
        {
            this.Close();

        }

        private void btnAddNew_Click(object sender, EventArgs e)
        {
            frmAddEditNewLocalDriverLicenseApplicationcs frm = new frmAddEditNewLocalDriverLicenseApplicationcs();
            frm.ShowDialog();
            _LoadData();
        }
        
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        
        private void sceduleTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmListTestAppointments frm = new frmListTestAppointments((int)dgvLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value, clsTestType.enTestType.VisionTest);
            frm.ShowDialog();
            _LoadData();

        }

        private void sceduleTestToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frmListTestAppointments frm = new frmListTestAppointments((int)dgvLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value, clsTestType.enTestType.WrittenTest);
            frm.ShowDialog();
            _LoadData();

        }

        private void sceduleTestToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            frmListTestAppointments frm = new frmListTestAppointments((int)dgvLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value, clsTestType.enTestType.StreetTest);
            frm.ShowDialog();
            _LoadData();

        }

        private void sceduelTestToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {
           

            int LocalDrivingLicenseApplicationID = (int)dgvLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value;
            clsLocalDrivingLicenseApplication LocalDrivingLicenseApplication =
                    clsLocalDrivingLicenseApplication.Find
                                                    (LocalDrivingLicenseApplicationID);

            int TotalPassedTests = (int)dgvLocalDrivingLicenseApplications.CurrentRow.Cells[5].Value;

            bool LicenseExists = LocalDrivingLicenseApplication.IsLicenseIssued();

            issueDrivingLicenseFirstTimeToolStripMenuItem.Enabled = (TotalPassedTests == 3) && !LicenseExists;

            showLicenseToolStripMenuItem.Enabled = LicenseExists;
            editApplicationToolStripMenuItem.Enabled = !LicenseExists && (LocalDrivingLicenseApplication.ApplicationStatus == (int)clsApplication.enApplicationStatus.New);
            sceduelTestToolStripMenuItem.Enabled = !LicenseExists;

            cancelApplicationToolStripMenuItem.Enabled = (LocalDrivingLicenseApplication.ApplicationStatus == (int)clsApplication.enApplicationStatus.New);

          
            deleteApplicationToolStripMenuItem.Enabled =
                (LocalDrivingLicenseApplication.ApplicationStatus == (int)clsApplication.enApplicationStatus.New);



            bool PassedVisionTest = LocalDrivingLicenseApplication.DosePassedTestType(clsTestType.enTestType.VisionTest); ;
            bool PassedWrittenTest = LocalDrivingLicenseApplication.DosePassedTestType(clsTestType.enTestType.WrittenTest);
            bool PassedStreetTest = LocalDrivingLicenseApplication.DosePassedTestType(clsTestType.enTestType.StreetTest);

            sceduelTestToolStripMenuItem.Enabled = (!PassedVisionTest || !PassedWrittenTest || !PassedStreetTest) && (LocalDrivingLicenseApplication.ApplicationStatus == (int)clsApplication.enApplicationStatus.New);

            if (sceduelTestToolStripMenuItem.Enabled)
            {
                mssceduleVisionTest.Enabled = !PassedVisionTest;

                mssceduleWrittenTest.Enabled = PassedVisionTest && !PassedWrittenTest;

                mssceduleStreetTest.Enabled = PassedVisionTest && PassedWrittenTest && !PassedStreetTest;

            }

        }

        private void deleteApplicationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to delete this local driving application?", "Confirm", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
            {
                if (clsLocalDrivingLicenseApplication.Delete((int)dgvLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value))
                {
                    MessageBox.Show("This local driving application has been deleted successfuly?", "Success", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                    return;
                }
                else
                {
                    MessageBox.Show("Deletion of local driving application failed ,due to connection of system!", "error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Deletion of local driving application Cancelled", "error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            _LoadData();
        }

        private void cancelApplicationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            clsLocalDrivingLicenseApplication ldla = clsLocalDrivingLicenseApplication.Find((int)dgvLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value);
            if (MessageBox.Show("Are you sure you want to cancel this local driving application?", "Confirm", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
            {
                if (ldla != null)
                {
                    if (ldla.ApplicationStatus == (int)clsApplication.enApplicationStatus.Cancelled)
                    {
                        MessageBox.Show("This local driving application its Status is  already cancelled ", "error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    if (ldla.Cancel())
                    {
                        MessageBox.Show("This local driving application has been cancelled successfuly?", "Success", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                        frmListLocalDrivingLicenseApplication_Load(null, null);
                        return;
                    }
                }
            }

            MessageBox.Show("Cancelling of local driving application Cancelled", "error", MessageBoxButtons.OK, MessageBoxIcon.Error);

        }

        private void showPersonLicenseHistoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int LocalDrivingLicenseApplicationID = (int)dgvLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value;
            clsLocalDrivingLicenseApplication localDrivingLicenseApplication = clsLocalDrivingLicenseApplication.Find(LocalDrivingLicenseApplicationID);

            frmShowPersonLicenseHistory frm = new frmShowPersonLicenseHistory(localDrivingLicenseApplication.ApplicantPersonID);
            frm.ShowDialog();
        }

        private void showLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int LocalDrivingLicenseApplicationID = (int)dgvLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value;

            int LicenseID = clsLocalDrivingLicenseApplication.Find(
               LocalDrivingLicenseApplicationID).GetActiveLicenseID();

            if (LicenseID != -1)
            {
                frmShowDriverLicenseInfo frm = new frmShowDriverLicenseInfo(LicenseID);
                frm.ShowDialog();

            }
            else
            {
                MessageBox.Show("No License Found!", "No License", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
    }

        private void issueDrivingLicenseFirstTimeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmIssueLicenseForFirsttime frm=new frmIssueLicenseForFirsttime((int)dgvLocalDrivingLicenseApplications.CurrentRow.Cells[0].Value);  
            frm.ShowDialog();
            frmListLocalDrivingLicenseApplication_Load(null, null);

        }

        private void button1_Click(object sender, EventArgs e)
        {
            frmAddEditNewLocalDriverLicenseApplicationcs frm = new frmAddEditNewLocalDriverLicenseApplicationcs();
            frm.ShowDialog();
            _LoadData();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();   
        }
    }
}
