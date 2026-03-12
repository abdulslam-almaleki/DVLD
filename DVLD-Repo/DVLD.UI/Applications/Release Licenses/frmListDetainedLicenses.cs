using DetainedLicenses;
using DVLD.Business;
using DVLD_PROJECT.Global;
using DVLD_PROJECT.License;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_PROJECT.Detain___Release_Licenses
{
    public partial class frmListDetainedLicenses : Form
    {
        DataTable _dtAllDetainedLicenses;
        public frmListDetainedLicenses()
        {
            InitializeComponent();
        }

        private void frmManageDetainedLicenses_Load(object sender, EventArgs e)
        {
            _dtAllDetainedLicenses = clsDetainedLicenses.GetAll();
            dgvDetainedLicenses.DataSource = _dtAllDetainedLicenses;
            if (dgvDetainedLicenses.Rows.Count > 0)
            {
                dgvDetainedLicenses.Columns[0].HeaderText = "Detain ID";
                dgvDetainedLicenses.Columns[0].Width = 100;

                dgvDetainedLicenses.Columns[1].HeaderText = "License ID";
                dgvDetainedLicenses.Columns[1].Width = 150;

                dgvDetainedLicenses.Columns[2].HeaderText = "Detain Date";
                dgvDetainedLicenses.Columns[2].Width = 200;

                dgvDetainedLicenses.Columns[3].HeaderText = "Is Released";
                dgvDetainedLicenses.Columns[3].Width = 100;

                dgvDetainedLicenses.Columns[4].HeaderText = "Fine Fees";
                dgvDetainedLicenses.Columns[4].Width = 100;

                dgvDetainedLicenses.Columns[5].HeaderText = "Release Date";
                dgvDetainedLicenses.Columns[5].Width = 200;

                dgvDetainedLicenses.Columns[6].HeaderText = "National No.";
                dgvDetainedLicenses.Columns[6].Width = 100;

                dgvDetainedLicenses.Columns[7].HeaderText = "Full Name";
                dgvDetainedLicenses.Columns[7].Width = 200;

                dgvDetainedLicenses.Columns[8].HeaderText = "Release Application ID";
                dgvDetainedLicenses.Columns[8].Width = 100;
            }
            cbIsReleased.Visible = false;
            lblRecordsCount.Text = dgvDetainedLicenses.Rows.Count.ToString();
            cbFilterBy.SelectedIndex = 0;
            cbIsReleased.SelectedIndex = 0;

        
        }

        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbFilterBy.SelectedIndex == 0)
            {
                txtFilter.Visible = false;
                cbIsReleased.Visible = false;

            }
            else if (cbFilterBy.SelectedIndex == 3)
            {
                txtFilter.Visible = false;
                cbIsReleased.Visible = true;
            }
            else
            {
                txtFilter.Visible = true;
                cbIsReleased.Visible = false;
                txtFilter.Focus();
            }

        }

        private void txtFilter_TextChanged(object sender, EventArgs e)
        {
            string ColumnName = "";
            switch (cbFilterBy.Text)
            {
                case "Detain ID":
                    ColumnName = "DetainID";
                    break;

                case "License ID ":
                    ColumnName = "LicenseID";
                    break;

                case "National No":
                    ColumnName = "NationalNo";
                    break;

                case "Full Name":
                    ColumnName = "FullName";
                    break;

                case "Release ApplicationID":
                    ColumnName = "ReleaseApplicationID";
                    break;

                default:
                    ColumnName = "";
                    break;
            }

            if (cbFilterBy.Text == "None")
            {

                _dtAllDetainedLicenses.DefaultView.RowFilter = "";
                lblRecordsCount.Text = dgvDetainedLicenses.Rows.Count.ToString();

            }
            if (ColumnName == "DetainID" || ColumnName == "LicenseID" || ColumnName == "ReleaseApplicationID")
            {
                _dtAllDetainedLicenses.DefaultView.RowFilter = string.Format("[{0}] = {1}", ColumnName, txtFilter.Text.Trim());
                lblRecordsCount.Text = dgvDetainedLicenses.Rows.Count.ToString();
            }
            else
            {
                _dtAllDetainedLicenses.DefaultView.RowFilter = string.Format("[{0}] like  '{1}%'", ColumnName, txtFilter.Text.Trim());
                lblRecordsCount.Text = dgvDetainedLicenses.Rows.Count.ToString();
            }

        }

        private void cbIsReleased_SelectedIndexChanged(object sender, EventArgs e)
        {
            string ColumnName = "";
            if (cbFilterBy.Text == "Is Released") { ColumnName = "IsReleased"; }

            int ChoiceResult = cbIsReleased.SelectedIndex == 1 ? 1 : 0;

            if (cbIsReleased.Text == "None")
            {

                _dtAllDetainedLicenses.DefaultView.RowFilter = "";
                lblRecordsCount.Text = dgvDetainedLicenses.Rows.Count.ToString();

            }
            else
            {
                _dtAllDetainedLicenses.DefaultView.RowFilter = string.Format("[{0}] = {1}", ColumnName, ChoiceResult);
                lblRecordsCount.Text = dgvDetainedLicenses.Rows.Count.ToString();
            }

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnDetain_Click(object sender, EventArgs e)
        {
            frmDetainLicense frm = new frmDetainLicense();
            frm.ShowDialog();
        }
        private void txtFilter_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (txtFilter.Text != "Full Name" || txtFilter.Text != "National No")
            {
                e.Handled = !char.IsDigit(e.KeyChar)&&!char.IsControl(e.KeyChar);
            }
        }

        private void btnRelease_Click(object sender, EventArgs e)
        {
            frmReleaseLicense frm = new frmReleaseLicense();    
            frm.ShowDialog();
        }

        private void showPersonDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int PersonID = clsLicense.Find((int)dgvDetainedLicenses.CurrentRow.Cells[1].Value).DriverInfo.PersonID;
            frmPersonDetails frm = new frmPersonDetails(PersonID);
            frm.ShowDialog();
            frmManageDetainedLicenses_Load(null, null);
        }

        private void showLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmShowDriverLicenseInfo frm = new frmShowDriverLicenseInfo((int)dgvDetainedLicenses.CurrentRow.Cells[1].Value);
            frm.ShowDialog();
            frmManageDetainedLicenses_Load(null, null);

        }

        private void ShowPersonLicenseHistoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int PersonID = clsLicense.Find((int)dgvDetainedLicenses.CurrentRow.Cells[1].Value).DriverInfo.PersonID;

            frmShowPersonLicenseHistory frm = new frmShowPersonLicenseHistory(PersonID);
            frm.ShowDialog();
            frmManageDetainedLicenses_Load(null, null);

        }

        private void ReleaseDetainedLicenseFirstTimeToolStripMenuItem_Click(object sender, EventArgs e)
        {

            int LicenseID = (int)dgvDetainedLicenses.CurrentRow.Cells[1].Value;

            frmReleaseLicense frm = new frmReleaseLicense(LicenseID);
            frm.ShowDialog();
            frmManageDetainedLicenses_Load(null, null);

        }

        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {
            ReleaseDetainedLicenseFirstTimeToolStripMenuItem.Enabled = !(bool)dgvDetainedLicenses.CurrentRow.Cells[3].Value ;
        }
    }
}
