using DVLD.Business;
using DVLD_PROJECT.Global;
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

namespace DVLD_PROJECT.Applications.NewLocalDriverLicense
{
    public partial class frmAddEditNewLocalDriverLicenseApplicationcs : Form
    {
        enum enMode { Update = 1, AddNew = 2 };
        enMode _Mode = enMode.AddNew;
        enum enApplicationStatus { New = 1, Cancelled = 2, Completed = 3 };
        private clsApplication _Application;
        private clsLocalDrivingLicenseApplication _LDLA;
        private int _ApplicationID = -1;
        private int _LDLID = -1;
        private int _PersonSelectedID = -1;
        public frmAddEditNewLocalDriverLicenseApplicationcs()
        {
            InitializeComponent();
            _Mode = enMode.AddNew;
        }
        public frmAddEditNewLocalDriverLicenseApplicationcs(int LDLID)
        {
            InitializeComponent();
            _LDLID = LDLID;
            _Mode = enMode.Update;
        }
        private void frmNewLocalDriverLicenseApplicationcs_Load(object sender, EventArgs e)
        {
            _ReSetDefaultValues();
            if (_Mode == enMode.Update)
                _LoadInfo();
        }
        private void _LoadInfo()
        {


            _LDLA = clsLocalDrivingLicenseApplication.Find(_LDLID);
            _PersonSelectedID = _LDLA.ApplicantPersonID;
            if ( _LDLA == null )
            {
                MessageBox.Show("This Local Driver License Not Found !", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            ctrlPersonCardWithFilter1.LoadPersonInfo(_PersonSelectedID);
            ctrlPersonCardWithFilter1.FilterEnable = false;
            tcApplicationInfo.Enabled = true;
            btnSave.Enabled = true;
            cbLicenseClass.SelectedIndex =cbLicenseClass.FindString(_LDLA.LicenseClassInfo.ClassName) ;
            lblApplicationFees.Text=clsApplicationType.Find(_LDLA.ApplicationTypeID).ApplicationFees.ToString();
            lblApplicationDate.Text= _LDLA.ApplicationDate.ToString();
            lblDriverLicenseApplicationID.Text = _LDLID.ToString();
            lblCreatedBy.Text= _LDLA.CreatedByUserID.ToString();
        }
        private void _FillComboBoxWithLicenseClasses()
        {
            DataTable dt = clsLicenseClass.GetAll();
            foreach (DataRow dr in dt.Rows)
            {
                cbLicenseClass.Items.Add(dr["ClassName"].ToString());
            }

        }
        private void _ReSetDefaultValues()
        {
            _FillComboBoxWithLicenseClasses();

            if (_Mode == enMode.AddNew)
            {
                lblMode.Text = "Add New Local Driver License Application";
                this.Text = "Add New Local Driver License Application";

                ctrlPersonCardWithFilter1.EditLinkEnable= false;    
                cbLicenseClass.SelectedIndex = 2;
                ctrlPersonCardWithFilter1.FilterFocus();
                tcApplicationInfo.Enabled = false;
                btnSave.Enabled = false;
                _LDLA = new clsLocalDrivingLicenseApplication();
                _Application = new clsApplication();
                lblApplicationDate.Text = DateTime.Now.ToString();
                lblApplicationFees.Text = clsApplicationType.Find((int)clsApplication.enApplicationType.NewInternationalLicense).ApplicationFees.ToString();
                lblCreatedBy.Text = clsGlobal.CurrentUser.UserName;
            }
            else
            {
                lblMode.Text = "Update Local Driver License Application";
                this.Text = "Update Local Driver License Application";
                tcApplicationInfo.Enabled = true;
                btnSave.Enabled = true;
                ctrlPersonCardWithFilter1.FilterEnable = false;

            }




        }
        private void ctrlPersonCardWithFilter1_OnPersonSelect(int obj)
        {
            _PersonSelectedID = obj;
        }
        private void frmAddEditNewLocalDriverLicenseApplicationcs_Activated(object sender, EventArgs e)
        {
            ctrlPersonCardWithFilter1.FilterFocus();
        }
        private void btnClose_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }
        private void btnSave_Click_1(object sender, EventArgs e)
        {

        }
       
        private bool _IsAgeAllowed()
        {
            //I Have Bug Here When I Add from Local Applications then Bug Appears
            int AllowedAge = clsLicenseClass.FindByLicenseClassID(cbLicenseClass.SelectedIndex + 1).MinimumAllowedAge;
            int PersonAge = DateTime.Now.Year - clsPerson.Find(_PersonSelectedID).DateOfBirth.Year;
            return PersonAge >= AllowedAge;
        }

        private void btnNext_Click(object sender, EventArgs e)
        {

            if (ctrlPersonCardWithFilter1.SelectedPersonInfo == null)
            {
                MessageBox.Show("First Select Person !", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            tcNewLocalDLA.SelectedTab = tcNewLocalDLA.TabPages["tcApplicationInfo"];
            tcApplicationInfo.Enabled = true;
            btnSave.Enabled = true;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {

            //if (!_IsAgeAllowed())
            //{
            //    MessageBox.Show("This Person is Not Allowed Due To His Age ", "Error",
            //                MessageBoxButtons.OK, MessageBoxIcon.Error);
            //    return;
            //}
            int LicenseclassID = cbLicenseClass.SelectedIndex + 1;
            int ActiveApplicationID = clsLocalDrivingLicenseApplication.GetActiveApplicationIDForLicenseClass(_PersonSelectedID, clsApplication.enApplicationType.NewLocalDrivingLicenseService, LicenseclassID);


            if (ActiveApplicationID != -1)
            {
                MessageBox.Show("This Person Has Already An Active Application ", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _LDLA.ApplicationStatus = (int)enApplicationStatus.New;
            _LDLA.ApplicationDate = DateTime.Now;
            _LDLA.ApplicationTypeID = 1;
            _LDLA.LastStatusDate = DateTime.Now;
            _LDLA.CreatedByUserID = clsGlobal.CurrentUser.UserID;
            _LDLA.PaidFees = clsApplicationType.Find(1).ApplicationFees;
            _LDLA.ApplicantPersonID = ctrlPersonCardWithFilter1.PersonID;
            _LDLA.LicenseClassID = cbLicenseClass.SelectedIndex + 1;



            if (!_LDLA.Save())
            {
                MessageBox.Show("Failed To save Application ", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);

                return;
            }

            MessageBox.Show("Application Saved Successfuly", "Success",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
            lblDriverLicenseApplicationID.Text = _LDLA.LocalDrivingLicenseApplicationID.ToString();
            _Mode = enMode.Update;
            lblMode.Text = "Update Local Driver License Application";
            this.Close();
        }
    }
}