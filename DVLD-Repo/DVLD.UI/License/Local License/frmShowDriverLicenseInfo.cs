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

namespace DVLD_PROJECT.License
{
    public partial class frmShowDriverLicenseInfo : Form
    {
        int _LicenseID = -1;
        public frmShowDriverLicenseInfo(int LicenseID)
        {
            InitializeComponent();
            _LicenseID = LicenseID;
        }
        private  void frmDriverLicenseInfo_Load(object sender, EventArgs e)
        {
            if (_LicenseID != -1)
            {
                clsLicense License = clsLicense.Find(_LicenseID);
                if (License == null)
                {
                    MessageBox.Show("Error: The License is not Exist !", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    this.Close();
                    return;
                }
                 ctrlDriverLicenseInfo1.LoadData(License.LicenseID);
            }
            else
            {
                MessageBox.Show("Error: The License is not Exist !", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close(); return;
            }
        }
        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();

        }
    }
}
