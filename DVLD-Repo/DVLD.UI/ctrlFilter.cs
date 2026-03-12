using System;

using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_PROJECT.People
{
    public partial class ctrlFilter : UserControl
    {
        public Type clsType { set; get; }
        public event EventHandler FilterChanged;
        public ctrlFilter()
        {
            InitializeComponent();
        }

        
        public void SetColumnsNames()
        {

            DataTable data = clsType.GetMethod("GetAll").Invoke(null, null) as DataTable;

            DataColumn[] columns = new DataColumn[data.Columns.Count + 1];
            columns[0] = new DataColumn("All");
            data.Columns.CopyTo(columns, 1);
            cbFilterBy.DataSource = columns;
            cbFilterBy.DisplayMember = "ColumnName";   
            cbFilterBy.ValueMember = "ColumnName";     
            cbFilterBy.SelectedIndex = 0;
        }

   

     
            bool DoesColumnContainText(DataRow row, string col, string word)
        {
            return row[col.ToString()].ToString().ToLower().Contains(word);
        }
        bool DoesAnyColumnContainText(DataRow row, string word)
        {
            foreach (object col in row.Table.Columns)
            {
                if (row[col.ToString()].ToString().ToLower().Contains(word))
                {
                    return true;
                }
            }
            return false;
        }

  



        private void btnSearch_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrEmpty(txtSearch.Text)) return;
            DataTable records = clsType.GetMethod("GetAll").Invoke(null, null) as DataTable;
            DataRow row = null;

            if (cbFilterBy.SelectedIndex is 0)
            {
                IEnumerable<DataRow> rows = records.Select().Where(record => DoesAnyColumnContainText(record, txtSearch.Text.ToLower()));
                if (rows.Count() != 0) row = rows.First();
            }
            else
            {
                IEnumerable<DataRow> rows = records.Select().Where(record => DoesColumnContainText(record,
                    cbFilterBy.SelectedValue.ToString(), txtSearch.Text.ToLower()));
                if (rows.Count() != 0) row = rows.First();

            }

            if (row != null)
            {
                FilterChanged?.Invoke((int)row[0], EventArgs.Empty);
            }
        }

        private void ctrlFilter_Load(object sender, EventArgs e)
        {
            if (clsType != null)
            {
                SetColumnsNames();
            }
        }

        private void btnAddNewPerson_Click(object sender, EventArgs e)
        {
           
        }

        private void gbFilter_Click(object sender, EventArgs e)
        {

        }

        private void backgroundWorker1_DoWork(object sender, DoWorkEventArgs e)
        {

        }

        private void backgroundWorker1_DoWork_1(object sender, DoWorkEventArgs e)
        {

        }
    }
}
