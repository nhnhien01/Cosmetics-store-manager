
namespace Project_003
{
    partial class CustomerForm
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
            this.btReload = new System.Windows.Forms.Button();
            this.btDelete = new System.Windows.Forms.Button();
            this.btCancel = new System.Windows.Forms.Button();
            this.btSave = new System.Windows.Forms.Button();
            this.btEdit = new System.Windows.Forms.Button();
            this.btAdd = new System.Windows.Forms.Button();
            this.dtGridView = new System.Windows.Forms.DataGridView();
            this.lbStreet = new System.Windows.Forms.Label();
            this.lbEmail = new System.Windows.Forms.Label();
            this.lbPhone = new System.Windows.Forms.Label();
            this.lbLastName = new System.Windows.Forms.Label();
            this.lbFirstName = new System.Windows.Forms.Label();
            this.lbCustomerID = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.lbDistrictName = new System.Windows.Forms.Label();
            this.lbCommuneName = new System.Windows.Forms.Label();
            this.lbProvinceName = new System.Windows.Forms.Label();
            this.txtCID = new System.Windows.Forms.TextBox();
            this.txtFName = new System.Windows.Forms.TextBox();
            this.txtLName = new System.Windows.Forms.TextBox();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.txtStreet = new System.Windows.Forms.TextBox();
            this.txtDisName = new System.Windows.Forms.TextBox();
            this.txtComName = new System.Windows.Forms.TextBox();
            this.txtProName = new System.Windows.Forms.TextBox();
            this.grPanel = new System.Windows.Forms.GroupBox();
            this.grButton = new System.Windows.Forms.GroupBox();
            ((System.ComponentModel.ISupportInitialize)(this.dtGridView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.grPanel.SuspendLayout();
            this.grButton.SuspendLayout();
            this.SuspendLayout();
            // 
            // btReload
            // 
            this.btReload.BackColor = System.Drawing.Color.DeepPink;
            this.btReload.Font = new System.Drawing.Font("Microsoft YaHei UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btReload.Location = new System.Drawing.Point(62, 335);
            this.btReload.Name = "btReload";
            this.btReload.Size = new System.Drawing.Size(105, 47);
            this.btReload.TabIndex = 43;
            this.btReload.Text = "Reload";
            this.btReload.UseVisualStyleBackColor = false;
            this.btReload.Click += new System.EventHandler(this.btReload_Click);
            // 
            // btDelete
            // 
            this.btDelete.BackColor = System.Drawing.Color.DeepPink;
            this.btDelete.Font = new System.Drawing.Font("Microsoft YaHei UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btDelete.Location = new System.Drawing.Point(62, 264);
            this.btDelete.Name = "btDelete";
            this.btDelete.Size = new System.Drawing.Size(105, 47);
            this.btDelete.TabIndex = 42;
            this.btDelete.Text = "Delete";
            this.btDelete.UseVisualStyleBackColor = false;
            this.btDelete.Click += new System.EventHandler(this.btDelete_Click);
            // 
            // btCancel
            // 
            this.btCancel.BackColor = System.Drawing.Color.DeepPink;
            this.btCancel.Font = new System.Drawing.Font("Microsoft YaHei UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btCancel.Location = new System.Drawing.Point(62, 198);
            this.btCancel.Name = "btCancel";
            this.btCancel.Size = new System.Drawing.Size(105, 47);
            this.btCancel.TabIndex = 41;
            this.btCancel.Text = "Cancel";
            this.btCancel.UseVisualStyleBackColor = false;
            this.btCancel.Click += new System.EventHandler(this.btCancel_Click);
            // 
            // btSave
            // 
            this.btSave.BackColor = System.Drawing.Color.DeepPink;
            this.btSave.Font = new System.Drawing.Font("Microsoft YaHei UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btSave.Location = new System.Drawing.Point(62, 145);
            this.btSave.Name = "btSave";
            this.btSave.Size = new System.Drawing.Size(105, 47);
            this.btSave.TabIndex = 40;
            this.btSave.Text = "Save";
            this.btSave.UseVisualStyleBackColor = false;
            this.btSave.Click += new System.EventHandler(this.btSave_Click);
            // 
            // btEdit
            // 
            this.btEdit.BackColor = System.Drawing.Color.DeepPink;
            this.btEdit.Font = new System.Drawing.Font("Microsoft YaHei UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btEdit.Location = new System.Drawing.Point(62, 83);
            this.btEdit.Name = "btEdit";
            this.btEdit.Size = new System.Drawing.Size(105, 47);
            this.btEdit.TabIndex = 39;
            this.btEdit.Text = "Edit";
            this.btEdit.UseVisualStyleBackColor = false;
            this.btEdit.Click += new System.EventHandler(this.btEdit_Click);
            // 
            // btAdd
            // 
            this.btAdd.BackColor = System.Drawing.Color.DeepPink;
            this.btAdd.Font = new System.Drawing.Font("Microsoft YaHei UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btAdd.Location = new System.Drawing.Point(62, 21);
            this.btAdd.Name = "btAdd";
            this.btAdd.Size = new System.Drawing.Size(105, 47);
            this.btAdd.TabIndex = 38;
            this.btAdd.Text = "Add";
            this.btAdd.UseVisualStyleBackColor = false;
            this.btAdd.Click += new System.EventHandler(this.btAdd_Click);
            // 
            // dtGridView
            // 
            this.dtGridView.BackgroundColor = System.Drawing.Color.Pink;
            this.dtGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtGridView.GridColor = System.Drawing.Color.OldLace;
            this.dtGridView.Location = new System.Drawing.Point(4, 235);
            this.dtGridView.Name = "dtGridView";
            this.dtGridView.RowHeadersWidth = 51;
            this.dtGridView.RowTemplate.Height = 24;
            this.dtGridView.Size = new System.Drawing.Size(798, 445);
            this.dtGridView.TabIndex = 31;
            this.dtGridView.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dtGridView_CellClick);
            // 
            // lbStreet
            // 
            this.lbStreet.AutoSize = true;
            this.lbStreet.BackColor = System.Drawing.Color.Pink;
            this.lbStreet.Font = new System.Drawing.Font("VnTimes", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbStreet.Location = new System.Drawing.Point(342, 114);
            this.lbStreet.Name = "lbStreet";
            this.lbStreet.Size = new System.Drawing.Size(56, 22);
            this.lbStreet.TabIndex = 30;
            this.lbStreet.Text = "Street:";
            // 
            // lbEmail
            // 
            this.lbEmail.AutoSize = true;
            this.lbEmail.BackColor = System.Drawing.Color.Pink;
            this.lbEmail.Font = new System.Drawing.Font("VnTimes", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbEmail.Location = new System.Drawing.Point(342, 67);
            this.lbEmail.Name = "lbEmail";
            this.lbEmail.Size = new System.Drawing.Size(56, 22);
            this.lbEmail.TabIndex = 29;
            this.lbEmail.Text = "Email:";
            // 
            // lbPhone
            // 
            this.lbPhone.AutoSize = true;
            this.lbPhone.BackColor = System.Drawing.Color.Pink;
            this.lbPhone.Font = new System.Drawing.Font("VnTimes", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbPhone.Location = new System.Drawing.Point(325, 18);
            this.lbPhone.Name = "lbPhone";
            this.lbPhone.Size = new System.Drawing.Size(59, 22);
            this.lbPhone.TabIndex = 28;
            this.lbPhone.Text = "Phone:";
            // 
            // lbLastName
            // 
            this.lbLastName.AutoSize = true;
            this.lbLastName.BackColor = System.Drawing.Color.Pink;
            this.lbLastName.Font = new System.Drawing.Font("VnTimes", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbLastName.Location = new System.Drawing.Point(6, 116);
            this.lbLastName.Name = "lbLastName";
            this.lbLastName.Size = new System.Drawing.Size(90, 22);
            this.lbLastName.TabIndex = 27;
            this.lbLastName.Text = "Last Name:";
            this.lbLastName.Click += new System.EventHandler(this.label4_Click);
            // 
            // lbFirstName
            // 
            this.lbFirstName.AutoSize = true;
            this.lbFirstName.BackColor = System.Drawing.Color.Pink;
            this.lbFirstName.Font = new System.Drawing.Font("VnTimes", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbFirstName.Location = new System.Drawing.Point(6, 67);
            this.lbFirstName.Name = "lbFirstName";
            this.lbFirstName.Size = new System.Drawing.Size(92, 22);
            this.lbFirstName.TabIndex = 26;
            this.lbFirstName.Text = "First Name:";
            // 
            // lbCustomerID
            // 
            this.lbCustomerID.AutoSize = true;
            this.lbCustomerID.BackColor = System.Drawing.Color.Pink;
            this.lbCustomerID.Font = new System.Drawing.Font("VnTimes", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbCustomerID.Location = new System.Drawing.Point(6, 18);
            this.lbCustomerID.Name = "lbCustomerID";
            this.lbCustomerID.Size = new System.Drawing.Size(105, 22);
            this.lbCustomerID.TabIndex = 25;
            this.lbCustomerID.Text = "Customer ID:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.LightPink;
            this.label1.Font = new System.Drawing.Font("Perpetua Titling MT", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(311, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(339, 41);
            this.label1.TabIndex = 24;
            this.label1.Text = "List Of Customer";
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.LightPink;
            this.pictureBox1.Image = global::Project_003.Properties.Resources.d3326b3e67a60d7b86cc2a6f8ca577df;
            this.pictureBox1.Location = new System.Drawing.Point(4, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(1003, 680);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 23;
            this.pictureBox1.TabStop = false;
            // 
            // lbDistrictName
            // 
            this.lbDistrictName.AutoSize = true;
            this.lbDistrictName.BackColor = System.Drawing.Color.Pink;
            this.lbDistrictName.Font = new System.Drawing.Font("VnTimes", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbDistrictName.Location = new System.Drawing.Point(585, 18);
            this.lbDistrictName.Name = "lbDistrictName";
            this.lbDistrictName.Size = new System.Drawing.Size(113, 22);
            this.lbDistrictName.TabIndex = 44;
            this.lbDistrictName.Text = "District Name:";
            // 
            // lbCommuneName
            // 
            this.lbCommuneName.AutoSize = true;
            this.lbCommuneName.BackColor = System.Drawing.Color.Pink;
            this.lbCommuneName.Font = new System.Drawing.Font("VnTimes", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbCommuneName.Location = new System.Drawing.Point(602, 69);
            this.lbCommuneName.Name = "lbCommuneName";
            this.lbCommuneName.Size = new System.Drawing.Size(132, 22);
            this.lbCommuneName.TabIndex = 45;
            this.lbCommuneName.Text = "Commune Name:";
            // 
            // lbProvinceName
            // 
            this.lbProvinceName.AutoSize = true;
            this.lbProvinceName.BackColor = System.Drawing.Color.Pink;
            this.lbProvinceName.Font = new System.Drawing.Font("VnTimes", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbProvinceName.Location = new System.Drawing.Point(602, 116);
            this.lbProvinceName.Name = "lbProvinceName";
            this.lbProvinceName.Size = new System.Drawing.Size(123, 22);
            this.lbProvinceName.TabIndex = 46;
            this.lbProvinceName.Text = "Province Name:";
            // 
            // txtCID
            // 
            this.txtCID.Location = new System.Drawing.Point(117, 18);
            this.txtCID.Name = "txtCID";
            this.txtCID.Size = new System.Drawing.Size(202, 22);
            this.txtCID.TabIndex = 47;
            this.txtCID.Leave += new System.EventHandler(this.txtCID_Leave);
            // 
            // txtFName
            // 
            this.txtFName.Location = new System.Drawing.Point(104, 67);
            this.txtFName.Name = "txtFName";
            this.txtFName.Size = new System.Drawing.Size(232, 22);
            this.txtFName.TabIndex = 48;
            this.txtFName.Leave += new System.EventHandler(this.txtFName_Leave);
            // 
            // txtLName
            // 
            this.txtLName.Location = new System.Drawing.Point(102, 116);
            this.txtLName.Name = "txtLName";
            this.txtLName.Size = new System.Drawing.Size(234, 22);
            this.txtLName.TabIndex = 49;
            this.txtLName.Leave += new System.EventHandler(this.txtLName_Leave);
            // 
            // txtPhone
            // 
            this.txtPhone.Location = new System.Drawing.Point(390, 18);
            this.txtPhone.Name = "txtPhone";
            this.txtPhone.Size = new System.Drawing.Size(179, 22);
            this.txtPhone.TabIndex = 50;
            // 
            // txtEmail
            // 
            this.txtEmail.Location = new System.Drawing.Point(404, 69);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(192, 22);
            this.txtEmail.TabIndex = 51;
            // 
            // txtStreet
            // 
            this.txtStreet.Location = new System.Drawing.Point(407, 116);
            this.txtStreet.Name = "txtStreet";
            this.txtStreet.Size = new System.Drawing.Size(182, 22);
            this.txtStreet.TabIndex = 52;
            // 
            // txtDisName
            // 
            this.txtDisName.Location = new System.Drawing.Point(713, 18);
            this.txtDisName.Name = "txtDisName";
            this.txtDisName.Size = new System.Drawing.Size(281, 22);
            this.txtDisName.TabIndex = 53;
            // 
            // txtComName
            // 
            this.txtComName.Location = new System.Drawing.Point(740, 71);
            this.txtComName.Name = "txtComName";
            this.txtComName.Size = new System.Drawing.Size(254, 22);
            this.txtComName.TabIndex = 54;
            // 
            // txtProName
            // 
            this.txtProName.Location = new System.Drawing.Point(737, 116);
            this.txtProName.Name = "txtProName";
            this.txtProName.Size = new System.Drawing.Size(257, 22);
            this.txtProName.TabIndex = 55;
            // 
            // grPanel
            // 
            this.grPanel.BackColor = System.Drawing.Color.PaleVioletRed;
            this.grPanel.Controls.Add(this.lbCustomerID);
            this.grPanel.Controls.Add(this.txtDisName);
            this.grPanel.Controls.Add(this.txtProName);
            this.grPanel.Controls.Add(this.lbFirstName);
            this.grPanel.Controls.Add(this.txtComName);
            this.grPanel.Controls.Add(this.lbLastName);
            this.grPanel.Controls.Add(this.txtLName);
            this.grPanel.Controls.Add(this.lbProvinceName);
            this.grPanel.Controls.Add(this.txtPhone);
            this.grPanel.Controls.Add(this.lbCommuneName);
            this.grPanel.Controls.Add(this.txtEmail);
            this.grPanel.Controls.Add(this.lbDistrictName);
            this.grPanel.Controls.Add(this.txtStreet);
            this.grPanel.Controls.Add(this.txtFName);
            this.grPanel.Controls.Add(this.txtCID);
            this.grPanel.Controls.Add(this.lbPhone);
            this.grPanel.Controls.Add(this.lbEmail);
            this.grPanel.Controls.Add(this.lbStreet);
            this.grPanel.Location = new System.Drawing.Point(7, 65);
            this.grPanel.Name = "grPanel";
            this.grPanel.Size = new System.Drawing.Size(1000, 164);
            this.grPanel.TabIndex = 56;
            this.grPanel.TabStop = false;
            // 
            // grButton
            // 
            this.grButton.BackColor = System.Drawing.Color.PaleVioletRed;
            this.grButton.Controls.Add(this.btAdd);
            this.grButton.Controls.Add(this.btReload);
            this.grButton.Controls.Add(this.btEdit);
            this.grButton.Controls.Add(this.btSave);
            this.grButton.Controls.Add(this.btCancel);
            this.grButton.Controls.Add(this.btDelete);
            this.grButton.Location = new System.Drawing.Point(808, 235);
            this.grButton.Name = "grButton";
            this.grButton.Size = new System.Drawing.Size(199, 445);
            this.grButton.TabIndex = 57;
            this.grButton.TabStop = false;
            // 
            // CustomerForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1003, 679);
            this.Controls.Add(this.grButton);
            this.Controls.Add(this.grPanel);
            this.Controls.Add(this.dtGridView);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.pictureBox1);
            this.Name = "CustomerForm";
            this.Text = "Customer";
            this.Load += new System.EventHandler(this.CustomerForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dtGridView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.grPanel.ResumeLayout(false);
            this.grPanel.PerformLayout();
            this.grButton.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btReload;
        private System.Windows.Forms.Button btDelete;
        private System.Windows.Forms.Button btCancel;
        private System.Windows.Forms.Button btSave;
        private System.Windows.Forms.Button btEdit;
        private System.Windows.Forms.Button btAdd;
        private System.Windows.Forms.DataGridView dtGridView;
        private System.Windows.Forms.Label lbStreet;
        private System.Windows.Forms.Label lbEmail;
        private System.Windows.Forms.Label lbPhone;
        private System.Windows.Forms.Label lbLastName;
        private System.Windows.Forms.Label lbFirstName;
        private System.Windows.Forms.Label lbCustomerID;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label lbDistrictName;
        private System.Windows.Forms.Label lbCommuneName;
        private System.Windows.Forms.Label lbProvinceName;
        private System.Windows.Forms.TextBox txtCID;
        private System.Windows.Forms.TextBox txtFName;
        private System.Windows.Forms.TextBox txtLName;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.TextBox txtStreet;
        private System.Windows.Forms.TextBox txtDisName;
        private System.Windows.Forms.TextBox txtComName;
        private System.Windows.Forms.TextBox txtProName;
        private System.Windows.Forms.GroupBox grPanel;
        private System.Windows.Forms.GroupBox grButton;
    }
}