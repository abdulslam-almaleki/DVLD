namespace DVLD_PROJECT.Applications.NewLocalDriverLicense
{
    partial class frmAddEditNewLocalDriverLicenseApplicationcs
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmAddEditNewLocalDriverLicenseApplicationcs));
            this.tcNewLocalDLA = new System.Windows.Forms.TabControl();
            this.tcPersonalInfo = new System.Windows.Forms.TabPage();
            this.btnNext = new System.Windows.Forms.Button();
            this.tcApplicationInfo = new System.Windows.Forms.TabPage();
            this.pictureBox5 = new System.Windows.Forms.PictureBox();
            this.pictureBox4 = new System.Windows.Forms.PictureBox();
            this.pictureBox3 = new System.Windows.Forms.PictureBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.cbLicenseClass = new Guna.UI.WinForms.GunaComboBox();
            this.gunaLabel5 = new Guna.UI.WinForms.GunaLabel();
            this.gunaLabel4 = new Guna.UI.WinForms.GunaLabel();
            this.gunaLabel2 = new Guna.UI.WinForms.GunaLabel();
            this.gunaLabel6 = new Guna.UI.WinForms.GunaLabel();
            this.lblCreatedBy = new Guna.UI.WinForms.GunaLabel();
            this.lblApplicationFees = new Guna.UI.WinForms.GunaLabel();
            this.lblApplicationDate = new Guna.UI.WinForms.GunaLabel();
            this.lblDriverLicenseApplicationID = new Guna.UI.WinForms.GunaLabel();
            this.gunaLabel7 = new Guna.UI.WinForms.GunaLabel();
            this.lblMode = new System.Windows.Forms.Label();
            this.button2 = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.ctrlPersonCardWithFilter1 = new DVLD_PROJECT.People.Controls.ctrlPersonCardWithFilter();
            this.tcNewLocalDLA.SuspendLayout();
            this.tcPersonalInfo.SuspendLayout();
            this.tcApplicationInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // tcNewLocalDLA
            // 
            this.tcNewLocalDLA.Controls.Add(this.tcPersonalInfo);
            this.tcNewLocalDLA.Controls.Add(this.tcApplicationInfo);
            this.tcNewLocalDLA.Font = new System.Drawing.Font("Tahoma", 14F);
            this.tcNewLocalDLA.Location = new System.Drawing.Point(7, 76);
            this.tcNewLocalDLA.Name = "tcNewLocalDLA";
            this.tcNewLocalDLA.SelectedIndex = 0;
            this.tcNewLocalDLA.Size = new System.Drawing.Size(1070, 666);
            this.tcNewLocalDLA.TabIndex = 59;
            // 
            // tcPersonalInfo
            // 
            this.tcPersonalInfo.Controls.Add(this.ctrlPersonCardWithFilter1);
            this.tcPersonalInfo.Controls.Add(this.btnNext);
            this.tcPersonalInfo.Location = new System.Drawing.Point(4, 37);
            this.tcPersonalInfo.Name = "tcPersonalInfo";
            this.tcPersonalInfo.Padding = new System.Windows.Forms.Padding(3);
            this.tcPersonalInfo.Size = new System.Drawing.Size(1062, 625);
            this.tcPersonalInfo.TabIndex = 0;
            this.tcPersonalInfo.Text = "Personal Info";
            this.tcPersonalInfo.UseVisualStyleBackColor = true;
            // 
            // btnNext
            // 
            this.btnNext.BackColor = System.Drawing.Color.SteelBlue;
            this.btnNext.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold);
            this.btnNext.ForeColor = System.Drawing.Color.White;
            this.btnNext.Location = new System.Drawing.Point(895, 554);
            this.btnNext.Name = "btnNext";
            this.btnNext.Size = new System.Drawing.Size(100, 49);
            this.btnNext.TabIndex = 124;
            this.btnNext.Text = "Next";
            this.btnNext.UseVisualStyleBackColor = false;
            this.btnNext.Click += new System.EventHandler(this.btnNext_Click);
            // 
            // tcApplicationInfo
            // 
            this.tcApplicationInfo.BackColor = System.Drawing.Color.White;
            this.tcApplicationInfo.Controls.Add(this.pictureBox5);
            this.tcApplicationInfo.Controls.Add(this.pictureBox4);
            this.tcApplicationInfo.Controls.Add(this.pictureBox3);
            this.tcApplicationInfo.Controls.Add(this.pictureBox2);
            this.tcApplicationInfo.Controls.Add(this.pictureBox1);
            this.tcApplicationInfo.Controls.Add(this.cbLicenseClass);
            this.tcApplicationInfo.Controls.Add(this.gunaLabel5);
            this.tcApplicationInfo.Controls.Add(this.gunaLabel4);
            this.tcApplicationInfo.Controls.Add(this.gunaLabel2);
            this.tcApplicationInfo.Controls.Add(this.gunaLabel6);
            this.tcApplicationInfo.Controls.Add(this.lblCreatedBy);
            this.tcApplicationInfo.Controls.Add(this.lblApplicationFees);
            this.tcApplicationInfo.Controls.Add(this.lblApplicationDate);
            this.tcApplicationInfo.Controls.Add(this.lblDriverLicenseApplicationID);
            this.tcApplicationInfo.Controls.Add(this.gunaLabel7);
            this.tcApplicationInfo.Font = new System.Drawing.Font("Tahoma", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tcApplicationInfo.ForeColor = System.Drawing.Color.Black;
            this.tcApplicationInfo.Location = new System.Drawing.Point(4, 37);
            this.tcApplicationInfo.Name = "tcApplicationInfo";
            this.tcApplicationInfo.Padding = new System.Windows.Forms.Padding(3);
            this.tcApplicationInfo.Size = new System.Drawing.Size(1062, 625);
            this.tcApplicationInfo.TabIndex = 1;
            this.tcApplicationInfo.Text = "Application Info";
            // 
            // pictureBox5
            // 
            this.pictureBox5.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox5.Image")));
            this.pictureBox5.Location = new System.Drawing.Point(313, 344);
            this.pictureBox5.Name = "pictureBox5";
            this.pictureBox5.Size = new System.Drawing.Size(65, 27);
            this.pictureBox5.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox5.TabIndex = 2;
            this.pictureBox5.TabStop = false;
            // 
            // pictureBox4
            // 
            this.pictureBox4.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox4.Image")));
            this.pictureBox4.Location = new System.Drawing.Point(313, 280);
            this.pictureBox4.Name = "pictureBox4";
            this.pictureBox4.Size = new System.Drawing.Size(65, 27);
            this.pictureBox4.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox4.TabIndex = 2;
            this.pictureBox4.TabStop = false;
            // 
            // pictureBox3
            // 
            this.pictureBox3.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox3.Image")));
            this.pictureBox3.Location = new System.Drawing.Point(313, 216);
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.Size = new System.Drawing.Size(65, 27);
            this.pictureBox3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox3.TabIndex = 2;
            this.pictureBox3.TabStop = false;
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox2.Image")));
            this.pictureBox2.Location = new System.Drawing.Point(313, 152);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(65, 27);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox2.TabIndex = 2;
            this.pictureBox2.TabStop = false;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(313, 88);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(65, 27);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 2;
            this.pictureBox1.TabStop = false;
            // 
            // cbLicenseClass
            // 
            this.cbLicenseClass.BackColor = System.Drawing.Color.Transparent;
            this.cbLicenseClass.BaseColor = System.Drawing.Color.White;
            this.cbLicenseClass.BorderColor = System.Drawing.Color.Silver;
            this.cbLicenseClass.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cbLicenseClass.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbLicenseClass.FocusedColor = System.Drawing.Color.Empty;
            this.cbLicenseClass.Font = new System.Drawing.Font("Tahoma", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbLicenseClass.ForeColor = System.Drawing.Color.SteelBlue;
            this.cbLicenseClass.FormattingEnabled = true;
            this.cbLicenseClass.Location = new System.Drawing.Point(423, 212);
            this.cbLicenseClass.Name = "cbLicenseClass";
            this.cbLicenseClass.OnHoverItemBaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.cbLicenseClass.OnHoverItemForeColor = System.Drawing.Color.White;
            this.cbLicenseClass.Radius = 10;
            this.cbLicenseClass.Size = new System.Drawing.Size(429, 41);
            this.cbLicenseClass.TabIndex = 1;
            // 
            // gunaLabel5
            // 
            this.gunaLabel5.AutoSize = true;
            this.gunaLabel5.Font = new System.Drawing.Font("Tahoma", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gunaLabel5.ForeColor = System.Drawing.Color.SteelBlue;
            this.gunaLabel5.Location = new System.Drawing.Point(61, 343);
            this.gunaLabel5.Name = "gunaLabel5";
            this.gunaLabel5.Size = new System.Drawing.Size(180, 34);
            this.gunaLabel5.TabIndex = 0;
            this.gunaLabel5.Text = "Created By:";
            // 
            // gunaLabel4
            // 
            this.gunaLabel4.AutoSize = true;
            this.gunaLabel4.Font = new System.Drawing.Font("Tahoma", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gunaLabel4.ForeColor = System.Drawing.Color.SteelBlue;
            this.gunaLabel4.Location = new System.Drawing.Point(61, 279);
            this.gunaLabel4.Name = "gunaLabel4";
            this.gunaLabel4.Size = new System.Drawing.Size(237, 34);
            this.gunaLabel4.TabIndex = 0;
            this.gunaLabel4.Text = "Aplication Fees:";
            // 
            // gunaLabel2
            // 
            this.gunaLabel2.AutoSize = true;
            this.gunaLabel2.Font = new System.Drawing.Font("Tahoma", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gunaLabel2.ForeColor = System.Drawing.Color.SteelBlue;
            this.gunaLabel2.Location = new System.Drawing.Point(61, 215);
            this.gunaLabel2.Name = "gunaLabel2";
            this.gunaLabel2.Size = new System.Drawing.Size(210, 34);
            this.gunaLabel2.TabIndex = 0;
            this.gunaLabel2.Text = "License Class:";
            // 
            // gunaLabel6
            // 
            this.gunaLabel6.AutoSize = true;
            this.gunaLabel6.Font = new System.Drawing.Font("Tahoma", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gunaLabel6.ForeColor = System.Drawing.Color.SteelBlue;
            this.gunaLabel6.Location = new System.Drawing.Point(61, 151);
            this.gunaLabel6.Name = "gunaLabel6";
            this.gunaLabel6.Size = new System.Drawing.Size(258, 34);
            this.gunaLabel6.TabIndex = 0;
            this.gunaLabel6.Text = "Application Date:";
            // 
            // lblCreatedBy
            // 
            this.lblCreatedBy.AutoSize = true;
            this.lblCreatedBy.Font = new System.Drawing.Font("Tahoma", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCreatedBy.ForeColor = System.Drawing.Color.Red;
            this.lblCreatedBy.Location = new System.Drawing.Point(423, 343);
            this.lblCreatedBy.Name = "lblCreatedBy";
            this.lblCreatedBy.Size = new System.Drawing.Size(89, 34);
            this.lblCreatedBy.TabIndex = 0;
            this.lblCreatedBy.Text = "[????]";
            // 
            // lblApplicationFees
            // 
            this.lblApplicationFees.AutoSize = true;
            this.lblApplicationFees.Font = new System.Drawing.Font("Tahoma", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblApplicationFees.ForeColor = System.Drawing.Color.SteelBlue;
            this.lblApplicationFees.Location = new System.Drawing.Point(423, 279);
            this.lblApplicationFees.Name = "lblApplicationFees";
            this.lblApplicationFees.Size = new System.Drawing.Size(89, 34);
            this.lblApplicationFees.TabIndex = 0;
            this.lblApplicationFees.Text = "[????]";
            // 
            // lblApplicationDate
            // 
            this.lblApplicationDate.AutoSize = true;
            this.lblApplicationDate.Font = new System.Drawing.Font("Tahoma", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblApplicationDate.ForeColor = System.Drawing.Color.SteelBlue;
            this.lblApplicationDate.Location = new System.Drawing.Point(423, 151);
            this.lblApplicationDate.Name = "lblApplicationDate";
            this.lblApplicationDate.Size = new System.Drawing.Size(89, 34);
            this.lblApplicationDate.TabIndex = 0;
            this.lblApplicationDate.Text = "[????]";
            // 
            // lblDriverLicenseApplicationID
            // 
            this.lblDriverLicenseApplicationID.AutoSize = true;
            this.lblDriverLicenseApplicationID.Font = new System.Drawing.Font("Tahoma", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDriverLicenseApplicationID.ForeColor = System.Drawing.Color.SteelBlue;
            this.lblDriverLicenseApplicationID.Location = new System.Drawing.Point(423, 87);
            this.lblDriverLicenseApplicationID.Name = "lblDriverLicenseApplicationID";
            this.lblDriverLicenseApplicationID.Size = new System.Drawing.Size(89, 34);
            this.lblDriverLicenseApplicationID.TabIndex = 0;
            this.lblDriverLicenseApplicationID.Text = "[????]";
            // 
            // gunaLabel7
            // 
            this.gunaLabel7.AutoSize = true;
            this.gunaLabel7.Font = new System.Drawing.Font("Tahoma", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gunaLabel7.ForeColor = System.Drawing.Color.SteelBlue;
            this.gunaLabel7.Location = new System.Drawing.Point(61, 87);
            this.gunaLabel7.Name = "gunaLabel7";
            this.gunaLabel7.Size = new System.Drawing.Size(270, 34);
            this.gunaLabel7.TabIndex = 0;
            this.gunaLabel7.Text = "D.L Aplication ID :";
            // 
            // lblMode
            // 
            this.lblMode.AutoSize = true;
            this.lblMode.Font = new System.Drawing.Font("Tahoma", 22.2F, System.Drawing.FontStyle.Bold);
            this.lblMode.ForeColor = System.Drawing.Color.SteelBlue;
            this.lblMode.Location = new System.Drawing.Point(208, 19);
            this.lblMode.Name = "lblMode";
            this.lblMode.Size = new System.Drawing.Size(717, 45);
            this.lblMode.TabIndex = 58;
            this.lblMode.Text = " New Local Driver License Application";
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.SteelBlue;
            this.button2.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold);
            this.button2.ForeColor = System.Drawing.Color.White;
            this.button2.Location = new System.Drawing.Point(495, 762);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(100, 49);
            this.button2.TabIndex = 124;
            this.button2.Text = "Close";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.SteelBlue;
            this.btnSave.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(667, 762);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(100, 49);
            this.btnSave.TabIndex = 124;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // ctrlPersonCardWithFilter1
            // 
            this.ctrlPersonCardWithFilter1.EditLinkEnable = true;
            this.ctrlPersonCardWithFilter1.FilterEnable = true;
            this.ctrlPersonCardWithFilter1.Font = new System.Drawing.Font("Tahoma", 8F);
            this.ctrlPersonCardWithFilter1.Location = new System.Drawing.Point(-4, 0);
            this.ctrlPersonCardWithFilter1.Margin = new System.Windows.Forms.Padding(6, 5, 6, 5);
            this.ctrlPersonCardWithFilter1.Name = "ctrlPersonCardWithFilter1";
            this.ctrlPersonCardWithFilter1.ShowAddNew = true;
            this.ctrlPersonCardWithFilter1.Size = new System.Drawing.Size(1060, 546);
            this.ctrlPersonCardWithFilter1.TabIndex = 63;
            this.ctrlPersonCardWithFilter1.OnPersonSelect += new System.Action<int>(this.ctrlPersonCardWithFilter1_OnPersonSelect);
            // 
            // frmAddEditNewLocalDriverLicenseApplicationcs
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1089, 838);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.tcNewLocalDLA);
            this.Controls.Add(this.lblMode);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "frmAddEditNewLocalDriverLicenseApplicationcs";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "frmNewLocalDriverLicenseApplicationcs";
            this.Activated += new System.EventHandler(this.frmAddEditNewLocalDriverLicenseApplicationcs_Activated);
            this.Load += new System.EventHandler(this.frmNewLocalDriverLicenseApplicationcs_Load);
            this.tcNewLocalDLA.ResumeLayout(false);
            this.tcPersonalInfo.ResumeLayout(false);
            this.tcApplicationInfo.ResumeLayout(false);
            this.tcApplicationInfo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.TabControl tcNewLocalDLA;
        private System.Windows.Forms.TabPage tcPersonalInfo;
        private System.Windows.Forms.TabPage tcApplicationInfo;
        private System.Windows.Forms.PictureBox pictureBox5;
        private System.Windows.Forms.PictureBox pictureBox4;
        private System.Windows.Forms.PictureBox pictureBox3;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.PictureBox pictureBox1;
        private Guna.UI.WinForms.GunaComboBox cbLicenseClass;
        private Guna.UI.WinForms.GunaLabel gunaLabel5;
        private Guna.UI.WinForms.GunaLabel gunaLabel4;
        private Guna.UI.WinForms.GunaLabel gunaLabel2;
        private Guna.UI.WinForms.GunaLabel gunaLabel6;
        private Guna.UI.WinForms.GunaLabel lblCreatedBy;
        private Guna.UI.WinForms.GunaLabel lblApplicationFees;
        private Guna.UI.WinForms.GunaLabel lblApplicationDate;
        private Guna.UI.WinForms.GunaLabel lblDriverLicenseApplicationID;
        private Guna.UI.WinForms.GunaLabel gunaLabel7;
        private System.Windows.Forms.Label lblMode;
        private People.Controls.ctrlPersonCardWithFilter ctrlPersonCardWithFilter1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnNext;
    }
}