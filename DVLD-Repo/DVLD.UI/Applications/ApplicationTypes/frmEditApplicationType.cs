using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DVLD.Business;
using DVLD_PROJECT.Global;

namespace DVLD_PROJECT.ApplicationTypes
{
    public partial class frmEditApplicationType : Form
    {
       
        private int _ApplicationID = -1;
        private clsApplicationType _ApplicationType = null;
        public frmEditApplicationType(int ApplicationID)
        {
            InitializeComponent();
            _ApplicationID = ApplicationID;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void frmEditApplicationType_Load(object sender, EventArgs e)
        {
            _ApplicationType = clsApplicationType.Find(_ApplicationID);
            if (_ApplicationType == null)
            {
                MessageBox.Show("This Application Type Of ID : " + _ApplicationID + " Not Found", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            txtApplicationFee.Text = _ApplicationType.ApplicationFees.ToString();
            txtApplicationTitle.Text = _ApplicationType.ApplicationTypeTitle.ToString();
            lblApplicationID.Text = _ApplicationID.ToString();
            txtApplicationTitle.Focus();
        }
       
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateChildren())
            {
                MessageBox.Show("Fix Errors ", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
           
            _ApplicationType.ApplicationFees=Convert.ToDecimal(txtApplicationFee.Text.Trim());
            _ApplicationType.ApplicationTypeTitle = txtApplicationTitle.Text.Trim();
            if (_ApplicationType.Save())
            {

                MessageBox.Show("Updated Successfuly", "Update Application Type", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            else
            {
                MessageBox.Show("Updated Failed ", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void txtApplicationTitle_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtApplicationTitle.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtApplicationTitle, "This Field is requierd");

            }
            else
            {
                errorProvider1.SetError(txtApplicationTitle, "");


            }
        }
        private void txtApplicationFee_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtApplicationFee.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtApplicationFee, "This Field is requierd");

            }
            else
            {
                errorProvider1.SetError(txtApplicationFee, "");


            }
        }
        private void txtApplicationFee_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar))
            {
                e.Handled = false; 
                return;
            }

            if (char.IsDigit(e.KeyChar))
            {
                e.Handled = false; 
                return;
            }

            
      
            e.Handled = true;
        }
    }
}
