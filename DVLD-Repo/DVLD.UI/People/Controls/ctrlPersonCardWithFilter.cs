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

namespace DVLD_PROJECT.People.Controls
{
    public partial class ctrlPersonCardWithFilter : UserControl
    {
        public event Action<int> OnPersonSelect;
        protected virtual void SelectPerson(int PersonID)
        {
            Action<int> handler = OnPersonSelect;
            if (handler != null)
                handler(PersonID);
        }
        public ctrlPersonCardWithFilter()
        {
            InitializeComponent();
        }
        private int _PersonID = -1;
        private bool _ShowAddNew = true;
        private bool _FilterEnable = true;
        private bool _EditLinkEnable = true;
        public int PersonID { get { return ctrlPersonCard1.PersonID; } }
        public bool ShowAddNew
        {

            get { return _ShowAddNew; }
            set { _ShowAddNew = value; btnAddNew.Visible = _ShowAddNew; }

        }
        public bool FilterEnable
        {

            get { return _FilterEnable; }
            set { _FilterEnable = value; gbFilter.Enabled = _FilterEnable; }

        }
        public bool EditLinkEnable
        {

            get { return ctrlPersonCard1.EditPersonLinkEnable; }
            set { _EditLinkEnable = value; ctrlPersonCard1.EditPersonLinkEnable= _EditLinkEnable; }

        }
        public void FilterFocus()
        {
            txtFilter.Focus();
        }

        public clsPerson SelectedPersonInfo
        {
            get { return ctrlPersonCard1.SelectedPersonInfo; }
        }

        public void LoadPersonInfo(int PersonID)
        {
            cbFilter.SelectedIndex = 1;
            txtFilter.Text = PersonID.ToString();
            FindNow();
        }
        private void FindNow()
        {
            switch (cbFilter.Text)
            {
                case "Person ID":
                    ctrlPersonCard1.LoadPersonInfo(int.Parse(txtFilter.Text));
                    break;

                case "National No.":
                    ctrlPersonCard1.LoadPersonInfo(txtFilter.Text.Trim());
                    break;
                default: break;
            }
            if (SelectedPersonInfo != null && FilterEnable&& OnPersonSelect!=null) 
                  OnPersonSelect(ctrlPersonCard1.PersonID);

        }


        private void ctrlPersonCardWithFilter_Load(object sender, EventArgs e)
        {
            cbFilter.SelectedIndex = 0;
            txtFilter.Focus();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            {
                MessageBox.Show("Some fileds are not valide!, put the mouse over the red icon(s) to see the error", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;

            }

            FindNow();
        }

        private void txtFilter_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtFilter.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtFilter, "This field is required!");
            }
            else
            {
                errorProvider1.SetError(txtFilter, null);
            }
        }

        private void btnAddNew_Click(object sender, EventArgs e)
        {
            frmAddEditPerson frm1 = new frmAddEditPerson(-1);
            frm1.DataBack += DataBackEvent;
            frm1.ShowDialog();
        }
        private void DataBackEvent(object sender, int PersonID)
        {

            cbFilter.SelectedIndex = 1;
            txtFilter.Text = PersonID.ToString();
            ctrlPersonCard1.LoadPersonInfo(PersonID);
        }

        private void txtFilter_KeyPress(object sender, KeyPressEventArgs e)
        {

            if (e.KeyChar == (char)13)
            {

                btnSearch.PerformClick();
            }

            if (cbFilter.Text == "Person ID")
                e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);

        }
    }
}
