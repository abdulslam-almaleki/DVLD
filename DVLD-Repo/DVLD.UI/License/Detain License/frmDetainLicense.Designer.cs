namespace DVLD_PROJECT.Detain___Release_Licenses
{
    partial class frmDetainLicense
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmDetainLicense));
            this.llShowLicenseInfo = new System.Windows.Forms.LinkLabel();
            this.llShowLicenseHistory = new System.Windows.Forms.LinkLabel();
            this.btnDetain = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.gbDriverLicenseInfo = new Guna.UI.WinForms.GunaGroupBox();
            this.txtFineFees = new System.Windows.Forms.TextBox();
            this.gunaPictureBox2 = new Guna.UI.WinForms.GunaPictureBox();
            this.gunaPictureBox1 = new Guna.UI.WinForms.GunaPictureBox();
            this.gunaLabel16 = new Guna.UI.WinForms.GunaLabel();
            this.gunaLabel2 = new Guna.UI.WinForms.GunaLabel();
            this.lblCreatedBy = new Guna.UI.WinForms.GunaLabel();
            this.lblDetainDate = new Guna.UI.WinForms.GunaLabel();
            this.lblLicenseID = new Guna.UI.WinForms.GunaLabel();
            this.lblDetainID = new Guna.UI.WinForms.GunaLabel();
            this.gunaPictureBox6 = new Guna.UI.WinForms.GunaPictureBox();
            this.gunaPictureBox11 = new Guna.UI.WinForms.GunaPictureBox();
            this.gunaPictureBox12 = new Guna.UI.WinForms.GunaPictureBox();
            this.gunaLabel10 = new Guna.UI.WinForms.GunaLabel();
            this.gunaLabel9 = new Guna.UI.WinForms.GunaLabel();
            this.gunaLabel11 = new Guna.UI.WinForms.GunaLabel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.ctrlDriverLicenseInfoWithFilter1 = new DVLD_PROJECT.License.ctrlDriverLicenseInfoWithFilter();
            this.gbDriverLicenseInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gunaPictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gunaPictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gunaPictureBox6)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gunaPictureBox11)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gunaPictureBox12)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // llShowLicenseInfo
            // 
            this.llShowLicenseInfo.AutoSize = true;
            this.llShowLicenseInfo.Enabled = false;
            this.llShowLicenseInfo.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.llShowLicenseInfo.Location = new System.Drawing.Point(281, 708);
            this.llShowLicenseInfo.Name = "llShowLicenseInfo";
            this.llShowLicenseInfo.Size = new System.Drawing.Size(206, 24);
            this.llShowLicenseInfo.TabIndex = 190;
            this.llShowLicenseInfo.TabStop = true;
            this.llShowLicenseInfo.Text = "Show Licenses Info";
            this.llShowLicenseInfo.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.llShowLicenseInfo_LinkClicked);
            // 
            // llShowLicenseHistory
            // 
            this.llShowLicenseHistory.AutoSize = true;
            this.llShowLicenseHistory.Enabled = false;
            this.llShowLicenseHistory.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.llShowLicenseHistory.Location = new System.Drawing.Point(9, 708);
            this.llShowLicenseHistory.Name = "llShowLicenseHistory";
            this.llShowLicenseHistory.Size = new System.Drawing.Size(235, 24);
            this.llShowLicenseHistory.TabIndex = 189;
            this.llShowLicenseHistory.TabStop = true;
            this.llShowLicenseHistory.Text = "Show Licenses History";
            this.llShowLicenseHistory.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.llShowLicenseHistory_LinkClicked);
            // 
            // btnDetain
            // 
            this.btnDetain.BackColor = System.Drawing.Color.SteelBlue;
            this.btnDetain.Enabled = false;
            this.btnDetain.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold);
            this.btnDetain.ForeColor = System.Drawing.Color.White;
            this.btnDetain.Location = new System.Drawing.Point(1108, 696);
            this.btnDetain.Name = "btnDetain";
            this.btnDetain.Size = new System.Drawing.Size(100, 49);
            this.btnDetain.TabIndex = 187;
            this.btnDetain.Text = "Detain";
            this.btnDetain.UseVisualStyleBackColor = false;
            this.btnDetain.Click += new System.EventHandler(this.btnDetain_Click);
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.SteelBlue;
            this.btnClose.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold);
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Location = new System.Drawing.Point(964, 696);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(100, 49);
            this.btnClose.TabIndex = 188;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // gbDriverLicenseInfo
            // 
            this.gbDriverLicenseInfo.BackColor = System.Drawing.Color.Transparent;
            this.gbDriverLicenseInfo.BaseColor = System.Drawing.Color.White;
            this.gbDriverLicenseInfo.BorderColor = System.Drawing.Color.Gainsboro;
            this.gbDriverLicenseInfo.Controls.Add(this.txtFineFees);
            this.gbDriverLicenseInfo.Controls.Add(this.gunaPictureBox2);
            this.gbDriverLicenseInfo.Controls.Add(this.gunaPictureBox1);
            this.gbDriverLicenseInfo.Controls.Add(this.gunaLabel16);
            this.gbDriverLicenseInfo.Controls.Add(this.gunaLabel2);
            this.gbDriverLicenseInfo.Controls.Add(this.lblCreatedBy);
            this.gbDriverLicenseInfo.Controls.Add(this.lblDetainDate);
            this.gbDriverLicenseInfo.Controls.Add(this.lblLicenseID);
            this.gbDriverLicenseInfo.Controls.Add(this.lblDetainID);
            this.gbDriverLicenseInfo.Controls.Add(this.gunaPictureBox6);
            this.gbDriverLicenseInfo.Controls.Add(this.gunaPictureBox11);
            this.gbDriverLicenseInfo.Controls.Add(this.gunaPictureBox12);
            this.gbDriverLicenseInfo.Controls.Add(this.gunaLabel10);
            this.gbDriverLicenseInfo.Controls.Add(this.gunaLabel9);
            this.gbDriverLicenseInfo.Controls.Add(this.gunaLabel11);
            this.gbDriverLicenseInfo.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbDriverLicenseInfo.ForeColor = System.Drawing.Color.White;
            this.gbDriverLicenseInfo.LineColor = System.Drawing.Color.SteelBlue;
            this.gbDriverLicenseInfo.Location = new System.Drawing.Point(2, 552);
            this.gbDriverLicenseInfo.Name = "gbDriverLicenseInfo";
            this.gbDriverLicenseInfo.Radius = 10;
            this.gbDriverLicenseInfo.Size = new System.Drawing.Size(1264, 138);
            this.gbDriverLicenseInfo.TabIndex = 186;
            this.gbDriverLicenseInfo.Text = "Application New License Info";
            this.gbDriverLicenseInfo.TextLocation = new System.Drawing.Point(10, 8);
            // 
            // txtFineFees
            // 
            this.txtFineFees.Location = new System.Drawing.Point(1196, 43);
            this.txtFineFees.Name = "txtFineFees";
            this.txtFineFees.Size = new System.Drawing.Size(48, 32);
            this.txtFineFees.TabIndex = 224;
            this.txtFineFees.Validating += new System.ComponentModel.CancelEventHandler(this.txtFineFees_Validating_1);
            // 
            // gunaPictureBox2
            // 
            this.gunaPictureBox2.BaseColor = System.Drawing.Color.White;
            this.gunaPictureBox2.Image = global::DVLD_PROJECT.Properties.Resources.calendar;
            this.gunaPictureBox2.Location = new System.Drawing.Point(214, 46);
            this.gunaPictureBox2.Name = "gunaPictureBox2";
            this.gunaPictureBox2.Size = new System.Drawing.Size(66, 26);
            this.gunaPictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.gunaPictureBox2.TabIndex = 223;
            this.gunaPictureBox2.TabStop = false;
            // 
            // gunaPictureBox1
            // 
            this.gunaPictureBox1.BaseColor = System.Drawing.Color.White;
            this.gunaPictureBox1.Image = global::DVLD_PROJECT.Properties.Resources.calendar;
            this.gunaPictureBox1.Location = new System.Drawing.Point(214, 98);
            this.gunaPictureBox1.Name = "gunaPictureBox1";
            this.gunaPictureBox1.Size = new System.Drawing.Size(66, 26);
            this.gunaPictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.gunaPictureBox1.TabIndex = 223;
            this.gunaPictureBox1.TabStop = false;
            // 
            // gunaLabel16
            // 
            this.gunaLabel16.AutoSize = true;
            this.gunaLabel16.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gunaLabel16.ForeColor = System.Drawing.Color.SteelBlue;
            this.gunaLabel16.Location = new System.Drawing.Point(535, 100);
            this.gunaLabel16.Name = "gunaLabel16";
            this.gunaLabel16.Size = new System.Drawing.Size(128, 24);
            this.gunaLabel16.TabIndex = 219;
            this.gunaLabel16.Text = "Created By:";
            // 
            // gunaLabel2
            // 
            this.gunaLabel2.AutoSize = true;
            this.gunaLabel2.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gunaLabel2.ForeColor = System.Drawing.Color.SteelBlue;
            this.gunaLabel2.Location = new System.Drawing.Point(3, 100);
            this.gunaLabel2.Name = "gunaLabel2";
            this.gunaLabel2.Size = new System.Drawing.Size(136, 24);
            this.gunaLabel2.TabIndex = 217;
            this.gunaLabel2.Text = "Detain Date:";
            // 
            // lblCreatedBy
            // 
            this.lblCreatedBy.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCreatedBy.ForeColor = System.Drawing.Color.SteelBlue;
            this.lblCreatedBy.Location = new System.Drawing.Point(798, 97);
            this.lblCreatedBy.Name = "lblCreatedBy";
            this.lblCreatedBy.Size = new System.Drawing.Size(67, 34);
            this.lblCreatedBy.TabIndex = 215;
            this.lblCreatedBy.Text = "[????]";
            // 
            // lblDetainDate
            // 
            this.lblDetainDate.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDetainDate.ForeColor = System.Drawing.Color.SteelBlue;
            this.lblDetainDate.Location = new System.Drawing.Point(305, 97);
            this.lblDetainDate.Name = "lblDetainDate";
            this.lblDetainDate.Size = new System.Drawing.Size(150, 34);
            this.lblDetainDate.TabIndex = 216;
            this.lblDetainDate.Text = "[????]";
            // 
            // lblLicenseID
            // 
            this.lblLicenseID.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLicenseID.ForeColor = System.Drawing.Color.SteelBlue;
            this.lblLicenseID.Location = new System.Drawing.Point(798, 44);
            this.lblLicenseID.Name = "lblLicenseID";
            this.lblLicenseID.Size = new System.Drawing.Size(85, 31);
            this.lblLicenseID.TabIndex = 210;
            this.lblLicenseID.Text = "[????]";
            // 
            // lblDetainID
            // 
            this.lblDetainID.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDetainID.ForeColor = System.Drawing.Color.SteelBlue;
            this.lblDetainID.Location = new System.Drawing.Point(305, 38);
            this.lblDetainID.Name = "lblDetainID";
            this.lblDetainID.Size = new System.Drawing.Size(106, 34);
            this.lblDetainID.TabIndex = 208;
            this.lblDetainID.Text = "[????]";
            // 
            // gunaPictureBox6
            // 
            this.gunaPictureBox6.BaseColor = System.Drawing.Color.White;
            this.gunaPictureBox6.Image = ((System.Drawing.Image)(resources.GetObject("gunaPictureBox6.Image")));
            this.gunaPictureBox6.Location = new System.Drawing.Point(1124, 46);
            this.gunaPictureBox6.Name = "gunaPictureBox6";
            this.gunaPictureBox6.Size = new System.Drawing.Size(66, 26);
            this.gunaPictureBox6.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.gunaPictureBox6.TabIndex = 204;
            this.gunaPictureBox6.TabStop = false;
            // 
            // gunaPictureBox11
            // 
            this.gunaPictureBox11.BaseColor = System.Drawing.Color.White;
            this.gunaPictureBox11.Image = global::DVLD_PROJECT.Properties.Resources.citizenship;
            this.gunaPictureBox11.Location = new System.Drawing.Point(717, 44);
            this.gunaPictureBox11.Name = "gunaPictureBox11";
            this.gunaPictureBox11.Size = new System.Drawing.Size(66, 26);
            this.gunaPictureBox11.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.gunaPictureBox11.TabIndex = 205;
            this.gunaPictureBox11.TabStop = false;
            // 
            // gunaPictureBox12
            // 
            this.gunaPictureBox12.BaseColor = System.Drawing.Color.White;
            this.gunaPictureBox12.Image = global::DVLD_PROJECT.Properties.Resources.id_card;
            this.gunaPictureBox12.Location = new System.Drawing.Point(717, 100);
            this.gunaPictureBox12.Name = "gunaPictureBox12";
            this.gunaPictureBox12.Size = new System.Drawing.Size(66, 26);
            this.gunaPictureBox12.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.gunaPictureBox12.TabIndex = 207;
            this.gunaPictureBox12.TabStop = false;
            // 
            // gunaLabel10
            // 
            this.gunaLabel10.AutoSize = true;
            this.gunaLabel10.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gunaLabel10.ForeColor = System.Drawing.Color.SteelBlue;
            this.gunaLabel10.Location = new System.Drawing.Point(535, 46);
            this.gunaLabel10.Name = "gunaLabel10";
            this.gunaLabel10.Size = new System.Drawing.Size(123, 24);
            this.gunaLabel10.TabIndex = 201;
            this.gunaLabel10.Text = "License ID:";
            // 
            // gunaLabel9
            // 
            this.gunaLabel9.AutoSize = true;
            this.gunaLabel9.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gunaLabel9.ForeColor = System.Drawing.Color.SteelBlue;
            this.gunaLabel9.Location = new System.Drawing.Point(980, 48);
            this.gunaLabel9.Name = "gunaLabel9";
            this.gunaLabel9.Size = new System.Drawing.Size(112, 24);
            this.gunaLabel9.TabIndex = 200;
            this.gunaLabel9.Text = "Fine Fees:";
            // 
            // gunaLabel11
            // 
            this.gunaLabel11.AutoSize = true;
            this.gunaLabel11.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gunaLabel11.ForeColor = System.Drawing.Color.SteelBlue;
            this.gunaLabel11.Location = new System.Drawing.Point(3, 48);
            this.gunaLabel11.Name = "gunaLabel11";
            this.gunaLabel11.Size = new System.Drawing.Size(114, 24);
            this.gunaLabel11.TabIndex = 197;
            this.gunaLabel11.Text = "Detain ID:";
            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.Red;
            this.lblTitle.Location = new System.Drawing.Point(252, 9);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(795, 48);
            this.lblTitle.TabIndex = 191;
            this.lblTitle.Text = "Detaine License ";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // ctrlDriverLicenseInfoWithFilter1
            // 
            this.ctrlDriverLicenseInfoWithFilter1.FiltEnable = true;
            this.ctrlDriverLicenseInfoWithFilter1.Location = new System.Drawing.Point(3, 56);
            this.ctrlDriverLicenseInfoWithFilter1.Name = "ctrlDriverLicenseInfoWithFilter1";
            this.ctrlDriverLicenseInfoWithFilter1.Size = new System.Drawing.Size(1263, 490);
            this.ctrlDriverLicenseInfoWithFilter1.TabIndex = 192;
            this.ctrlDriverLicenseInfoWithFilter1.OnLicenseSelected += new System.Action<int>(this.ctrlDriverLicenseInfoWithFilter1_OnLicenseSelected);
            // 
            // frmDetainLicense
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1269, 757);
            this.Controls.Add(this.ctrlDriverLicenseInfoWithFilter1);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.llShowLicenseInfo);
            this.Controls.Add(this.llShowLicenseHistory);
            this.Controls.Add(this.btnDetain);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.gbDriverLicenseInfo);
            this.Name = "frmDetainLicense";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "frmDetainLicense";
            this.Load += new System.EventHandler(this.frmDetainLicense_Load);
            this.Shown += new System.EventHandler(this.frmDetainLicense_Shown);
            this.gbDriverLicenseInfo.ResumeLayout(false);
            this.gbDriverLicenseInfo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gunaPictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gunaPictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gunaPictureBox6)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gunaPictureBox11)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gunaPictureBox12)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.LinkLabel llShowLicenseInfo;
        private System.Windows.Forms.LinkLabel llShowLicenseHistory;
        private System.Windows.Forms.Button btnDetain;
        private System.Windows.Forms.Button btnClose;
        private Guna.UI.WinForms.GunaGroupBox gbDriverLicenseInfo;
        private Guna.UI.WinForms.GunaPictureBox gunaPictureBox2;
        private Guna.UI.WinForms.GunaPictureBox gunaPictureBox1;
        private Guna.UI.WinForms.GunaLabel gunaLabel16;
        private Guna.UI.WinForms.GunaLabel gunaLabel2;
        private Guna.UI.WinForms.GunaLabel lblCreatedBy;
        private Guna.UI.WinForms.GunaLabel lblDetainDate;
        private Guna.UI.WinForms.GunaLabel lblLicenseID;
        private Guna.UI.WinForms.GunaLabel lblDetainID;
        private Guna.UI.WinForms.GunaPictureBox gunaPictureBox6;
        private Guna.UI.WinForms.GunaPictureBox gunaPictureBox11;
        private Guna.UI.WinForms.GunaPictureBox gunaPictureBox12;
        private Guna.UI.WinForms.GunaLabel gunaLabel10;
        private Guna.UI.WinForms.GunaLabel gunaLabel9;
        private Guna.UI.WinForms.GunaLabel gunaLabel11;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private License.ctrlDriverLicenseInfoWithFilter ctrlDriverLicenseInfoWithFilter1;
        private System.Windows.Forms.TextBox txtFineFees;
    }
}