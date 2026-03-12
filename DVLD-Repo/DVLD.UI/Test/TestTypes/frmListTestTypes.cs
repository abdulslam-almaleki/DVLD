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
using DVLD_PROJECT.ApplicationTypes;
using DVLD_PROJECT.Test.TestTypes;
namespace DVLD_PROJECT.TestTypes
{
    public partial class frmListTestTypes : Form
    {
        DataTable _dtAllTestTypes = null;
        public frmListTestTypes()
        {
            InitializeComponent();
        }

        private void frmListTestTypes_Load(object sender, EventArgs e)
        {
            _dtAllTestTypes =clsTestType.GetAll();
            dgvTestTypes.DataSource = _dtAllTestTypes;
            lblRecordsCount.Text=dgvTestTypes.Rows.Count.ToString();
            if(dgvTestTypes.Rows.Count > 0 )
            {
                dgvTestTypes.Columns[0].Width = 50;
                dgvTestTypes.Columns[0].HeaderText = "ID";

                dgvTestTypes.Columns[1].Width = 100;
                dgvTestTypes.Columns[1].HeaderText = "Title";

                dgvTestTypes.Columns[2].Width = 500;
                dgvTestTypes.Columns[2].HeaderText = "Description";

                dgvTestTypes.Columns[3].Width = 100;
                dgvTestTypes.Columns[3].HeaderText = "Fees";


            }

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void editApplicationTypeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmEditTestType frm = new frmEditTestType((clsTestType.enTestType)(int)dgvTestTypes.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
            frmListTestTypes_Load(null, null);
        }

        private void btnClose_Click_1(object sender, EventArgs e)
        {

            this.Close();
        }
    }
}
