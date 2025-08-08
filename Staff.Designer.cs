
namespace Project_003
{
    partial class StaffForm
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
            this.lbType = new System.Windows.Forms.Label();
            this.lbPhone = new System.Windows.Forms.Label();
            this.lbEmail = new System.Windows.Forms.Label();
            this.lbLName = new System.Windows.Forms.Label();
            this.lbFName = new System.Windows.Forms.Label();
            this.lbStaffID = new System.Windows.Forms.Label();
            this.lbStaffForm = new System.Windows.Forms.Label();
            this.lbStoreID = new System.Windows.Forms.Label();
            this.lbManagerID = new System.Windows.Forms.Label();
            this.txtStaffID = new System.Windows.Forms.TextBox();
            this.txtFName = new System.Windows.Forms.TextBox();
            this.txtLName = new System.Windows.Forms.TextBox();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.cbStaffType = new System.Windows.Forms.ComboBox();
            this.cbStoreID = new System.Windows.Forms.ComboBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.grPanel = new System.Windows.Forms.GroupBox();
            this.txtMID = new System.Windows.Forms.TextBox();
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
            this.btReload.Location = new System.Drawing.Point(64, 354);
            this.btReload.Name = "btReload";
            this.btReload.Size = new System.Drawing.Size(105, 49);
            this.btReload.TabIndex = 43;
            this.btReload.Text = "Reload";
            this.btReload.UseVisualStyleBackColor = false;
            this.btReload.Click += new System.EventHandler(this.btReload_Click);
            // 
            // btDelete
            // 
            this.btDelete.BackColor = System.Drawing.Color.DeepPink;
            this.btDelete.Font = new System.Drawing.Font("Microsoft YaHei UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btDelete.Location = new System.Drawing.Point(64, 288);
            this.btDelete.Name = "btDelete";
            this.btDelete.Size = new System.Drawing.Size(105, 49);
            this.btDelete.TabIndex = 42;
            this.btDelete.Text = "Delete";
            this.btDelete.UseVisualStyleBackColor = false;
            this.btDelete.Click += new System.EventHandler(this.btDelete_Click);
            // 
            // btCancel
            // 
            this.btCancel.BackColor = System.Drawing.Color.DeepPink;
            this.btCancel.Font = new System.Drawing.Font("Microsoft YaHei UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btCancel.Location = new System.Drawing.Point(64, 221);
            this.btCancel.Name = "btCancel";
            this.btCancel.Size = new System.Drawing.Size(105, 49);
            this.btCancel.TabIndex = 41;
            this.btCancel.Text = "Cancel";
            this.btCancel.UseVisualStyleBackColor = false;
            this.btCancel.Click += new System.EventHandler(this.btCancel_Click);
            // 
            // btSave
            // 
            this.btSave.BackColor = System.Drawing.Color.DeepPink;
            this.btSave.Font = new System.Drawing.Font("Microsoft YaHei UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btSave.Location = new System.Drawing.Point(64, 153);
            this.btSave.Name = "btSave";
            this.btSave.Size = new System.Drawing.Size(105, 49);
            this.btSave.TabIndex = 40;
            this.btSave.Text = "Save";
            this.btSave.UseVisualStyleBackColor = false;
            this.btSave.Click += new System.EventHandler(this.btSave_Click);
            // 
            // btEdit
            // 
            this.btEdit.BackColor = System.Drawing.Color.DeepPink;
            this.btEdit.Font = new System.Drawing.Font("Microsoft YaHei UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btEdit.Location = new System.Drawing.Point(64, 89);
            this.btEdit.Name = "btEdit";
            this.btEdit.Size = new System.Drawing.Size(105, 49);
            this.btEdit.TabIndex = 39;
            this.btEdit.Text = "Edit";
            this.btEdit.UseVisualStyleBackColor = false;
            this.btEdit.Click += new System.EventHandler(this.btEdit_Click);
            // 
            // btAdd
            // 
            this.btAdd.BackColor = System.Drawing.Color.DeepPink;
            this.btAdd.Font = new System.Drawing.Font("Microsoft YaHei UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btAdd.ForeColor = System.Drawing.Color.Black;
            this.btAdd.Location = new System.Drawing.Point(64, 21);
            this.btAdd.Name = "btAdd";
            this.btAdd.Size = new System.Drawing.Size(105, 49);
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
            this.dtGridView.Location = new System.Drawing.Point(8, 245);
            this.dtGridView.Name = "dtGridView";
            this.dtGridView.RowHeadersWidth = 51;
            this.dtGridView.RowTemplate.Height = 24;
            this.dtGridView.Size = new System.Drawing.Size(764, 422);
            this.dtGridView.TabIndex = 31;
            this.dtGridView.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dtGridView_CellClick);
            // 
            // lbType
            // 
            this.lbType.AutoSize = true;
            this.lbType.BackColor = System.Drawing.Color.Pink;
            this.lbType.Font = new System.Drawing.Font("VnTimes", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbType.Location = new System.Drawing.Point(384, 122);
            this.lbType.Name = "lbType";
            this.lbType.Size = new System.Drawing.Size(89, 22);
            this.lbType.TabIndex = 30;
            this.lbType.Text = "Staff Type:";
            this.lbType.Click += new System.EventHandler(this.label7_Click);
            // 
            // lbPhone
            // 
            this.lbPhone.AutoSize = true;
            this.lbPhone.BackColor = System.Drawing.Color.Pink;
            this.lbPhone.Font = new System.Drawing.Font("VnTimes", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbPhone.Location = new System.Drawing.Point(381, 75);
            this.lbPhone.Name = "lbPhone";
            this.lbPhone.Size = new System.Drawing.Size(59, 22);
            this.lbPhone.TabIndex = 29;
            this.lbPhone.Text = "Phone:";
            // 
            // lbEmail
            // 
            this.lbEmail.AutoSize = true;
            this.lbEmail.BackColor = System.Drawing.Color.Pink;
            this.lbEmail.Font = new System.Drawing.Font("VnTimes", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbEmail.Location = new System.Drawing.Point(384, 23);
            this.lbEmail.Name = "lbEmail";
            this.lbEmail.Size = new System.Drawing.Size(56, 22);
            this.lbEmail.TabIndex = 28;
            this.lbEmail.Text = "Email:";
            // 
            // lbLName
            // 
            this.lbLName.AutoSize = true;
            this.lbLName.BackColor = System.Drawing.Color.Pink;
            this.lbLName.Font = new System.Drawing.Font("VnTimes", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbLName.Location = new System.Drawing.Point(6, 122);
            this.lbLName.Name = "lbLName";
            this.lbLName.Size = new System.Drawing.Size(90, 22);
            this.lbLName.TabIndex = 27;
            this.lbLName.Text = "Last Name:";
            // 
            // lbFName
            // 
            this.lbFName.AutoSize = true;
            this.lbFName.BackColor = System.Drawing.Color.Pink;
            this.lbFName.Font = new System.Drawing.Font("VnTimes", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbFName.Location = new System.Drawing.Point(6, 77);
            this.lbFName.Name = "lbFName";
            this.lbFName.Size = new System.Drawing.Size(92, 22);
            this.lbFName.TabIndex = 26;
            this.lbFName.Text = "First Name:";
            // 
            // lbStaffID
            // 
            this.lbStaffID.AutoSize = true;
            this.lbStaffID.BackColor = System.Drawing.Color.Pink;
            this.lbStaffID.Font = new System.Drawing.Font("VnTimes", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbStaffID.Location = new System.Drawing.Point(6, 21);
            this.lbStaffID.Name = "lbStaffID";
            this.lbStaffID.Size = new System.Drawing.Size(71, 22);
            this.lbStaffID.TabIndex = 25;
            this.lbStaffID.Text = "Staff ID:";
            // 
            // lbStaffForm
            // 
            this.lbStaffForm.AutoSize = true;
            this.lbStaffForm.BackColor = System.Drawing.Color.LightPink;
            this.lbStaffForm.Font = new System.Drawing.Font("Perpetua Titling MT", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbStaffForm.Location = new System.Drawing.Point(361, 9);
            this.lbStaffForm.Name = "lbStaffForm";
            this.lbStaffForm.Size = new System.Drawing.Size(337, 41);
            this.lbStaffForm.TabIndex = 24;
            this.lbStaffForm.Text = "Update List Staff";
            // 
            // lbStoreID
            // 
            this.lbStoreID.AutoSize = true;
            this.lbStoreID.BackColor = System.Drawing.Color.Pink;
            this.lbStoreID.Font = new System.Drawing.Font("VnTimes", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbStoreID.Location = new System.Drawing.Point(686, 25);
            this.lbStoreID.Name = "lbStoreID";
            this.lbStoreID.Size = new System.Drawing.Size(74, 22);
            this.lbStoreID.TabIndex = 44;
            this.lbStoreID.Text = "Store ID:";
            // 
            // lbManagerID
            // 
            this.lbManagerID.AutoSize = true;
            this.lbManagerID.BackColor = System.Drawing.Color.Pink;
            this.lbManagerID.Font = new System.Drawing.Font("VnTimes", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbManagerID.Location = new System.Drawing.Point(695, 79);
            this.lbManagerID.Name = "lbManagerID";
            this.lbManagerID.Size = new System.Drawing.Size(100, 22);
            this.lbManagerID.TabIndex = 45;
            this.lbManagerID.Text = "Manager ID:";
            // 
            // txtStaffID
            // 
            this.txtStaffID.Location = new System.Drawing.Point(92, 23);
            this.txtStaffID.Name = "txtStaffID";
            this.txtStaffID.Size = new System.Drawing.Size(269, 22);
            this.txtStaffID.TabIndex = 46;
            this.txtStaffID.Leave += new System.EventHandler(this.txtStaffID_Leave);
            // 
            // txtFName
            // 
            this.txtFName.Location = new System.Drawing.Point(115, 77);
            this.txtFName.Name = "txtFName";
            this.txtFName.Size = new System.Drawing.Size(246, 22);
            this.txtFName.TabIndex = 47;
            this.txtFName.Leave += new System.EventHandler(this.txtFName_Leave);
            // 
            // txtLName
            // 
            this.txtLName.Location = new System.Drawing.Point(115, 122);
            this.txtLName.Name = "txtLName";
            this.txtLName.Size = new System.Drawing.Size(246, 22);
            this.txtLName.TabIndex = 48;
            this.txtLName.Leave += new System.EventHandler(this.txtLName_Leave);
            // 
            // txtEmail
            // 
            this.txtEmail.Location = new System.Drawing.Point(462, 25);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(209, 22);
            this.txtEmail.TabIndex = 49;
            // 
            // txtPhone
            // 
            this.txtPhone.Location = new System.Drawing.Point(462, 79);
            this.txtPhone.Name = "txtPhone";
            this.txtPhone.Size = new System.Drawing.Size(209, 22);
            this.txtPhone.TabIndex = 50;
            // 
            // cbStaffType
            // 
            this.cbStaffType.FormattingEnabled = true;
            this.cbStaffType.Location = new System.Drawing.Point(482, 120);
            this.cbStaffType.Name = "cbStaffType";
            this.cbStaffType.Size = new System.Drawing.Size(189, 24);
            this.cbStaffType.TabIndex = 51;
            // 
            // cbStoreID
            // 
            this.cbStoreID.FormattingEnabled = true;
            this.cbStoreID.Location = new System.Drawing.Point(787, 27);
            this.cbStoreID.Name = "cbStoreID";
            this.cbStoreID.Size = new System.Drawing.Size(201, 24);
            this.cbStoreID.TabIndex = 52;
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.LightPink;
            this.pictureBox1.Image = global::Project_003.Properties.Resources.d3326b3e67a60d7b86cc2a6f8ca577df;
            this.pictureBox1.Location = new System.Drawing.Point(-5, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(1011, 681);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 23;
            this.pictureBox1.TabStop = false;
            // 
            // grPanel
            // 
            this.grPanel.BackColor = System.Drawing.Color.PaleVioletRed;
            this.grPanel.Controls.Add(this.txtMID);
            this.grPanel.Controls.Add(this.lbStaffID);
            this.grPanel.Controls.Add(this.lbFName);
            this.grPanel.Controls.Add(this.cbStoreID);
            this.grPanel.Controls.Add(this.lbLName);
            this.grPanel.Controls.Add(this.cbStaffType);
            this.grPanel.Controls.Add(this.lbEmail);
            this.grPanel.Controls.Add(this.lbManagerID);
            this.grPanel.Controls.Add(this.txtPhone);
            this.grPanel.Controls.Add(this.txtStaffID);
            this.grPanel.Controls.Add(this.txtEmail);
            this.grPanel.Controls.Add(this.lbStoreID);
            this.grPanel.Controls.Add(this.txtFName);
            this.grPanel.Controls.Add(this.txtLName);
            this.grPanel.Controls.Add(this.lbPhone);
            this.grPanel.Controls.Add(this.lbType);
            this.grPanel.Location = new System.Drawing.Point(8, 63);
            this.grPanel.Name = "grPanel";
            this.grPanel.Size = new System.Drawing.Size(998, 158);
            this.grPanel.TabIndex = 54;
            this.grPanel.TabStop = false;
            // 
            // txtMID
            // 
            this.txtMID.Location = new System.Drawing.Point(801, 77);
            this.txtMID.Name = "txtMID";
            this.txtMID.Size = new System.Drawing.Size(187, 22);
            this.txtMID.TabIndex = 53;
            // 
            // grButton
            // 
            this.grButton.BackColor = System.Drawing.Color.PaleVioletRed;
            this.grButton.Controls.Add(this.btAdd);
            this.grButton.Controls.Add(this.btReload);
            this.grButton.Controls.Add(this.btDelete);
            this.grButton.Controls.Add(this.btEdit);
            this.grButton.Controls.Add(this.btCancel);
            this.grButton.Controls.Add(this.btSave);
            this.grButton.Location = new System.Drawing.Point(785, 245);
            this.grButton.Name = "grButton";
            this.grButton.Size = new System.Drawing.Size(215, 422);
            this.grButton.TabIndex = 55;
            this.grButton.TabStop = false;
            // 
            // StaffForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1003, 679);
            this.Controls.Add(this.grButton);
            this.Controls.Add(this.grPanel);
            this.Controls.Add(this.dtGridView);
            this.Controls.Add(this.lbStaffForm);
            this.Controls.Add(this.pictureBox1);
            this.Name = "StaffForm";
            this.Text = "Staff";
            this.Load += new System.EventHandler(this.Staff_Load);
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
        private System.Windows.Forms.Label lbType;
        private System.Windows.Forms.Label lbPhone;
        private System.Windows.Forms.Label lbEmail;
        private System.Windows.Forms.Label lbLName;
        private System.Windows.Forms.Label lbFName;
        private System.Windows.Forms.Label lbStaffID;
        private System.Windows.Forms.Label lbStaffForm;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label lbStoreID;
        private System.Windows.Forms.Label lbManagerID;
        private System.Windows.Forms.TextBox txtStaffID;
        private System.Windows.Forms.TextBox txtFName;
        private System.Windows.Forms.TextBox txtLName;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.ComboBox cbStaffType;
        private System.Windows.Forms.ComboBox cbStoreID;
        private System.Windows.Forms.GroupBox grPanel;
        private System.Windows.Forms.TextBox txtMID;
        private System.Windows.Forms.GroupBox grButton;
    }
}