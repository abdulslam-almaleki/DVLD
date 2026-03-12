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

namespace DVLD_PROJECT.Applications.International_License
{
    public partial class frmShowInternationalLicenseInfo : Form
    {
        int _InternationalDrivingLicensApplicationID = -1;

        public frmShowInternationalLicenseInfo(int InternationalID)
        {
            InitializeComponent();
            _InternationalDrivingLicensApplicationID= InternationalID;
        }

        private async void frmShowInternationalLicenseInfo_Load(object sender, EventArgs e)
        {
            if (_InternationalDrivingLicensApplicationID != -1)
            {
                clsInternationalLicense License = clsInternationalLicense.Find(_InternationalDrivingLicensApplicationID);
                if (License == null)
                {
                    MessageBox.Show("Error: The International License is not Exist !", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    this.Close();
                    return;
                }
                await ctrlInternationalLicenseInfo1.LoadDataAsync(_InternationalDrivingLicensApplicationID);
            }
            else
            {
                MessageBox.Show("Error: The International License is not Exist !", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close(); return;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
