namespace OrganizationManagement
{
    partial class FormDirectorManagement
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

            // Labels
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblOrgInfo = new System.Windows.Forms.Label();
            this.lblDirectorName = new System.Windows.Forms.Label();
            this.lblDirectorEmail = new System.Windows.Forms.Label();
            this.lblDirectorPhone = new System.Windows.Forms.Label();

            // TextBoxes
            this.txtDirectorName = new System.Windows.Forms.TextBox();
            this.txtDirectorEmail = new System.Windows.Forms.TextBox();
            this.txtDirectorPhone = new System.Windows.Forms.TextBox();

            // Buttons
            this.btnSave = new System.Windows.Forms.Button();
            this.btnBack = new System.Windows.Forms.Button();

            // Panel
            this.panelMain = new System.Windows.Forms.Panel();

            // GroupBox
            this.groupBoxOrg = new System.Windows.Forms.GroupBox();

            this.panelMain.SuspendLayout();
            this.groupBoxOrg.SuspendLayout();
            this.SuspendLayout();

            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(40, 167, 69);
            this.lblTitle.Location = new System.Drawing.Point(150, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(230, 30);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Director Management";

            // 
            // groupBoxOrg
            // 
            this.groupBoxOrg.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.groupBoxOrg.ForeColor = System.Drawing.Color.FromArgb(0, 102, 204);
            this.groupBoxOrg.Location = new System.Drawing.Point(30, 60);
            this.groupBoxOrg.Name = "groupBoxOrg";
            this.groupBoxOrg.Size = new System.Drawing.Size(500, 60);
            this.groupBoxOrg.TabIndex = 1;
            this.groupBoxOrg.TabStop = false;
            this.groupBoxOrg.Text = "Organization Information";
            this.groupBoxOrg.Controls.Add(this.lblOrgInfo);

            // 
            // lblOrgInfo
            // 
            this.lblOrgInfo.AutoSize = true;
            this.lblOrgInfo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblOrgInfo.ForeColor = System.Drawing.Color.Black;
            this.lblOrgInfo.Location = new System.Drawing.Point(15, 25);
            this.lblOrgInfo.Name = "lblOrgInfo";
            this.lblOrgInfo.Size = new System.Drawing.Size(150, 19);
            this.lblOrgInfo.TabIndex = 0;
            this.lblOrgInfo.Text = "Organization: ";

            // 
            // lblDirectorName
            // 
            this.lblDirectorName.AutoSize = true;
            this.lblDirectorName.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblDirectorName.Location = new System.Drawing.Point(30, 140);
            this.lblDirectorName.Name = "lblDirectorName";
            this.lblDirectorName.Size = new System.Drawing.Size(110, 19);
            this.lblDirectorName.TabIndex = 2;
            this.lblDirectorName.Text = "Director Name (*)";

            // 
            // txtDirectorName
            // 
            this.txtDirectorName.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txtDirectorName.Location = new System.Drawing.Point(180, 137);
            this.txtDirectorName.MaxLength = 255;
            this.txtDirectorName.Name = "txtDirectorName";
            this.txtDirectorName.Size = new System.Drawing.Size(350, 25);
            this.txtDirectorName.TabIndex = 3;

            // 
            // lblDirectorEmail
            // 
            this.lblDirectorEmail.AutoSize = true;
            this.lblDirectorEmail.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblDirectorEmail.Location = new System.Drawing.Point(30, 180);
            this.lblDirectorEmail.Name = "lblDirectorEmail";
            this.lblDirectorEmail.Size = new System.Drawing.Size(100, 19);
            this.lblDirectorEmail.TabIndex = 4;
            this.lblDirectorEmail.Text = "Director Email";

            // 
            // txtDirectorEmail
            // 
            this.txtDirectorEmail.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txtDirectorEmail.Location = new System.Drawing.Point(180, 177);
            this.txtDirectorEmail.MaxLength = 100;
            this.txtDirectorEmail.Name = "txtDirectorEmail";
            this.txtDirectorEmail.Size = new System.Drawing.Size(350, 25);
            this.txtDirectorEmail.TabIndex = 5;

            // 
            // lblDirectorPhone
            // 
            this.lblDirectorPhone.AutoSize = true;
            this.lblDirectorPhone.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblDirectorPhone.Location = new System.Drawing.Point(30, 220);
            this.lblDirectorPhone.Name = "lblDirectorPhone";
            this.lblDirectorPhone.Size = new System.Drawing.Size(105, 19);
            this.lblDirectorPhone.TabIndex = 6;
            this.lblDirectorPhone.Text = "Director Phone";

            // 
            // txtDirectorPhone
            // 
            this.txtDirectorPhone.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txtDirectorPhone.Location = new System.Drawing.Point(180, 217);
            this.txtDirectorPhone.MaxLength = 20;
            this.txtDirectorPhone.Name = "txtDirectorPhone";
            this.txtDirectorPhone.Size = new System.Drawing.Size(350, 25);
            this.txtDirectorPhone.TabIndex = 7;

            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(40, 167, 69);
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(180, 270);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(100, 35);
            this.btnSave.TabIndex = 8;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);

            // 
            // btnBack
            // 
            this.btnBack.BackColor = System.Drawing.Color.FromArgb(108, 117, 125);
            this.btnBack.FlatAppearance.BorderSize = 0;
            this.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBack.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnBack.ForeColor = System.Drawing.Color.White;
            this.btnBack.Location = new System.Drawing.Point(300, 270);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(100, 35);
            this.btnBack.TabIndex = 9;
            this.btnBack.Text = "Back";
            this.btnBack.UseVisualStyleBackColor = false;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);

            // 
            // panelMain
            // 
            this.panelMain.BackColor = System.Drawing.Color.White;
            this.panelMain.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelMain.Controls.Add(this.lblTitle);
            this.panelMain.Controls.Add(this.groupBoxOrg);
            this.panelMain.Controls.Add(this.lblDirectorName);
            this.panelMain.Controls.Add(this.txtDirectorName);
            this.panelMain.Controls.Add(this.lblDirectorEmail);
            this.panelMain.Controls.Add(this.txtDirectorEmail);
            this.panelMain.Controls.Add(this.lblDirectorPhone);
            this.panelMain.Controls.Add(this.txtDirectorPhone);
            this.panelMain.Controls.Add(this.btnSave);
            this.panelMain.Controls.Add(this.btnBack);
            this.panelMain.Location = new System.Drawing.Point(20, 20);
            this.panelMain.Name = "panelMain";
            this.panelMain.Size = new System.Drawing.Size(560, 330);
            this.panelMain.TabIndex = 0;

            // 
            // FormDirectorManagement
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(240, 240, 240);
            this.ClientSize = new System.Drawing.Size(600, 370);
            this.Controls.Add(this.panelMain);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FormDirectorManagement";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Director Management";
            this.panelMain.ResumeLayout(false);
            this.panelMain.PerformLayout();
            this.groupBoxOrg.ResumeLayout(false);
            this.groupBoxOrg.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblOrgInfo;
        private System.Windows.Forms.Label lblDirectorName;
        private System.Windows.Forms.Label lblDirectorEmail;
        private System.Windows.Forms.Label lblDirectorPhone;
        private System.Windows.Forms.TextBox txtDirectorName;
        private System.Windows.Forms.TextBox txtDirectorEmail;
        private System.Windows.Forms.TextBox txtDirectorPhone;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Panel panelMain;
        private System.Windows.Forms.GroupBox groupBoxOrg;
    }
}
