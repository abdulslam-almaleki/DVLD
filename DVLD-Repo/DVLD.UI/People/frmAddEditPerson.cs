using BusinessLayer;
using DVLD.Business;
using DVLD_PROJECT.Global;
using DVLD_PROJECT.Properties;
using Guna.UI.WinForms;
using System.ComponentModel;
using System.Data;
using System.Windows.Forms;
using System;
using System.IO;
using DVLD_PROJECT.People.Controls;

namespace DVLD_PROJECT.People
{
    public partial class frmAddEditPerson : Form
    {
        public delegate void SendDataBack(object Sender, int PersonID);
        public event SendDataBack DataBack;
        clsPerson _Person;
        int _PersonID = -1;
        enum enMode { Update = 0, AddNew = 1 };
        enMode _Mode = enMode.AddNew;
        public frmAddEditPerson(int PersonID)
        {
            InitializeComponent();
            _PersonID = PersonID;
            if (PersonID == -1)
                _Mode = enMode.AddNew;
            else
                _Mode = enMode.Update;
        }
        void _LoadCountries()
        {
            DataTable dt = clsCountry.GetAllCountries();
            cbCountry.Items.Clear();
            foreach (DataRow dr in dt.Rows)
            {
                cbCountry.Items.Add(dr["CountryName"].ToString());
            }

        }
        void SetCountry()
        {
            cbCountry.DataSource = clsCountry.GetAllCountries();
            cbCountry.DisplayMember = "CountryName";
            cbCountry.ValueMember = "CountryID";
        }
        void _ReSetDefaultValue()
        {
            _LoadCountries();
            llRemoveImage.Visible = (pbPersonImage.Image != null);
            dtpDateOfBirth.MaxDate = DateTime.Now.AddYears(-18);

            if (rbFemale.Checked) pbPersonImage.Image = Resources.woman;
            else pbPersonImage.Image = Resources.man;
            llRemoveImage.Visible = false;

            if (_Mode == enMode.AddNew)
            {
                _Person = new clsPerson();
                lblMode.Text = "Add New Person";
            }
            else lblMode.Text = "Update Person";

            txtFirstName.Text = "";
            txtSecondName.Text = "";
            txtThirdName.Text = "";
            txtLastName.Text = "";
            txtNationalNo.Text = "";
            txtPhone.Text = "";
            txtAddress.Text = "";
            txtEmail.Text = "";
            rbMale.Checked = true;
            cbCountry.SelectedIndex = cbCountry.FindString("Yemen");
        }
        void _LoadData()
        {


            _Person = clsPerson.Find(_PersonID);

            if (_Person == null)
            {
                MessageBox.Show("Person not found!","Error",MessageBoxButtons.OK,MessageBoxIcon.Error);
                this.Close();
                return;
            }
            lblID.Text = _PersonID.ToString();
            txtFirstName.Text = _Person.FirstName;
            txtSecondName.Text = _Person.SecondName;
            txtThirdName.Text = _Person.ThirdName;
            txtLastName.Text = _Person.LastName;
            txtNationalNo.Text = _Person.NationalNo;
            txtPhone.Text = _Person.Phone;
            txtAddress.Text = _Person.Address;
            txtEmail.Text = _Person.Email;

            if (_Person.Gendor == 0)
                rbFemale.Checked = true;
            else
                rbMale.Checked = true;

            dtpDateOfBirth.Value = _Person.DateOfBirth;

            cbCountry.SelectedIndex = cbCountry.FindString(_Person.CountryInfo.CountryName);
            try
            {
                if (_Person.ImagePath != "")
                {
                    pbPersonImage.ImageLocation = _Person.ImagePath;
                    pbPersonImage.Load();

                }
            }catch(Exception ex) { MessageBox.Show(ex.Message); }
            llRemoveImage.Visible = (_Person.ImagePath != "");

        }
        private void btnSave_Click(object sender, EventArgs e)
        {
           

        }
        private void frmAddEditPerson_Load(object sender, EventArgs e)
        {
            _ReSetDefaultValue();
            if (_Mode == enMode.Update)
                _LoadData();
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void llSetImage_LinkClicked_1(object sender, LinkLabelLinkClickedEventArgs e)
        {

            openFileDialog1.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.gif;*.bmp";
            openFileDialog1.FilterIndex = 1;
            openFileDialog1.RestoreDirectory = true;

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                string selectedFilePath = openFileDialog1.FileName;
                pbPersonImage.Load(selectedFilePath);
                llRemoveImage.Visible = true;
            }
        }
        private void ValidatingEmpty_txt(object sender, CancelEventArgs e)
        {

            GunaTextBox txt = (GunaTextBox)sender;
            if (string.IsNullOrEmpty(txt.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txt, "This field not valid!");
            }
            else
            {
                errorProvider1.SetError(txt, null);

            }
        }
        private void llRemoveImage_LinkClicked_1(object sender, LinkLabelLinkClickedEventArgs e)
        {
            pbPersonImage.ImageLocation = "";
            if (rbFemale.Checked)
                pbPersonImage.Image = Resources.woman;
            else
                pbPersonImage.Image = Resources.man;

            llRemoveImage.Visible = false;

        }
        private void btnClose_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }
        private void ClearAllErrors()
        {
            errorProvider1.SetError(txtFirstName, "");
            errorProvider1.SetError(txtLastName, "");
            errorProvider1.SetError(txtNationalNo, "");
            errorProvider1.SetError(txtEmail, "");
            errorProvider1.SetError(txtPhone, "");
        }
        private bool ValidateAllControls()
        {
            bool isValid = true;

            if (string.IsNullOrWhiteSpace(txtFirstName.Text))
            {
                errorProvider1.SetError(txtFirstName, "First name is required");
                isValid = false;
            }

            if (string.IsNullOrWhiteSpace(txtLastName.Text))
            {
                errorProvider1.SetError(txtLastName, "Last name is required");
                isValid = false;
            }

            if (string.IsNullOrWhiteSpace(txtNationalNo.Text))
            {
                errorProvider1.SetError(txtNationalNo, "National number is required");
                isValid = false;
            }

            return isValid;
        }
        private void txtEmail_Validating(object sender, CancelEventArgs e)
        {
            if (!clsValidate.ValidateEmail(txtEmail.Text) || string.IsNullOrEmpty(txtEmail.Text.Trim())) { e.Cancel = true; errorProvider1.SetError(txtEmail, "Enter Valid Email!"); return; }
            errorProvider1.SetError(txtEmail, null);
        }
        private void rbFemale_CheckedChanged(object sender, EventArgs e)
        {
            if (pbPersonImage.ImageLocation == null)
                pbPersonImage.Image = Resources.woman;
        }
        private void rbMale_CheckedChanged(object sender, EventArgs e)
        {
            if (pbPersonImage.ImageLocation == null)
                pbPersonImage.Image = Resources.man;

        }
        private bool _HandlePersonImage()
        {


            if (_Person.ImagePath != pbPersonImage.ImageLocation)
            {
                if (_Person.ImagePath != "")
                {


                    try
                    {
                        File.Delete(_Person.ImagePath);
                    }
                    catch (IOException)
                    {

                    }
                }

                if (pbPersonImage.ImageLocation != null)
                {
                    string SourceImageFile = pbPersonImage.ImageLocation.ToString();

                    if (util.CopyImageToProjectFolderImages(ref SourceImageFile))
                    {
                        pbPersonImage.ImageLocation = SourceImageFile;
                        return true;
                    }
                    else
                    {
                        MessageBox.Show("Error Copying Image File", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return false;
                    }
                }

            }
            return true;
        }

        private void txtNationalNo_Validating(object sender, CancelEventArgs e)
        {
            if (clsPerson.IsPersonExist(txtNationalNo.Text)&&_Person.NationalNo!=txtNationalNo.Text.Trim())
            {
                e.Cancel = true;
                errorProvider1.SetError(txtNationalNo, "This Natipnal Number Is Already exists");
            }

            else { e.Cancel = false; errorProvider1.SetError(txtNationalNo, null); }
            
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSave_Click_1(object sender, EventArgs e)
        {
            ClearAllErrors();

            if (!this.ValidateChildren())
            {
                MessageBox.Show("Please fix the validation errors before saving.","Warning",MessageBoxButtons.OK,MessageBoxIcon.Warning);
                return;
            }
            if (!_HandlePersonImage())
                return;
            int CountryID = clsCountry.Find(cbCountry.Text).ID;
            string nationalNo = txtNationalNo.Text.Trim();
            _Person.PersonID = _PersonID;

            _Person.NationalNo = nationalNo;
            _Person.FirstName = txtFirstName.Text.Trim();
            _Person.SecondName = txtSecondName.Text.Trim();
            _Person.ThirdName = txtThirdName.Text.Trim();
            _Person.LastName = txtLastName.Text.Trim();
            _Person.Phone = txtPhone.Text.Trim();
            _Person.Email = txtEmail.Text.Trim();
            _Person.Address = txtAddress.Text.Trim();

            if (!string.IsNullOrEmpty(pbPersonImage.ImageLocation))
            {
                _Person.ImagePath = pbPersonImage.ImageLocation;

            }
            else
            {
                _Person.ImagePath = "";
            }
            _Person.DateOfBirth = dtpDateOfBirth.Value;
            _Person.CountryID = CountryID;
            _Person.Gendor = rbFemale.Checked ? 0 : 1;


            if (_Person.Save())
            {
                lblID.Text = _Person.PersonID.ToString();
                lblMode.Text = "Update Person";
                _Mode = enMode.Update;

                MessageBox.Show("Person saved successfully!","Success",MessageBoxButtons.OK,MessageBoxIcon.Asterisk);
                DataBack?.Invoke(this, _Person.PersonID);
                this.Close();
            }
            else
            {
                MessageBox.Show("Error: Failed to Save Person","Error",MessageBoxButtons.OK,MessageBoxIcon.Error);
            }
        }
    }
}