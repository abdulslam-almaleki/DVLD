using Driver.Business;
using DVLD.Business;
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
using static System.Net.Mime.MediaTypeNames;

namespace DVLD_PROJECT.Applications.International_License
{
    public partial class frmListInternationalLicense : Form
    {
        DataTable _dtLicenses = clsInternationalLicense.GetAllInternationalLicenses();
        public frmListInternationalLicense()
        {
            InitializeComponent();
        }

        private void btnAddNew_Click(object sender, EventArgs e)
        {
            frmShowInternationalLicenseInfo frm = new frmShowInternationalLicenseInfo((int)dgvInternationalLicenses.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
        }

        private void frmListInternationalLicense_Load(object sender, EventArgs e)
        {
            dgvInternationalLicenses.DataSource = _dtLicenses;
            if (dgvInternationalLicenses.Rows.Count > 0)
            {
                dgvInternationalLicenses.Columns[0].HeaderText = "International ID";
                dgvInternationalLicenses.Columns[0].Width = 150;

                dgvInternationalLicenses.Columns[1].HeaderText = "Application ID";
                dgvInternationalLicenses.Columns[1].Width = 150;

                dgvInternationalLicenses.Columns[2].HeaderText = "Driver ID";
                dgvInternationalLicenses.Columns[2].Width = 100;

                dgvInternationalLicenses.Columns[3].HeaderText = "Local License ID";
                dgvInternationalLicenses.Columns[3].Width = 150;

                dgvInternationalLicenses.Columns[4].HeaderText = "Issue Date";
                dgvInternationalLicenses.Columns[4].Width = 150;

                dgvInternationalLicenses.Columns[5].HeaderText = "Expir Date";
                dgvInternationalLicenses.Columns[5].Width = 150;

                dgvInternationalLicenses.Columns[6].HeaderText = "Is Active";
                dgvInternationalLicenses.Columns[6].Width = 100;

                lblRecordsCount.Text = dgvInternationalLicenses.Rows.Count.ToString();
            }

            cbFilterBy.SelectedIndex = 0;

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbFilterBy.SelectedIndex == 0)
            {
                txtFilter.Text = "";
                txtFilter.Visible = false;
                cbIsActive.Visible = false;

                return;
            }
            else if (cbFilterBy.SelectedIndex == 5)
            {
                txtFilter.Visible = false;
                cbIsActive.Visible = true;
                cbIsActive.Focus();
                cbIsActive.SelectedIndex = 0;
                return;
            }
            else
            {
                txtFilter.Text = "";
                txtFilter.Visible = true;
                cbIsActive.Visible = false;

                txtFilter.Focus();
                return;
            }

        }

        private void txtFilter_TextChanged(object sender, EventArgs e)
        {
            string ColumnName = "";
            
                switch (cbFilterBy.Text)

                {
                    case "International ID":
                        ColumnName = "InternationalLicenseID";
                        break;
                    case "Application ID":
                        ColumnName = "ApplicationID";
                        break;
                   
                    case "Driver ID":
                        ColumnName = "DriverID";
                        break;
                    case "Local License ID":
                        ColumnName = "IssuedUsingLocalLicenseID";
                        break;
                    
                    case "Is Active":
                        ColumnName = "IsActive";
                        break;
                   
                default:
                    ColumnName = "None";
                    break;
            }

            if (cbFilterBy.Text == "None" || txtFilter.Text == "")
            {
                _dtLicenses.DefaultView.RowFilter = "";
                lblRecordsCount.Text = dgvInternationalLicenses.Rows.Count.ToString();

                return;
            }
            if(ColumnName== "InternationalLicenseID")
            {
                _dtLicenses.DefaultView.RowFilter = string.Format("[{0}]={1}", ColumnName, Convert.ToInt32(txtFilter.Text.Trim()));
            }
            if(ColumnName== "ApplicationID")
            {
                _dtLicenses.DefaultView.RowFilter = string.Format("[{0}]={1}", ColumnName, Convert.ToInt32(txtFilter.Text.Trim()));
            }
            if(ColumnName== "DriverID")
            {
                _dtLicenses.DefaultView.RowFilter = string.Format("[{0}]={1}", ColumnName, Convert.ToInt32(txtFilter.Text.Trim()));
            }
            if(ColumnName== "IssuedUsingLocalLicenseID")
            {
                _dtLicenses.DefaultView.RowFilter = string.Format("[{0}]={1}", ColumnName, Convert.ToInt32(txtFilter.Text.Trim()));
            }
            if(ColumnName== "IsActive")
            {
                _dtLicenses.DefaultView.RowFilter = string.Format("[{0}]={1}", ColumnName, Convert.ToInt32(txtFilter.Text.Trim()));
            }


        }

        private void cbIsActive_SelectedIndexChanged(object sender, EventArgs e)
        {

            string FilterColumn = "IsActive";
            int Value = cbIsActive.Text == "Active" ? 1 : 0;
            if (cbIsActive.SelectedIndex == 0)
            {
                _dtLicenses.DefaultView.RowFilter = "";
                lblRecordsCount.Text = dgvInternationalLicenses.Rows.Count.ToString();

                return;
            }

            _dtLicenses.DefaultView.RowFilter = string.Format("[{0}]={1}", FilterColumn, Value);
            lblRecordsCount.Text = dgvInternationalLicenses.Rows.Count.ToString();


        }

        private void showPersonDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int PersonID = clsDrivers.FindByID((int)dgvInternationalLicenses.CurrentRow.Cells[2].Value).PersonID;
            frmPersonDetails frm = new frmPersonDetails(PersonID);
            frm.ShowDialog();
            frmListInternationalLicense_Load(null, null);

        }

        private void showLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int LicenseID = (int)dgvInternationalLicenses.CurrentRow.Cells[0].Value;
            frmShowInternationalLicenseInfo frm = new frmShowInternationalLicenseInfo(LicenseID);
            frm.ShowDialog();
            frmListInternationalLicense_Load(null, null);

        }

        private void showPersonLicenseHistoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int DriverID = (int)dgvInternationalLicenses.CurrentRow.Cells[2].Value;
            int PersonID = clsDrivers.FindByID(DriverID).PersonID;
            frmShowPersonLicenseHistory frm = new frmShowPersonLicenseHistory(PersonID);
            frm.ShowDialog();
        }
    }
}