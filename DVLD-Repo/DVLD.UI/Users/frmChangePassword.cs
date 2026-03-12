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

namespace DVLD_PROJECT.Users
{
    public partial class frmChangePassword : Form
    {
        private clsUser _User = null;
        private int _UserID = -1;
        public frmChangePassword(int UserID)
        {
            InitializeComponent();
            _UserID = UserID;
        }
        private void frmChangePassword_Load(object sender, EventArgs e)
        {
            txtCurrentPassword.Focus();
            _ResetDefaultValues();
            _User = clsUser.Find(_UserID);
            if (_User == null)
            {
                MessageBox.Show("This Uset Is Not Exsists");
                this.Close();
                return;
            }
            ctrlUserCard1.LoadUserInfo(_UserID);
           
        }
        private void _ResetDefaultValues()
        {
            txtCurrentPassword.Text = "";
            txtNewPassword.Text = "";
            txtConfirmPassword.Text = "";
            
        }
        private void txtCurrentPassword_Validating(object sender, CancelEventArgs e)
        {

            if (string.IsNullOrEmpty(txtCurrentPassword.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtCurrentPassword, "Current User is Requierd");
            }
            
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtCurrentPassword, "");

            }

            if (_User.Password!=txtCurrentPassword.Text)
            {
                e.Cancel = true;
                errorProvider1.SetError(txtCurrentPassword, "This in not Current Password");
            }
            else
            {
                errorProvider1.SetError(txtCurrentPassword, "");
            }

        }
        private void txtNewPassword_Validating(object sender, CancelEventArgs e)
        {

            if (string.IsNullOrEmpty(txtNewPassword.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtNewPassword, "New Password is Requierd");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtNewPassword, "");

            }
        }
        private void txtConfirmPassword_Validating(object sender, CancelEventArgs e)
        {

            if (txtConfirmPassword.Text.Trim() != txtNewPassword.Text.Trim())
            {
                e.Cancel = true;
                errorProvider1.SetError(txtConfirmPassword, "Password is Not Correct!");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtConfirmPassword, "");

            }
        }
 
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {

            if (!ValidateChildren())
            {
                MessageBox.Show("Sorry Fix Errors!");
                return;
            }

            if (clsUser.ChangePassword(_UserID, txtNewPassword.Text.Trim()))
            {

                MessageBox.Show("Password Has Changed Successfuly");
                this.Close();
                return;


            }

            MessageBox.Show("Password Has not Changed ");
        }
    }
    }
