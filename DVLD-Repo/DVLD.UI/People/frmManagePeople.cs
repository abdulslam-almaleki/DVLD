using DVLD.Business;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_PROJECT.People
{
    public partial class frmManagePeople : Form
    {

        private static string[] Cols = { "PersonID", "NationalNo",
                                                       "FirstName", "SecondName", "ThirdName", "LastName",
                                                       "Gendor", "DateOfBirth", "CountryName",
                                                       "Phone", "Email" };
        static private DataTable _dtAllPeople = clsPerson.GetAll();
        private DataTable _dtPeople = _dtAllPeople.DefaultView.ToTable(false, Cols);

        public frmManagePeople()
        {
            InitializeComponent();
        }
        private void frmManagePeople_Load(object sender, EventArgs e)
        {
            dgvShowPeople.DataSource = _dtPeople;
            if (_dtPeople.Rows.Count > 0)
            {

                dgvShowPeople.Columns[0].HeaderText = "Person ID";
                dgvShowPeople.Columns[0].Width = 110;

                dgvShowPeople.Columns[1].HeaderText = "National No.";
                dgvShowPeople.Columns[1].Width = 120;


                dgvShowPeople.Columns[2].HeaderText = "First Name";
                dgvShowPeople.Columns[2].Width = 120;

                dgvShowPeople.Columns[3].HeaderText = "Second Name";
                dgvShowPeople.Columns[3].Width = 140;


                dgvShowPeople.Columns[4].HeaderText = "Third Name";
                dgvShowPeople.Columns[4].Width = 120;

                dgvShowPeople.Columns[5].HeaderText = "Last Name";
                dgvShowPeople.Columns[5].Width = 120;

                dgvShowPeople.Columns[6].HeaderText = "Gendor";
                dgvShowPeople.Columns[6].Width = 120;

                dgvShowPeople.Columns[7].HeaderText = "Date Of Birth";
                dgvShowPeople.Columns[7].Width = 140;

                dgvShowPeople.Columns[8].HeaderText = "Nationality";
                dgvShowPeople.Columns[8].Width = 120;


                dgvShowPeople.Columns[9].HeaderText = "Phone";
                dgvShowPeople.Columns[9].Width = 120;


                dgvShowPeople.Columns[10].HeaderText = "Email";
                dgvShowPeople.Columns[10].Width = 170;

            }


            cbFilterBy.SelectedIndex = 0;
            lblRecordsCount.Text=dgvShowPeople.Rows.Count.ToString();
        }

     
        
        void _RefreshPeople()
        {
            _dtAllPeople = clsPerson.GetAll();
            _dtPeople = _dtAllPeople.DefaultView.ToTable(false,Cols);


            dgvShowPeople.DataSource = _dtPeople;

            lblRecordsCount.Text = _dtPeople.Rows.Count.ToString();
        }
        private void btnAddNew_Click(object sender, EventArgs e)
        {
            frmAddEditPerson frm = new frmAddEditPerson(-1);
            frm.ShowDialog();
            _RefreshPeople();
        }
        private void updateToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            if (dgvShowPeople.CurrentRow != null)
            {
                frmAddEditPerson frm = new frmAddEditPerson((int)dgvShowPeople.CurrentRow.Cells[0].Value);
                frm.ShowDialog();
                _RefreshPeople();
            }
        }
        private void detailesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dgvShowPeople.CurrentRow != null)
            {
                frmPersonDetails frm = new frmPersonDetails((int)dgvShowPeople.CurrentRow.Cells[0].Value);
                frm.ShowDialog();
            }
        }
        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvShowPeople.CurrentRow == null)
                    return;

                if (MessageBox.Show("Are You Sure ?", "Sure", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
                {
                    if (clsPerson.Delete((int)dgvShowPeople.CurrentRow.Cells[0].Value))
                    {
                        MessageBox.Show("Deleted Done Successfully");
                        _RefreshPeople();
                    }
                    else
                    {
                        MessageBox.Show("Delete Failed");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void sendEmailToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("This Functionality is not omplemnted yet", "information", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        private void sendMessageToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("This Functionality is not omplemnted yet", "information", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }
        private void AddNew_Click(object sender, EventArgs e)
        {
            frmAddEditPerson frm = new frmAddEditPerson(-1);
            frm.ShowDialog();
            _RefreshPeople();
        }

        private void txtFilter_TextChanged(object sender, EventArgs e)
        {
            string FilterColumn = "";
            switch (cbFilterBy.Text)
            {
                case "Person ID":
                    FilterColumn = "PersonID";
                    break;

                case "National No.":
                    FilterColumn = "NationalNo";
                    break;

                case "First Name":
                    FilterColumn = "FirstName";
                    break;

                case "Second Name":
                    FilterColumn = "SecondName";
                    break;

                case "Third Name":
                    FilterColumn = "ThirdName";
                    break;

                case "Last Name":
                    FilterColumn = "LastName";
                    break;

                case "Nationality":
                    FilterColumn = "CountryName";
                    break;

                case "Gendor":
                    FilterColumn = "Gendor";
                    break;

                case "Phone":
                    FilterColumn = "Phone";
                    break;

                case "Email":
                    FilterColumn = "Email";
                    break;

                default:
                    FilterColumn = "None";
                    break;

            }
            if (txtFilter.Text.Trim() == "" || cbFilterBy.Text == "None")
            {
                _dtPeople.DefaultView.RowFilter = "";
                lblRecordsCount.Text = _dtPeople.Rows.Count.ToString();
                return;
            }
            if (cbFilterBy.Text == "Person ID")
                _dtPeople.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterColumn, txtFilter.Text.Trim());
            else
                _dtPeople.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", FilterColumn, txtFilter.Text.Trim());

            lblRecordsCount.Text = _dtPeople.Rows.Count.ToString();

        }

        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbFilterBy.Text == "None")
                txtFilter.Visible = false;
            else
                txtFilter.Visible = true;
        }

        private void dgvShowPeople_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dgvShowPeople_DoubleClick(object sender, EventArgs e)
        {
            frmPersonDetails frm = new frmPersonDetails((int)dgvShowPeople.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
            _RefreshPeople();
        }

        private void txtFilter_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cbFilterBy.Text == "Person ID")
                e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }

        private void btnClose_Click_1(object sender, EventArgs e)
        {
            this.Close();

        }

        private void btnAddNew_Click_1(object sender, EventArgs e)
        {

            frmAddEditPerson frm = new frmAddEditPerson(-1);
            frm.ShowDialog();
            _RefreshPeople();
        }
    }
}