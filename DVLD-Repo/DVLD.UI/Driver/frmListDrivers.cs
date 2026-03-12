using Driver.Business;
using DVLD_PROJECT.Global;
using DVLD_PROJECT.License;
using DVLD_PROJECT.License.International_License;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_PROJECT.Driver
{
    public partial class frmListDrivers : Form
    {
        DataTable _dtGetAllDrivers;
        public frmListDrivers()
        {
            InitializeComponent();
        }

        private void frmListDrivers_Load(object sender, EventArgs e)
        {
            _dtGetAllDrivers = clsDrivers.GetAll();
            dgvShowDrivers.DataSource = _dtGetAllDrivers;
            if (dgvShowDrivers.Rows.Count > 0)
            {
                dgvShowDrivers.Columns[0].HeaderText = "Driver ID";
                dgvShowDrivers.Columns[0].Width = 100;

                dgvShowDrivers.Columns[1].HeaderText = "Person ID";
                dgvShowDrivers.Columns[1].Width = 80;

                dgvShowDrivers.Columns[2].HeaderText = "National No";
                dgvShowDrivers.Columns[2].Width = 80;

                dgvShowDrivers.Columns[3].HeaderText = "Full Name";
                dgvShowDrivers.Columns[3].Width = 200;

                dgvShowDrivers.Columns[4].HeaderText = "Date";
                dgvShowDrivers.Columns[4].Width = 150;

                dgvShowDrivers.Columns[5].HeaderText = "Active License";
                dgvShowDrivers.Columns[5].Width = 100;
            }

            lblRecordsCount.Text = dgvShowDrivers.Rows.Count.ToString();
            cbFilterBy.SelectedIndex = 0;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbFilterBy.SelectedIndex != 0)
            {
                txtFilter.Visible = true;
                txtFilter.Focus();
            }
            else
            {
                txtFilter.Visible = false;
            }

        }

        private void txtFilter_TextChanged(object sender, EventArgs e)
        {
            string ColumnName = "";
            switch (cbFilterBy.Text)
            {
                case "Driver ID":
                    ColumnName = "DriverID";
                    break;
                case "Person ID":
                    ColumnName = "PersonID";
                    break;
                case "National No":
                    ColumnName = "NationalNo";
                    break;
                case "Full Name":
                    ColumnName = "FullName";
                    break;
                case "Active Licenses":
                    ColumnName = "NumberOfActiveLicenses";
                    break;

            }
            if (cbFilterBy.Text == "None" || txtFilter.Text == "")
            {
                _dtGetAllDrivers.DefaultView.RowFilter = "";
                lblRecordsCount.Text = dgvShowDrivers.Rows.Count.ToString();

                return;
            }

            if (ColumnName == "DriverID")
            {
                _dtGetAllDrivers.DefaultView.RowFilter = string.Format("[{0}] = {1}", ColumnName, txtFilter.Text.Trim());
                lblRecordsCount.Text = dgvShowDrivers.Rows.Count.ToString();

            }

            if (ColumnName == "PersonID")
            {
                _dtGetAllDrivers.DefaultView.RowFilter = string.Format("[{0}] = {1}", ColumnName, txtFilter.Text.Trim());
                lblRecordsCount.Text = dgvShowDrivers.Rows.Count.ToString();

            }

            if (ColumnName == "NationalNo")
            {
                _dtGetAllDrivers.DefaultView.RowFilter = string.Format("[{0}] like '{1}%'", ColumnName, txtFilter.Text.Trim());
                lblRecordsCount.Text = dgvShowDrivers.Rows.Count.ToString();

            }

            if (ColumnName == "FullName")
            {
                _dtGetAllDrivers.DefaultView.RowFilter = string.Format("[{0}] like '{1}%'", ColumnName, txtFilter.Text.Trim());
                lblRecordsCount.Text = dgvShowDrivers.Rows.Count.ToString();

            }

            if (ColumnName == "NumberOfActiveLicenses")
            {
                _dtGetAllDrivers.DefaultView.RowFilter = string.Format("[{0}] = {1}", ColumnName, txtFilter.Text.Trim());
                lblRecordsCount.Text = dgvShowDrivers.Rows.Count.ToString();

            }

        }

        private void txtFilter_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cbFilterBy.Text == "Driver ID" || cbFilterBy.Text == "Person ID" || cbFilterBy.Text == "Active Licenses")
            {
                e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);

            }

        }

        private void showPersonDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmPersonDetails frm = new frmPersonDetails((int)dgvShowDrivers.CurrentRow.Cells[1].Value);
            frm.ShowDialog();
            frmListDrivers_Load(null, null);

        }

        private void IssueIntnationalLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Not Implemented Yet");

        }

        private void showPersonLicenseHistoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int PersonID = (int)dgvShowDrivers.CurrentRow.Cells[1].Value;


            frmShowPersonLicenseHistory frm = new frmShowPersonLicenseHistory(PersonID);
            frm.ShowDialog();
        }

    }
}
