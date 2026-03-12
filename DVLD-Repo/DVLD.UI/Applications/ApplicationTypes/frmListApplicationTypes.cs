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
namespace DVLD_PROJECT.ApplicationTypes
{
    public partial class frmListApplicationTypes : Form
    {
        DataTable _AllApplicationTypes = null;
        public frmListApplicationTypes()
        {
            InitializeComponent();
        }

        private void frmApplicationTypes_Load(object sender, EventArgs e)
        {
            _AllApplicationTypes = clsApplicationType.GetAll();
            dgvAppTypes.DataSource = _AllApplicationTypes; 
            if(dgvAppTypes.Rows.Count > 0 )
            {
                dgvAppTypes.Columns[0].Width = 100;
                dgvAppTypes.Columns[0].HeaderText = "Application ID";

                dgvAppTypes.Columns[1].Width = 200;
                dgvAppTypes.Columns[1].HeaderText = "Application Type";

                dgvAppTypes.Columns[2].Width = 150;
                dgvAppTypes.Columns[2].HeaderText = "Application Fee";
            }
            lblRecordsCount.Text= dgvAppTypes.Rows.Count.ToString();    
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void editApplicationTypeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmEditApplicationType frm=new frmEditApplicationType((int)dgvAppTypes.CurrentRow.Cells[0].Value);

            frm.ShowDialog();
            frmApplicationTypes_Load(null, null);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
