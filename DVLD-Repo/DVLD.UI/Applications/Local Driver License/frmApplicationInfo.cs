using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_PROJECT.Applications.NewLocalDriverLicense
{
    public partial class frmApplicationInfo : Form
    {

        int _LDLAID = -1;
        public frmApplicationInfo(int LDLID)
        {
            InitializeComponent();
            _LDLAID = LDLID;
        }

        private void frmApplicationInfo_Load(object sender, EventArgs e)
        {
            if (_LDLAID == -1)
            {
                MessageBox.Show("This Application Not Exist!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
           ctrlApplicationInfo1.LoadLocalDriverLicenseInformationByLocalDrivingLicenseApplicationID(_LDLAID);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();

        }
    }
}
