using DVLD.Business;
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
using System.IO;
namespace DVLD_PROJECT.Applications.International_License
{
    public partial class ctrlInternationalLicenseInfo : UserControl
    {
        public ctrlInternationalLicenseInfo()
        {
            InitializeComponent();
        }

        private int _InternationalLicenseID = -1;
        private clsInternationalLicense _InternationalLicense;

        public int InternationalLicenseID => _InternationalLicenseID;
        public clsInternationalLicense SelectedLicenseInfo => _InternationalLicense;

        public async Task LoadDataAsync(int LicenseID)
        {
            _InternationalLicenseID = LicenseID;

            _InternationalLicense = await Task.Run(() =>
                clsInternationalLicense.Find(_InternationalLicenseID)
            );

            if (_InternationalLicense == null)
            {
                MessageBox.Show(
                    $"International License Not Found : {LicenseID}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }

            FillUI();
        }

        private void FillUI()
        {
            lblDriverID.Text = _InternationalLicense.DriverID.ToString();
            lblExpirDate.Text = _InternationalLicense.ExpirationDate.ToString();
            lblIsActive.Text = _InternationalLicense.IsActive ? "Yes" : "No";
            lblIssueDate.Text = _InternationalLicense.IssueDate.ToString();
            lblLicenseID.Text = _InternationalLicense.IssuedUsingLocalLicenseID.ToString();


            lblApplicationID.Text = _InternationalLicense.ApplicationID.ToString();
            lblInternationalID.Text = _InternationalLicense.InternationalLicenseID.ToString();

            lblNationalNo.Text =
                _InternationalLicense.DriverInfo.PersonInfo.NationalNo;

            lblDateOfBirth.Text =
                _InternationalLicense.DriverInfo.PersonInfo.DateOfBirth.ToString();

            lblGendor.Text =
                _InternationalLicense.DriverInfo.PersonInfo.Gendor == 1
                ? "Male"
                : "Female";

            lblName.Text =
                _InternationalLicense.DriverInfo.PersonInfo.FullName;

            LoadPersonImageAsync();
        }


        private async void LoadPersonImageAsync()
        {
            pbImage.Image =
                _InternationalLicense.DriverInfo.PersonInfo.Gendor != 1
                ? Resources.woman
                : Resources.man;

            string path = _InternationalLicense.DriverInfo.PersonInfo.ImagePath;

            if (string.IsNullOrEmpty(path))
                return;

            if (!File.Exists(path))
                return;

            Image img = await Task.Run(() =>
                Image.FromFile(path));

            pbImage.Image = img;
        }

        private void gbDriverLicenseInfo_Click(object sender, EventArgs e)
        {

        }
    }
}
