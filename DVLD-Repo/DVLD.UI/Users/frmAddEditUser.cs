
using DVLD.Business;
using DVLD_PROJECT.People;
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
    public partial class frmAddEditUser : Form
    {
        int _UserID = -1;
        clsUser _User;
        enum enMode { Update = 1, AddNew = 2 };
        enMode _Mode = enMode.AddNew;
        public frmAddEditUser()
        {
            InitializeComponent();

            _Mode = enMode.AddNew;
        }
        public frmAddEditUser(int UserID)
        {
            InitializeComponent();
            _UserID = UserID;

            _Mode = enMode.Update;

        }
        private void frmAddEditUser_Load(object sender, EventArgs e)
        {
            _ResetDefaultValues();
            if (_Mode == enMode.Update)
                _LoadUserInfo();
        }

        private void _ResetDefaultValues()
        {

            if (_Mode == enMode.AddNew)
            {
                lblMode.Text = "Add New User";
                this.Text = "Add New User";
                tcLoginInfo.Enabled = false;
                ctrlPersonCardWithFilter1.FilterFocus();
                _User = new clsUser();
            }
            else
            {
                lblMode.Text = "Update User";
                this.Text = "Update User";
                tcLoginInfo.Enabled = false;
                btnSave.Enabled = true;
            }
            txtUserName.Text = "";
            txtPassword.Text = "";
            txtConfirm.Text = "";
            chkActive.Checked = true;

        }
        private void _LoadUserInfo()
        {
            _User = clsUser.Find(_UserID);

            if (_User == null)
            {
                MessageBox.Show("No User with ID = " + _User, "User Not Found", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                this.Close();

                return;
            }


            ctrlPersonCardWithFilter1.LoadPersonInfo(_User.PersonID);
            ctrlPersonCardWithFilter1.FilterEnable = false;
            _LoadUserDataValue();
        }

        void _LoadUserDataValue()
        {
            lblUserID.Text = _UserID.ToString();
            txtUserName.Text = _User.UserName;
            txtPassword.Text = _User.Password;
            txtConfirm.Text = _User.Password;
            chkActive.Checked = _User.IsActive;
        }
  
      
        private bool _PasswordEqueld() { return txtConfirm.Text.Trim() == txtPassword.Text.Trim(); }
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void btnBack_Click(object sender, EventArgs e)
        {
            tcAddNewUser.SelectedIndex = 0;
        }
        private void txtPassword_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtPassword.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtPassword, "Password is Requierd");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtPassword, "");

            }
            txtConfirm.Focus();
        }
        private void txtConfirm_Validating(object sender, CancelEventArgs e)
        {
            if (txtConfirm.Text.Trim()!=txtPassword.Text.Trim())
            {
                e.Cancel = true;
                errorProvider1.SetError(txtConfirm, "Password confirmation is The Same As Password");
            }

            else
            {
                errorProvider1.SetError(txtConfirm, "");
            }
        }
        private void txtUserName_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtUserName.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtUserName, "User Name is Requierd");
                return;
            }
            else
            {              
                e.Cancel = false;
                errorProvider1.SetError(txtUserName, "");
            }
            if (_Mode == enMode.AddNew)
            {
                if (clsUser.IsUserExist(txtUserName.Text.Trim()))
                {
                    e.Cancel = true;
                    errorProvider1.SetError(txtUserName, "User Name is Requierd");
                }
                else
                {
                    e.Cancel = false;
                    errorProvider1.SetError(txtUserName, "");
                }
            }
            else
            {
                if (_User.UserName != txtUserName.Text.Trim())
                {
                    if (clsUser.IsUserExist(txtUserName.Text.Trim()))
                    {
                        e.Cancel = true;
                        errorProvider1.SetError(txtUserName, "username is used by another user");
                        return;
                    }
                    else
                    {
                        errorProvider1.SetError(txtUserName, null);
                    };
                }

            }
        }
        private void frmAddEditUser_Activated(object sender, EventArgs e)
        {
            ctrlPersonCardWithFilter1.FilterFocus();
        }

        private void lblMode_Click(object sender, EventArgs e)
        {

        }

       
        private void btnSave_Click_1(object sender, EventArgs e)
        {



            if (!ValidateChildren())
            {
                MessageBox.Show("Please fix validation errors before saving.");
                return;
            }



            _User.PersonID = ctrlPersonCardWithFilter1.PersonID;
            _User.UserName = txtUserName.Text;
            _User.Password = txtPassword.Text;
            _User.IsActive = chkActive.Checked;

            if (_User.Save())
            {
                lblUserID.Text = _User.UserID.ToString();
                _Mode = enMode.Update;
                lblMode.Text = "Update User";
                this.Text = "Update User";
                MessageBox.Show("User Saved Successfuly");
                this.Close();

            }
            else
                MessageBox.Show("Error: Data Is not Saved Successfully.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

        }

        private void btnNext_Click_1(object sender, EventArgs e)
        {

            if (_Mode == enMode.Update)
            {
                tcAddNewUser.SelectedIndex = 1;
                tcLoginInfo.Enabled = true;
                btnSave.Enabled = true;
                return;
            }


            if (ctrlPersonCardWithFilter1.PersonID != -1)
            {
                if (clsUser.IsUserExistForPersonID(ctrlPersonCardWithFilter1.PersonID))
                {
                    MessageBox.Show("This Person Is Already Exists as a user ... Choose Another One!");
                    tcAddNewUser.TabPages[1].Enabled = false;
                    return;
                }
                else
                {
                    btnSave.Enabled = true;
                    tcLoginInfo.Enabled = true;
                    tcAddNewUser.SelectedTab = tcAddNewUser.TabPages["tcLoginInfo"];
                }
            }
            else
            {
                MessageBox.Show("Please Select a Person", "Select a Person", MessageBoxButtons.OK, MessageBoxIcon.Error);
                ctrlPersonCardWithFilter1.FilterFocus();
            }

        }

        private void btnClose_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnBack_Click_1(object sender, EventArgs e)
        {
            tcAddNewUser.SelectedIndex = 0;

        }
    }
}
