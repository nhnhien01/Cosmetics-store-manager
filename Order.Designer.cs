
namespace Project_003
{
    partial class Order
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
            this.lbStaffID = new System.Windows.Forms.Label();
            this.lbStoreID = new System.Windows.Forms.Label();
            this.btReload = new System.Windows.Forms.Button();
            this.btDelete = new System.Windows.Forms.Button();
            this.btCancel = new System.Windows.Forms.Button();
            this.btSave = new System.Windows.Forms.Button();
            this.btEdit = new System.Windows.Forms.Button();
            this.btAdd = new System.Windows.Forms.Button();
            this.dtGridView = new System.Windows.Forms.DataGridView();
            this.lbShipperDate = new System.Windows.Forms.Label();
            this.lbRequiredDate = new System.Windows.Forms.Label();
            this.lbOrderDate = new System.Windows.Forms.Label();
            this.lbOrderSttus = new System.Windows.Forms.Label();
            this.lbCustormerID = new System.Windows.Forms.Label();
            this.lbOrderID = new System.Windows.Forms.Label();
            this.lbOrder = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.grPanel = new System.Windows.Forms.GroupBox();
            this.cbStaff = new System.Windows.Forms.ComboBox();
            this.cbSID = new System.Windows.Forms.ComboBox();
            this.dtpShipper = new System.Windows.Forms.DateTimePicker();
            this.dtpRequired = new System.Windows.Forms.DateTimePicker();
            this.dtpOrderDate = new System.Windows.Forms.DateTimePicker();
            this.cbStatus = new System.Windows.Forms.ComboBox();
            this.cbCusID = new System.Windows.Forms.ComboBox();
            this.txtOID = new System.Windows.Forms.TextBox();
            this.grButton = new System.Windows.Forms.GroupBox();
            this.DsOrder = new Project_003.DsOrder();
            this.ordersTableAdapter = new Project_003.DsOrderTableAdapters.ordersTableAdapter();
            this.customersTableAdapter = new Project_003.DsOrderTableAdapters.customersTableAdapter();
            this.staffsTableAdapter = new Project_003.DsOrderTableAdapters.staffsTableAdapter();
            this.storesTableAdapter = new Project_003.DsOrderTableAdapters.storesTableAdapter();
            ((System.ComponentModel.ISupportInitialize)(this.dtGridView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.grPanel.SuspendLayout();
            this.grButton.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DsOrder)).BeginInit();
            this.SuspendLayout();
            // 
            // lbStaffID
            // 
            this.lbStaffID.AutoSize = true;
            this.lbStaffID.BackColor = System.Drawing.Color.Pink;
            this.lbStaffID.Font = new System.Drawing.Font("VnTimes", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbStaffID.Location = new System.Drawing.Point(676, 74);
            this.lbStaffID.Name = "lbStaffID";
            this.lbStaffID.Size = new System.Drawing.Size(71, 22);
            this.lbStaffID.TabIndex = 72;
            this.lbStaffID.Text = "Staff ID:";
            // 
            // lbStoreID
            // 
            this.lbStoreID.AutoSize = true;
            this.lbStoreID.BackColor = System.Drawing.Color.Pink;
            this.lbStoreID.Font = new System.Drawing.Font("VnTimes", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbStoreID.Location = new System.Drawing.Point(676, 18);
            this.lbStoreID.Name = "lbStoreID";
            this.lbStoreID.Size = new System.Drawing.Size(74, 22);
            this.lbStoreID.TabIndex = 71;
            this.lbStoreID.Text = "Store ID:";
            // 
            // btReload
            // 
            this.btReload.BackColor = System.Drawing.Color.DeepPink;
            this.btReload.Font = new System.Drawing.Font("Microsoft YaHei UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btReload.Location = new System.Drawing.Point(65, 371);
            this.btReload.Name = "btReload";
            this.btReload.Size = new System.Drawing.Size(105, 47);
            this.btReload.TabIndex = 70;
            this.btReload.Text = "Reload";
            this.btReload.UseVisualStyleBackColor = false;
            this.btReload.Click += new System.EventHandler(this.btReload_Click);
            // 
            // btDelete
            // 
            this.btDelete.BackColor = System.Drawing.Color.DeepPink;
            this.btDelete.Font = new System.Drawing.Font("Microsoft YaHei UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btDelete.Location = new System.Drawing.Point(65, 298);
            this.btDelete.Name = "btDelete";
            this.btDelete.Size = new System.Drawing.Size(105, 47);
            this.btDelete.TabIndex = 69;
            this.btDelete.Text = "Delete";
            this.btDelete.UseVisualStyleBackColor = false;
            this.btDelete.Click += new System.EventHandler(this.btDelete_Click);
            // 
            // btCancel
            // 
            this.btCancel.BackColor = System.Drawing.Color.DeepPink;
            this.btCancel.Font = new System.Drawing.Font("Microsoft YaHei UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btCancel.Location = new System.Drawing.Point(65, 223);
            this.btCancel.Name = "btCancel";
            this.btCancel.Size = new System.Drawing.Size(105, 47);
            this.btCancel.TabIndex = 68;
            this.btCancel.Text = "Cancel";
            this.btCancel.UseVisualStyleBackColor = false;
            this.btCancel.Click += new System.EventHandler(this.btCancel_Click);
            // 
            // btSave
            // 
            this.btSave.BackColor = System.Drawing.Color.DeepPink;
            this.btSave.Font = new System.Drawing.Font("Microsoft YaHei UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btSave.Location = new System.Drawing.Point(65, 154);
            this.btSave.Name = "btSave";
            this.btSave.Size = new System.Drawing.Size(105, 47);
            this.btSave.TabIndex = 67;
            this.btSave.Text = "Save";
            this.btSave.UseVisualStyleBackColor = false;
            this.btSave.Click += new System.EventHandler(this.btSave_Click);
            // 
            // btEdit
            // 
            this.btEdit.BackColor = System.Drawing.Color.DeepPink;
            this.btEdit.Font = new System.Drawing.Font("Microsoft YaHei UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btEdit.Location = new System.Drawing.Point(65, 87);
            this.btEdit.Name = "btEdit";
            this.btEdit.Size = new System.Drawing.Size(105, 47);
            this.btEdit.TabIndex = 66;
            this.btEdit.Text = "Edit";
            this.btEdit.UseVisualStyleBackColor = false;
            this.btEdit.Click += new System.EventHandler(this.btEdit_Click);
            // 
            // btAdd
            // 
            this.btAdd.BackColor = System.Drawing.Color.DeepPink;
            this.btAdd.Font = new System.Drawing.Font("Microsoft YaHei UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btAdd.Location = new System.Drawing.Point(65, 21);
            this.btAdd.Name = "btAdd";
            this.btAdd.Size = new System.Drawing.Size(105, 47);
            this.btAdd.TabIndex = 65;
            this.btAdd.Text = "Add";
            this.btAdd.UseVisualStyleBackColor = false;
            this.btAdd.Click += new System.EventHandler(this.btAdd_Click);
            // 
            // dtGridView
            // 
            this.dtGridView.BackgroundColor = System.Drawing.Color.Pink;
            this.dtGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtGridView.GridColor = System.Drawing.Color.OldLace;
            this.dtGridView.Location = new System.Drawing.Point(20, 240);
            this.dtGridView.Name = "dtGridView";
            this.dtGridView.RowHeadersWidth = 51;
            this.dtGridView.RowTemplate.Height = 24;
            this.dtGridView.Size = new System.Drawing.Size(762, 436);
            this.dtGridView.TabIndex = 64;
            // 
            // lbShipperDate
            // 
            this.lbShipperDate.AutoSize = true;
            this.lbShipperDate.BackColor = System.Drawing.Color.Pink;
            this.lbShipperDate.Font = new System.Drawing.Font("VnTimes", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbShipperDate.Location = new System.Drawing.Point(305, 124);
            this.lbShipperDate.Name = "lbShipperDate";
            this.lbShipperDate.Size = new System.Drawing.Size(107, 22);
            this.lbShipperDate.TabIndex = 63;
            this.lbShipperDate.Text = "Shipper Date:";
            // 
            // lbRequiredDate
            // 
            this.lbRequiredDate.AutoSize = true;
            this.lbRequiredDate.BackColor = System.Drawing.Color.Pink;
            this.lbRequiredDate.Font = new System.Drawing.Font("VnTimes", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbRequiredDate.Location = new System.Drawing.Point(305, 72);
            this.lbRequiredDate.Name = "lbRequiredDate";
            this.lbRequiredDate.Size = new System.Drawing.Size(117, 22);
            this.lbRequiredDate.TabIndex = 62;
            this.lbRequiredDate.Text = "Required Date:";
            // 
            // lbOrderDate
            // 
            this.lbOrderDate.AutoSize = true;
            this.lbOrderDate.BackColor = System.Drawing.Color.Pink;
            this.lbOrderDate.Font = new System.Drawing.Font("VnTimes", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbOrderDate.Location = new System.Drawing.Point(305, 18);
            this.lbOrderDate.Name = "lbOrderDate";
            this.lbOrderDate.Size = new System.Drawing.Size(93, 22);
            this.lbOrderDate.TabIndex = 61;
            this.lbOrderDate.Text = "Order Date:";
            // 
            // lbOrderSttus
            // 
            this.lbOrderSttus.AutoSize = true;
            this.lbOrderSttus.BackColor = System.Drawing.Color.Pink;
            this.lbOrderSttus.Font = new System.Drawing.Font("VnTimes", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbOrderSttus.Location = new System.Drawing.Point(6, 128);
            this.lbOrderSttus.Name = "lbOrderSttus";
            this.lbOrderSttus.Size = new System.Drawing.Size(103, 22);
            this.lbOrderSttus.TabIndex = 60;
            this.lbOrderSttus.Text = "Order Status:";
            // 
            // lbCustormerID
            // 
            this.lbCustormerID.AutoSize = true;
            this.lbCustormerID.BackColor = System.Drawing.Color.Pink;
            this.lbCustormerID.Font = new System.Drawing.Font("VnTimes", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbCustormerID.Location = new System.Drawing.Point(6, 74);
            this.lbCustormerID.Name = "lbCustormerID";
            this.lbCustormerID.Size = new System.Drawing.Size(105, 22);
            this.lbCustormerID.TabIndex = 59;
            this.lbCustormerID.Text = "Customer ID:";
            // 
            // lbOrderID
            // 
            this.lbOrderID.AutoSize = true;
            this.lbOrderID.BackColor = System.Drawing.Color.Pink;
            this.lbOrderID.Font = new System.Drawing.Font("VnTimes", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbOrderID.Location = new System.Drawing.Point(6, 18);
            this.lbOrderID.Name = "lbOrderID";
            this.lbOrderID.Size = new System.Drawing.Size(78, 22);
            this.lbOrderID.TabIndex = 58;
            this.lbOrderID.Text = "Order ID:";
            // 
            // lbOrder
            // 
            this.lbOrder.AutoSize = true;
            this.lbOrder.BackColor = System.Drawing.Color.LightPink;
            this.lbOrder.Font = new System.Drawing.Font("Perpetua Titling MT", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbOrder.Location = new System.Drawing.Point(374, 9);
            this.lbOrder.Name = "lbOrder";
            this.lbOrder.Size = new System.Drawing.Size(269, 41);
            this.lbOrder.TabIndex = 57;
            this.lbOrder.Text = "List Of Order";
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.LightPink;
            this.pictureBox1.Image = global::Project_003.Properties.Resources.d3326b3e67a60d7b86cc2a6f8ca577df;
            this.pictureBox1.Location = new System.Drawing.Point(3, -3);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(1001, 679);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 56;
            this.pictureBox1.TabStop = false;
            // 
            // grPanel
            // 
            this.grPanel.BackColor = System.Drawing.Color.PaleVioletRed;
            this.grPanel.Controls.Add(this.cbStaff);
            this.grPanel.Controls.Add(this.cbSID);
            this.grPanel.Controls.Add(this.dtpShipper);
            this.grPanel.Controls.Add(this.dtpRequired);
            this.grPanel.Controls.Add(this.dtpOrderDate);
            this.grPanel.Controls.Add(this.cbStatus);
            this.grPanel.Controls.Add(this.lbStoreID);
            this.grPanel.Controls.Add(this.lbStaffID);
            this.grPanel.Controls.Add(this.cbCusID);
            this.grPanel.Controls.Add(this.txtOID);
            this.grPanel.Controls.Add(this.lbOrderID);
            this.grPanel.Controls.Add(this.lbCustormerID);
            this.grPanel.Controls.Add(this.lbOrderSttus);
            this.grPanel.Controls.Add(this.lbOrderDate);
            this.grPanel.Controls.Add(this.lbRequiredDate);
            this.grPanel.Controls.Add(this.lbShipperDate);
            this.grPanel.Location = new System.Drawing.Point(12, 57);
            this.grPanel.Name = "grPanel";
            this.grPanel.Size = new System.Drawing.Size(992, 162);
            this.grPanel.TabIndex = 81;
            this.grPanel.TabStop = false;
            // 
            // cbStaff
            // 
            this.cbStaff.FormattingEnabled = true;
            this.cbStaff.Location = new System.Drawing.Point(762, 76);
            this.cbStaff.Name = "cbStaff";
            this.cbStaff.Size = new System.Drawing.Size(230, 24);
            this.cbStaff.TabIndex = 77;
            // 
            // cbSID
            // 
            this.cbSID.FormattingEnabled = true;
            this.cbSID.Location = new System.Drawing.Point(762, 18);
            this.cbSID.Name = "cbSID";
            this.cbSID.Size = new System.Drawing.Size(230, 24);
            this.cbSID.TabIndex = 76;
            // 
            // dtpShipper
            // 
            this.dtpShipper.Location = new System.Drawing.Point(428, 124);
            this.dtpShipper.Name = "dtpShipper";
            this.dtpShipper.Size = new System.Drawing.Size(217, 22);
            this.dtpShipper.TabIndex = 75;
            // 
            // dtpRequired
            // 
            this.dtpRequired.Location = new System.Drawing.Point(428, 74);
            this.dtpRequired.Name = "dtpRequired";
            this.dtpRequired.Size = new System.Drawing.Size(217, 22);
            this.dtpRequired.TabIndex = 74;
            // 
            // dtpOrderDate
            // 
            this.dtpOrderDate.Location = new System.Drawing.Point(414, 18);
            this.dtpOrderDate.Name = "dtpOrderDate";
            this.dtpOrderDate.Size = new System.Drawing.Size(231, 22);
            this.dtpOrderDate.TabIndex = 73;
            // 
            // cbStatus
            // 
            this.cbStatus.FormattingEnabled = true;
            this.cbStatus.Location = new System.Drawing.Point(117, 126);
            this.cbStatus.Name = "cbStatus";
            this.cbStatus.Size = new System.Drawing.Size(152, 24);
            this.cbStatus.TabIndex = 63;
            // 
            // cbCusID
            // 
            this.cbCusID.FormattingEnabled = true;
            this.cbCusID.Location = new System.Drawing.Point(117, 72);
            this.cbCusID.Name = "cbCusID";
            this.cbCusID.Size = new System.Drawing.Size(152, 24);
            this.cbCusID.TabIndex = 62;
            // 
            // txtOID
            // 
            this.txtOID.Location = new System.Drawing.Point(90, 18);
            this.txtOID.Name = "txtOID";
            this.txtOID.Size = new System.Drawing.Size(179, 22);
            this.txtOID.TabIndex = 61;
            this.txtOID.Leave += new System.EventHandler(this.txtOID_Leave);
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
            this.grButton.Location = new System.Drawing.Point(788, 240);
            this.grButton.Name = "grButton";
            this.grButton.Size = new System.Drawing.Size(216, 436);
            this.grButton.TabIndex = 82;
            this.grButton.TabStop = false;
            // 
            // DsOrder
            // 
            this.DsOrder.DataSetName = "DsOrder";
            this.DsOrder.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // ordersTableAdapter
            // 
            this.ordersTableAdapter.ClearBeforeFill = true;
            // 
            // customersTableAdapter
            // 
            this.customersTableAdapter.ClearBeforeFill = true;
            // 
            // staffsTableAdapter
            // 
            this.staffsTableAdapter.ClearBeforeFill = true;
            // 
            // storesTableAdapter
            // 
            this.storesTableAdapter.ClearBeforeFill = true;
            // 
            // Order
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1003, 679);
            this.Controls.Add(this.grButton);
            this.Controls.Add(this.grPanel);
            this.Controls.Add(this.dtGridView);
            this.Controls.Add(this.lbOrder);
            this.Controls.Add(this.pictureBox1);
            this.Name = "Order";
            this.Text = "Order";
            this.Load += new System.EventHandler(this.Order_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dtGridView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.grPanel.ResumeLayout(false);
            this.grPanel.PerformLayout();
            this.grButton.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.DsOrder)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label lbStaffID;
        private System.Windows.Forms.Label lbStoreID;
        private System.Windows.Forms.Button btReload;
        private System.Windows.Forms.Button btDelete;
        private System.Windows.Forms.Button btCancel;
        private System.Windows.Forms.Button btSave;
        private System.Windows.Forms.Button btEdit;
        private System.Windows.Forms.Button btAdd;
        private System.Windows.Forms.DataGridView dtGridView;
        private System.Windows.Forms.Label lbShipperDate;
        private System.Windows.Forms.Label lbRequiredDate;
        private System.Windows.Forms.Label lbOrderDate;
        private System.Windows.Forms.Label lbOrderSttus;
        private System.Windows.Forms.Label lbCustormerID;
        private System.Windows.Forms.Label lbOrderID;
        private System.Windows.Forms.Label lbOrder;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.GroupBox grPanel;
        private System.Windows.Forms.ComboBox cbStaff;
        private System.Windows.Forms.ComboBox cbSID;
        private System.Windows.Forms.DateTimePicker dtpShipper;
        private System.Windows.Forms.DateTimePicker dtpRequired;
        private System.Windows.Forms.DateTimePicker dtpOrderDate;
        private System.Windows.Forms.ComboBox cbStatus;
        private System.Windows.Forms.ComboBox cbCusID;
        private System.Windows.Forms.TextBox txtOID;
        private System.Windows.Forms.GroupBox grButton;
        private DsOrder DsOrder;
        private DsOrderTableAdapters.ordersTableAdapter ordersTableAdapter;
        private DsOrderTableAdapters.customersTableAdapter customersTableAdapter;
        private DsOrderTableAdapters.staffsTableAdapter staffsTableAdapter;
        private DsOrderTableAdapters.storesTableAdapter storesTableAdapter;
    }
}