
namespace Project_003
{
    partial class OrderIterm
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
            this.grButton = new System.Windows.Forms.GroupBox();
            this.btAdd = new System.Windows.Forms.Button();
            this.btReload = new System.Windows.Forms.Button();
            this.btEdit = new System.Windows.Forms.Button();
            this.btSave = new System.Windows.Forms.Button();
            this.btCancel = new System.Windows.Forms.Button();
            this.btDelete = new System.Windows.Forms.Button();
            this.grPanel = new System.Windows.Forms.GroupBox();
            this.cbProID = new System.Windows.Forms.ComboBox();
            this.cbOID = new System.Windows.Forms.ComboBox();
            this.txtDiscount = new System.Windows.Forms.TextBox();
            this.txtPrice = new System.Windows.Forms.TextBox();
            this.txtQuantity = new System.Windows.Forms.TextBox();
            this.lbDiscount = new System.Windows.Forms.Label();
            this.lbPrice = new System.Windows.Forms.Label();
            this.lbQuantity = new System.Windows.Forms.Label();
            this.lbProID = new System.Windows.Forms.Label();
            this.lbOrderID = new System.Windows.Forms.Label();
            this.lbOrder = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.dtGridView = new System.Windows.Forms.DataGridView();
            this.DsProduct = new Project_003.DsProduct();
            this.productsTableAdapter = new Project_003.DsProductTableAdapters.productsTableAdapter();
            this.ordersTableAdapter = new Project_003.DsOrderTableAdapters.ordersTableAdapter();
            this.DsOrder = new Project_003.DsOrder();
            this.grButton.SuspendLayout();
            this.grPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtGridView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.DsProduct)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.DsOrder)).BeginInit();
            this.SuspendLayout();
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
            this.grButton.Location = new System.Drawing.Point(790, 241);
            this.grButton.Name = "grButton";
            this.grButton.Size = new System.Drawing.Size(220, 437);
            this.grButton.TabIndex = 87;
            this.grButton.TabStop = false;
            // 
            // btAdd
            // 
            this.btAdd.BackColor = System.Drawing.Color.DeepPink;
            this.btAdd.Font = new System.Drawing.Font("Microsoft YaHei UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btAdd.Location = new System.Drawing.Point(55, 21);
            this.btAdd.Name = "btAdd";
            this.btAdd.Size = new System.Drawing.Size(105, 47);
            this.btAdd.TabIndex = 65;
            this.btAdd.Text = "Add";
            this.btAdd.UseVisualStyleBackColor = false;
            this.btAdd.Click += new System.EventHandler(this.btAdd_Click);
            // 
            // btReload
            // 
            this.btReload.BackColor = System.Drawing.Color.DeepPink;
            this.btReload.Font = new System.Drawing.Font("Microsoft YaHei UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btReload.Location = new System.Drawing.Point(55, 379);
            this.btReload.Name = "btReload";
            this.btReload.Size = new System.Drawing.Size(105, 47);
            this.btReload.TabIndex = 70;
            this.btReload.Text = "Reload";
            this.btReload.UseVisualStyleBackColor = false;
            this.btReload.Click += new System.EventHandler(this.btReload_Click);
            // 
            // btEdit
            // 
            this.btEdit.BackColor = System.Drawing.Color.DeepPink;
            this.btEdit.Font = new System.Drawing.Font("Microsoft YaHei UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btEdit.Location = new System.Drawing.Point(55, 95);
            this.btEdit.Name = "btEdit";
            this.btEdit.Size = new System.Drawing.Size(105, 47);
            this.btEdit.TabIndex = 66;
            this.btEdit.Text = "Edit";
            this.btEdit.UseVisualStyleBackColor = false;
            this.btEdit.Click += new System.EventHandler(this.btEdit_Click);
            // 
            // btSave
            // 
            this.btSave.BackColor = System.Drawing.Color.DeepPink;
            this.btSave.Font = new System.Drawing.Font("Microsoft YaHei UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btSave.Location = new System.Drawing.Point(55, 165);
            this.btSave.Name = "btSave";
            this.btSave.Size = new System.Drawing.Size(105, 47);
            this.btSave.TabIndex = 67;
            this.btSave.Text = "Save";
            this.btSave.UseVisualStyleBackColor = false;
            this.btSave.Click += new System.EventHandler(this.btSave_Click);
            // 
            // btCancel
            // 
            this.btCancel.BackColor = System.Drawing.Color.DeepPink;
            this.btCancel.Font = new System.Drawing.Font("Microsoft YaHei UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btCancel.Location = new System.Drawing.Point(55, 237);
            this.btCancel.Name = "btCancel";
            this.btCancel.Size = new System.Drawing.Size(105, 47);
            this.btCancel.TabIndex = 68;
            this.btCancel.Text = "Cancel";
            this.btCancel.UseVisualStyleBackColor = false;
            this.btCancel.Click += new System.EventHandler(this.btCancel_Click);
            // 
            // btDelete
            // 
            this.btDelete.BackColor = System.Drawing.Color.DeepPink;
            this.btDelete.Font = new System.Drawing.Font("Microsoft YaHei UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btDelete.Location = new System.Drawing.Point(55, 308);
            this.btDelete.Name = "btDelete";
            this.btDelete.Size = new System.Drawing.Size(105, 47);
            this.btDelete.TabIndex = 69;
            this.btDelete.Text = "Delete";
            this.btDelete.UseVisualStyleBackColor = false;
            this.btDelete.Click += new System.EventHandler(this.btDelete_Click);
            // 
            // grPanel
            // 
            this.grPanel.BackColor = System.Drawing.Color.PaleVioletRed;
            this.grPanel.Controls.Add(this.cbProID);
            this.grPanel.Controls.Add(this.cbOID);
            this.grPanel.Controls.Add(this.txtDiscount);
            this.grPanel.Controls.Add(this.txtPrice);
            this.grPanel.Controls.Add(this.txtQuantity);
            this.grPanel.Controls.Add(this.lbDiscount);
            this.grPanel.Controls.Add(this.lbPrice);
            this.grPanel.Controls.Add(this.lbQuantity);
            this.grPanel.Controls.Add(this.lbProID);
            this.grPanel.Controls.Add(this.lbOrderID);
            this.grPanel.Location = new System.Drawing.Point(-3, 65);
            this.grPanel.Name = "grPanel";
            this.grPanel.Size = new System.Drawing.Size(1013, 162);
            this.grPanel.TabIndex = 86;
            this.grPanel.TabStop = false;
            // 
            // cbProID
            // 
            this.cbProID.FormattingEnabled = true;
            this.cbProID.Location = new System.Drawing.Point(109, 72);
            this.cbProID.Name = "cbProID";
            this.cbProID.Size = new System.Drawing.Size(281, 24);
            this.cbProID.TabIndex = 70;
            this.cbProID.Leave += new System.EventHandler(this.cbProID_Leave);
            // 
            // cbOID
            // 
            this.cbOID.FormattingEnabled = true;
            this.cbOID.Location = new System.Drawing.Point(109, 16);
            this.cbOID.Name = "cbOID";
            this.cbOID.Size = new System.Drawing.Size(281, 24);
            this.cbOID.TabIndex = 69;
            this.cbOID.Leave += new System.EventHandler(this.cbOID_Leave);
            // 
            // txtDiscount
            // 
            this.txtDiscount.Location = new System.Drawing.Point(549, 72);
            this.txtDiscount.Name = "txtDiscount";
            this.txtDiscount.Size = new System.Drawing.Size(259, 22);
            this.txtDiscount.TabIndex = 68;
            // 
            // txtPrice
            // 
            this.txtPrice.Location = new System.Drawing.Point(521, 18);
            this.txtPrice.Name = "txtPrice";
            this.txtPrice.Size = new System.Drawing.Size(281, 22);
            this.txtPrice.TabIndex = 67;
            // 
            // txtQuantity
            // 
            this.txtQuantity.Location = new System.Drawing.Point(109, 121);
            this.txtQuantity.Name = "txtQuantity";
            this.txtQuantity.Size = new System.Drawing.Size(281, 22);
            this.txtQuantity.TabIndex = 66;
            // 
            // lbDiscount
            // 
            this.lbDiscount.AutoSize = true;
            this.lbDiscount.BackColor = System.Drawing.Color.Pink;
            this.lbDiscount.Font = new System.Drawing.Font("VnTimes", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbDiscount.Location = new System.Drawing.Point(450, 70);
            this.lbDiscount.Name = "lbDiscount";
            this.lbDiscount.Size = new System.Drawing.Size(79, 22);
            this.lbDiscount.TabIndex = 62;
            this.lbDiscount.Text = "Discount:";
            // 
            // lbPrice
            // 
            this.lbPrice.AutoSize = true;
            this.lbPrice.BackColor = System.Drawing.Color.Pink;
            this.lbPrice.Font = new System.Drawing.Font("VnTimes", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbPrice.Location = new System.Drawing.Point(450, 18);
            this.lbPrice.Name = "lbPrice";
            this.lbPrice.Size = new System.Drawing.Size(51, 22);
            this.lbPrice.TabIndex = 61;
            this.lbPrice.Text = "Price:";
            // 
            // lbQuantity
            // 
            this.lbQuantity.AutoSize = true;
            this.lbQuantity.BackColor = System.Drawing.Color.Pink;
            this.lbQuantity.Font = new System.Drawing.Font("VnTimes", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbQuantity.Location = new System.Drawing.Point(7, 121);
            this.lbQuantity.Name = "lbQuantity";
            this.lbQuantity.Size = new System.Drawing.Size(77, 22);
            this.lbQuantity.TabIndex = 60;
            this.lbQuantity.Text = "Quantity:";
            // 
            // lbProID
            // 
            this.lbProID.AutoSize = true;
            this.lbProID.BackColor = System.Drawing.Color.Pink;
            this.lbProID.Font = new System.Drawing.Font("VnTimes", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbProID.Location = new System.Drawing.Point(6, 70);
            this.lbProID.Name = "lbProID";
            this.lbProID.Size = new System.Drawing.Size(92, 22);
            this.lbProID.TabIndex = 59;
            this.lbProID.Text = "Product ID:";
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
            this.lbOrder.Location = new System.Drawing.Point(305, 21);
            this.lbOrder.Name = "lbOrder";
            this.lbOrder.Size = new System.Drawing.Size(375, 41);
            this.lbOrder.TabIndex = 84;
            this.lbOrder.Text = "List Of Order Items";
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.LightPink;
            this.pictureBox1.Image = global::Project_003.Properties.Resources.d3326b3e67a60d7b86cc2a6f8ca577df;
            this.pictureBox1.Location = new System.Drawing.Point(-3, -2);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(1007, 680);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 83;
            this.pictureBox1.TabStop = false;
            // 
            // dtGridView
            // 
            this.dtGridView.BackgroundColor = System.Drawing.Color.Pink;
            this.dtGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtGridView.Location = new System.Drawing.Point(-3, 241);
            this.dtGridView.Name = "dtGridView";
            this.dtGridView.RowHeadersWidth = 51;
            this.dtGridView.RowTemplate.Height = 24;
            this.dtGridView.Size = new System.Drawing.Size(787, 437);
            this.dtGridView.TabIndex = 88;
            this.dtGridView.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dtGridView_CellClick);
            // 
            // DsProduct
            // 
            this.DsProduct.DataSetName = "DsProduct";
            this.DsProduct.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // productsTableAdapter
            // 
            this.productsTableAdapter.ClearBeforeFill = true;
            // 
            // ordersTableAdapter
            // 
            this.ordersTableAdapter.ClearBeforeFill = true;
            // 
            // DsOrder
            // 
            this.DsOrder.DataSetName = "DsOrder";
            this.DsOrder.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // OrderIterm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1003, 679);
            this.Controls.Add(this.dtGridView);
            this.Controls.Add(this.grButton);
            this.Controls.Add(this.grPanel);
            this.Controls.Add(this.lbOrder);
            this.Controls.Add(this.pictureBox1);
            this.Name = "OrderIterm";
            this.Text = "OderIterm";
            this.Load += new System.EventHandler(this.OderIterm_Load);
            this.grButton.ResumeLayout(false);
            this.grPanel.ResumeLayout(false);
            this.grPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtGridView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.DsProduct)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.DsOrder)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox grButton;
        private System.Windows.Forms.Button btAdd;
        private System.Windows.Forms.Button btReload;
        private System.Windows.Forms.Button btEdit;
        private System.Windows.Forms.Button btSave;
        private System.Windows.Forms.Button btCancel;
        private System.Windows.Forms.Button btDelete;
        private System.Windows.Forms.GroupBox grPanel;
        private System.Windows.Forms.Label lbOrderID;
        private System.Windows.Forms.Label lbOrder;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.DataGridView dtGridView;
        private System.Windows.Forms.TextBox txtDiscount;
        private System.Windows.Forms.TextBox txtPrice;
        private System.Windows.Forms.TextBox txtQuantity;
        private System.Windows.Forms.Label lbDiscount;
        private System.Windows.Forms.Label lbPrice;
        private System.Windows.Forms.Label lbQuantity;
        private System.Windows.Forms.Label lbProID;
        private System.Windows.Forms.ComboBox cbProID;
        private System.Windows.Forms.ComboBox cbOID;
        private DsProduct DsProduct;
        private DsOrderTableAdapters.ordersTableAdapter ordersTableAdapter;
        private DsProductTableAdapters.productsTableAdapter productsTableAdapter;
        private DsOrder DsOrder;
    }
}