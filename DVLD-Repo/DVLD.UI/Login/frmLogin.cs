using DVLD.Business;
using DVLD_PROJECT.Global;
using DVLD_PROJECT.People;
using System;
using System.ComponentModel;
using System.Diagnostics.Eventing.Reader;
using System.IO;
using System.Windows.Forms;
namespace DVLD_PROJECT
{
    public partial class frmLogin : Form
    {
        clsUser _User = null;
        public frmLogin()
        {
            InitializeComponent();
        }
        private void btnLogin_Click(object sender, EventArgs e)
        {
            _User = clsUser.FindByUserNameAndPassword(txtUserName.Text.Trim(), txtPassword.Text.Trim());
            if (_User != null)
            {
                if (_User.IsActive)
                {
                    frmMain frmMain = new frmMain(this);
                    this.Hide();
                    clsGlobal.CurrentUser = _User;
                    frmMain.ShowDialog();
                    if (chkRememberMe.Checked)
                    {
                        clsGlobal.RememberUsernameAndPassword(txtUserName.Text.Trim(), txtPassword.Text.Trim());
                    }
                    else
                    {
                        clsGlobal.RememberUsernameAndPassword("", "");
                    }
                }
                else
                {
                    MessageBox.Show("Sorry User is Not Active!", "Wrong Cardtional", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
            else
            {
                MessageBox.Show("Sorry User Name/ Password Wrong!", "Wrong Cardtional", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
        }
        private void frmLogin_Load(object sender, EventArgs e)
        {

            string Password = "";
            string UserName = "";
            if (clsGlobal.GetStoredCredential(ref UserName, ref Password))
            {
                txtUserName.Text = UserName;
                txtPassword.Text = Password;
                txtUserName.Focus();
                chkRememberMe.Checked = true;
            }
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
           Application.Exit();
        }

        private void txtPassword_Enter(object sender, EventArgs e)
        {
        }

        private void txtPassword_Leave(object sender, EventArgs e)
        {
            btnLogin_Click(null, null);
        }

        private void gunaLabel1_Click(object sender, EventArgs e)
        {

        }

        private void gunaLabel2_Click(object sender, EventArgs e)
        {

        }

        private void txtUserName_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtUserName_KeyDown(object sender, KeyEventArgs e)
        {

        }

        private void txtUserName_Enter(object sender, EventArgs e)
        {
            btnLogin_Click(null, null);

        }

        

        private void txtUserName_Leave(object sender, EventArgs e)
        {
            btnLogin_Click(null, null);
        }
    }
}