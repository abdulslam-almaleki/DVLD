using DVLD.Business;
using DVLD_PROJECT.Global;
using DVLD_PROJECT.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static DVLD.Business.clsTestType;

namespace DVLD_PROJECT.Test.Controls
{
    public partial class ctrlSchedulTest : UserControl
    {
        public ctrlSchedulTest()
        {
            InitializeComponent();
        }

        enum enMode { AddNew = 1, Update = 2 };
        enMode _Mode = enMode.AddNew;

        enum enCreationMode { FirstTime = 1, RetakeTest = 2 };
        enCreationMode _CreationMode = enCreationMode.FirstTime;

        int _LocalDrivingLicenseID = -1;
        clsLocalDrivingLicenseApplication _LocalDrivingLicenseApplication;

        int _AppointmentID = -1;
        clsTestAppointment _TestAppointment;

        private clsTestType.enTestType _TestTypeID;

        public clsTestType.enTestType TestTypeID
        {
            get
            {
                return _TestTypeID;
            }
            set
            {
                _TestTypeID = value;

                switch (_TestTypeID)
                {
                    case clsTestType.enTestType.VisionTest:
                        gbTestType.Text = "Vision Test";
                        pbTestTypeImage.Image = Resources.VissionTest;
                        break;

                    case clsTestType.enTestType.WrittenTest:
                        gbTestType.Text = "Written Test";
                        pbTestTypeImage.Image = Resources.PaperTest;
                        break;

                    case clsTestType.enTestType.StreetTest:
                        gbTestType.Text = "Street Test";
                        pbTestTypeImage.Image = Resources.StreetTest;
                        break;
                }
            }
        }
        public void LoadData(int LocalDrivingLicenseID, int AppointmentID = -1)
        {
            _LocalDrivingLicenseID = LocalDrivingLicenseID;
            _AppointmentID = AppointmentID;

            _LocalDrivingLicenseApplication = clsLocalDrivingLicenseApplication.Find(_LocalDrivingLicenseID);

            if (_LocalDrivingLicenseApplication == null)
            {
                btnSave.Enabled = false;
                gbRetake.Enabled = false;
                MessageBox.Show("This Local Driving License is Not Found!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (_LocalDrivingLicenseApplication.DoesAttendedTest(TestTypeID))
                _CreationMode = enCreationMode.RetakeTest;
            else
                _CreationMode = enCreationMode.FirstTime;


            decimal TestFees = clsTestType.Find((int)TestTypeID).TestFees;

            if (_CreationMode == enCreationMode.RetakeTest)
            {
                gbRetake.Enabled = true;
                decimal ReTakeFees = clsApplicationType.Find(_LocalDrivingLicenseApplication.ApplicationTypeID).ApplicationFees;
                lblRetakeAppFees.Text = ReTakeFees.ToString();
                lblTotalFees.Text = (ReTakeFees + TestFees).ToString();
                lblTitle.Text = "Schedule Retake Test";
            }
            else
            {
                gbRetake.Enabled = false;
                lblTitle.Text = "Schedule Test";

            }

            lblLDLAID.Text = _LocalDrivingLicenseID.ToString();
            lblName.Text = _LocalDrivingLicenseApplication.PersonFullName;
            lblLocenseClass.Text = _LocalDrivingLicenseApplication.LicenseClassInfo.ClassName;
            lblVisionTestFees.Text = TestFees.ToString();
            lblTrail.Text = _LocalDrivingLicenseApplication.TotalTrialsPerTest(TestTypeID).ToString();

            if (_AppointmentID != -1)
                _Mode = enMode.Update;
            else
                _Mode = enMode.AddNew;

            if (_Mode == enMode.AddNew)
            {
                _TestAppointment = new clsTestAppointment();
                dtpDate.MinDate = DateTime.Now;

            }
            else
            {
                if (!_LoadData())
                    return;
            }

            if (!_HandleActiveTestAppointmentConstraint())
                return;
            if (!_HandleTestAppointmentLockedConstraint())
                return;
            if (!_HandlePreviousTestAppointmentConstraint())
                return;

        }
        private bool _LoadData()
        {
            _TestAppointment = clsTestAppointment.Find(_AppointmentID);
            if (_TestAppointment == null)
            {
                btnSave.Enabled = false;
                gbRetake.Enabled = false;
                MessageBox.Show("Error : This Appointment is Not Found!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;

            }

            lblVisionTestFees.Text = _TestAppointment.PaidFees.ToString();

            if (DateTime.Compare(DateTime.Now, _TestAppointment.AppointmentDate) < 0)
                dtpDate.MinDate = DateTime.Now;
            else
                dtpDate.MinDate = _TestAppointment.AppointmentDate;


            dtpDate.Value = _TestAppointment.AppointmentDate;

            if (_TestAppointment.RetakeTestApplicationID == -1)
            {
                gbRetake.Enabled = false;

            }
            else
            {
                lblRetakeTestID.Text = _TestAppointment.RetakeTestApplicationID.ToString();
                gbRetake.Enabled = true;
                lblRetakeAppFees.Text = clsApplicationType.Find(_LocalDrivingLicenseApplication.ApplicationTypeID).ApplicationFees.ToString();
                lblTotalFees.Text = _TestAppointment.RetakeTestAppInfo.PaidFees.ToString();
                lblTitle.Text = "Schedule Retake Test";
            }
            return true;
        }
        private bool _HandleActiveTestAppointmentConstraint()
        {
            if (_Mode == enMode.AddNew && clsLocalDrivingLicenseApplication.IsThereActiveScheduledTest(_LocalDrivingLicenseID, (int)TestTypeID))
            {
                lblWariningMessage.Text = "Erroe : He Has An Active Appointment!";
                btnSave.Enabled = false;
                dtpDate.Enabled = false;
                return false;
            }
            lblWariningMessage.Visible = false;
            return true;
        }
        private bool _HandleTestAppointmentLockedConstraint()
        {
            if (_TestAppointment.IsLocked)
            {
                lblWariningMessage.Text = "Erroe : This Appointment Is Locked!";
                btnSave.Enabled = false;
                dtpDate.Enabled = false;
                return false;
            }

            lblWariningMessage.Visible = false;
            return true;
        }
        private bool _HandlePreviousTestAppointmentConstraint()
        {
            switch (TestTypeID)
            {
                case clsTestType.enTestType.VisionTest:

                    lblWariningMessage.Visible = false;
                    return true;


                case clsTestType.enTestType.WrittenTest:

                    if (!_LocalDrivingLicenseApplication.DosePassedTestType(clsTestType.enTestType.VisionTest))
                    {
                        lblWariningMessage.Text = "Cannot sechedule this test he must pass vission test";
                        lblWariningMessage.Visible = true;
                        btnSave.Enabled = false;
                        return false;
                    }
                    else
                    {
                        lblWariningMessage.Visible = false;
                        btnSave.Enabled = true;
                      
                    }
                    return true;
                case clsTestType.enTestType.StreetTest:

                    if (!_LocalDrivingLicenseApplication.DosePassedTestType(clsTestType.enTestType.WrittenTest))
                    {
                        lblWariningMessage.Text = "Cannot sechedule this test he must pass Written test";
                        lblWariningMessage.Visible = true;
                        btnSave.Enabled = false;
                        return false;
                    }
                    else
                    {
                        lblWariningMessage.Visible = false;
                        btnSave.Enabled = true;
                    }
                    return true;

            }

            return true;
        }
        private void ctrlSchedulTest_Load(object sender, EventArgs e)
        {

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
        }
        private bool _HandelRetakeTest()
        {
            if(_Mode==enMode.AddNew&& _CreationMode == enCreationMode.RetakeTest)
            {
                clsApplication App=new clsApplication();

                App.ApplicantPersonID = _LocalDrivingLicenseApplication.ApplicantPersonID;
                App.ApplicationStatus = (int)clsApplication.enApplicationStatus.New;
                App.ApplicationDate = dtpDate.Value;
                App.ApplicationTypeID =(int) clsApplication.enApplicationType.RetakeTest;
                App.CreatedByUserID = clsGlobal.CurrentUser.UserID;
                App.LastStatusDate = dtpDate.Value;
                App.PaidFees= clsApplicationType.Find((int)clsApplication.enApplicationType.RetakeTest).ApplicationFees;
                if (!App.Save())
                {
                    _TestAppointment.RetakeTestApplicationID = -1;
                    MessageBox.Show("Creation Application Failed !", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
                gbRetake.Enabled = true;
                _TestAppointment.RetakeTestApplicationID=App.ApplicationID;
            }
            return true;
        }

        private void btnSave_Click_1(object sender, EventArgs e)
        {

            if (!_HandelRetakeTest())
                return;

            _TestAppointment.AppointmentDate = dtpDate.Value;
            _TestAppointment.PaidFees = float.Parse(lblVisionTestFees.Text);
            _TestAppointment.CreatedByUserID = clsGlobal.CurrentUser.UserID;

            _TestAppointment.LocalDrivingLicenseApplicationID = _LocalDrivingLicenseID;
            _TestAppointment.TestTypeID = TestTypeID;
            if (_TestAppointment.Save())
            {
                MessageBox.Show("This Appointment Has Been Saved Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                return;

            }
            MessageBox.Show("This Appointment Has Not Been Saved !", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }
    }
}
