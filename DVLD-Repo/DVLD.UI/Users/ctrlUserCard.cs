using DVLD.Business;
using DVLD_PROJECT.People.Controls;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_PROJECT.UserControls
{
    public partial class ctrlUserCard : UserControl
    {
        private clsUser _User = null;
        private int _UserID = -1;
        public int UserID { get { return _UserID; } }
        public ctrlUserCard()
        {
            InitializeComponent();
        }



        public void LoadUserInfo(int UserID)
        {
            _UserID = UserID;
            _User = clsUser.Find(UserID);
            if (_User == null)
            {
                _ResetValues();
                MessageBox.Show("No User With This ID =" + UserID.ToString() + " !");
                return;
            }
            _FillUserOnfo();

        }
        private void _FillUserOnfo()
        {

            ctrlPersonCard1.LoadPersonInfo(_User.PersonID);
            lblActive.Text = _User.IsActive ? "Yes" : "Nope";
            lblId.Text = _UserID.ToString();
            lblUserName.Text = _User.UserName;
        }
        private void _ResetValues()
        {
            ctrlPersonCard1.ResetPersonInfo();
            lblActive.Text = _User.IsActive ? "Yes" : "Nope";
            lblId.Text = _UserID.ToString();
            lblUserName.Text = _User.UserName;

        }
        private void ctrlUserCard_Load(object sender, EventArgs e)
        {
            lblActive.Text = "";
            lblId.Text = "";
            lblUserName.Text = "";
        }
    }
}
