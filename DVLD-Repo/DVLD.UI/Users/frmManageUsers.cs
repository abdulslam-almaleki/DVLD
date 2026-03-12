using DVLD_PROJECT.Users;
using DVLD_PROJECT.People;

using DVLD.Business;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_PROJECT
{
    public partial class frmManageUsers : Form
    {
        private static DataTable _dtAllUsers = clsUser.GetAll();

        public frmManageUsers()
        {
            InitializeComponent();
        }
        private void frmManageUsers_Load(object sender, EventArgs e)
        {
            _LoadUsers();
        }
        void _LoadUsers()
        {
            _dtAllUsers = clsUser.GetAll();
            dgvShowUser.DataSource = _dtAllUsers;
            lblRecordsCount.Text = dgvShowUser.Rows.Count.ToString();
            if (dgvShowUser.Rows.Count > 0)
            {
                dgvShowUser.Columns[0].HeaderText = "User ID";
                dgvShowUser.Columns[0].Width = 100;

                dgvShowUser.Columns[1].HeaderText = "Person ID";
                dgvShowUser.Columns[1].Width = 120;

                dgvShowUser.Columns[2].HeaderText = "Full Name";
                dgvShowUser.Columns[2].Width = 300;

                dgvShowUser.Columns[3].HeaderText = "User Name";
                dgvShowUser.Columns[3].Width = 200;

                dgvShowUser.Columns[4].HeaderText = "Is Active";
                dgvShowUser.Columns[4].Width = 100;

                cbFilterBy.SelectedIndex = 0;
            }

            lblRecordsCount.Text = dgvShowUser.Rows.Count.ToString();
        }
       
        private void dgvShowUser_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvShowUser.Rows.Count > 0)
            {
                frmUserInfo frm = new frmUserInfo((int)dgvShowUser.CurrentRow.Cells[0].Value);
                frm.ShowDialog();

            }
        }
        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbFilterBy.SelectedIndex == 0)
            {
                txtFilter.Visible = false;
                cbIsActive.Visible = false;

            }
            else if(cbFilterBy.SelectedIndex==5)
            {
                txtFilter.Visible = false;
                cbIsActive.Visible = true;
                cbIsActive.Focus();
                cbIsActive.SelectedIndex = 0;
            }
            else
            {
                txtFilter.Visible = (cbFilterBy.Text!="None");
                cbIsActive.Visible = false;

                txtFilter.Text = "";
                txtFilter.Focus();
            }
        }
        private void txtFilter_TextChanged(object sender, EventArgs e)
        {
            string FilterColumn = "";
            switch (cbFilterBy.Text)
            {
                case "User ID": FilterColumn = "UserID"; break;
                case "Person ID": FilterColumn = "PersonID"; break;
                case "Full Name": FilterColumn = "FullName"; break;
                case "User Name": FilterColumn = "UserName"; break;
                case "IsActive": FilterColumn = "Is Active"; break;

                default: break;
            }
            if (cbFilterBy.Text == "None" || txtFilter.Text == "")
            {
                _dtAllUsers.DefaultView.RowFilter = "";
                lblRecordsCount.Text = dgvShowUser.Rows.Count.ToString();

                return;
            }
            if (FilterColumn == "PersonID" || FilterColumn == "UserID")
            {
                _dtAllUsers.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterColumn, txtFilter.Text.Trim());
                lblRecordsCount.Text = dgvShowUser.Rows.Count.ToString();
            }
          
            else
            {
                _dtAllUsers.DefaultView.RowFilter = string.Format("[{0}] like '{1}%'", FilterColumn, txtFilter.Text.Trim());
                lblRecordsCount.Text = dgvShowUser.Rows.Count.ToString();
            }

        }
        private void updateToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
            if (dgvShowUser.Rows.Count > 0)
            {
                frmAddEditUser frm = new frmAddEditUser((int)dgvShowUser.CurrentRow.Cells[0].Value);
                frm.ShowDialog();
                frmManageUsers_Load(null,null);
                
            }


        }
        private void detailesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dgvShowUser.Rows.Count > 0)
            {
                frmUserInfo frm = new frmUserInfo((int)dgvShowUser.CurrentRow.Cells[0].Value);
                frm.ShowDialog();

            }
        }
        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are You Sure want to delete?", "Info", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning) == DialogResult.OK)
            {
                try
                {
                    if (clsUser.Delete((int)dgvShowUser.CurrentRow.Cells[0].Value))
                    {
                        MessageBox.Show("User Deleted Successfuly!", "", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                        frmManageUsers_Load(null,null);
                    }
                    else
                    {
                        MessageBox.Show("User Deletion Failed!", "", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error:" + ex.Message);
                }

            }
        }
        private void dgvShowUser_CellClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void txtFilter_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cbFilterBy.Text == "Person ID" || cbFilterBy.Text == "User ID")
            {
                e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
            }
        }
        private void AddNew_Click(object sender, EventArgs e)
        {
            OpenAddForm();
            frmManageUsers_Load(null,null);

        }
        private void btnAddNew_Click(object sender, EventArgs e)
        {
            OpenAddForm();
            frmManageUsers_Load(null,null);

        }
        private void OpenAddForm()
        {
            frmAddEditUser frm = new frmAddEditUser();
            frm.ShowDialog();
            frmManageUsers_Load(null,null);
        }

        private void cbIsActive_SelectedIndexChanged(object sender, EventArgs e)
        {
            string FilterColumn = "IsActive";
            int Value= cbIsActive.Text == "Active" ? 1: 0;
            if (cbIsActive.SelectedIndex == 0)
            {
                _dtAllUsers.DefaultView.RowFilter = "";
                lblRecordsCount.Text = dgvShowUser.Rows.Count.ToString();

                return;
            }

            _dtAllUsers.DefaultView.RowFilter = string.Format("[{0}]={1}", FilterColumn, Value) ;
                lblRecordsCount.Text = dgvShowUser.Rows.Count.ToString();

            
        }

        private void toolStripMenuChangePassword_Click(object sender, EventArgs e)
        {
            if (dgvShowUser.Rows.Count > 0)
            {
                frmChangePassword frm = new frmChangePassword((int)dgvShowUser.CurrentRow.Cells[0].Value);
                frm.ShowDialog();

            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();

        }

        private void btnAddNew_Click_1(object sender, EventArgs e)
        {

            OpenAddForm();
            frmManageUsers_Load(null, null);
        }
    }
}
