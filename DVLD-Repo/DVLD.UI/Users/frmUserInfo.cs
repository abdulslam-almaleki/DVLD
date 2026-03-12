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
    public partial class frmUserInfo : Form
    {
        int _UserId = -1;
        public frmUserInfo(int UserId)
        {
            InitializeComponent();
            _UserId = UserId;
        }

        private void frnUserDetails_Load(object sender, EventArgs e)
        {
            _LoadUserInfo(_UserId);
        }
        private void _LoadUserInfo(int UserId)
        {
            ctrlUserCard1.LoadUserInfo(UserId);
        }

        private void gunaCircleButton1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnClose_Click_1(object sender, EventArgs e)
        {
            this.Close();

        }
    }
}
