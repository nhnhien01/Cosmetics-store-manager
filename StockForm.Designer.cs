
namespace Project_003
{
    partial class StockForm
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
            this.grPanel = new System.Windows.Forms.GroupBox();
            this.txtQuantity = new System.Windows.Forms.TextBox();
            this.txtProID = new System.Windows.Forms.TextBox();
            this.cbStore = new System.Windows.Forms.ComboBox();
            this.lbStoreID = new System.Windows.Forms.Label();
            this.lbProdcutID = new System.Windows.Forms.Label();
            this.lbQuantity = new System.Windows.Forms.Label();
            this.btReload = new System.Windows.Forms.Button();
            this.btDelete = new System.Windows.Forms.Button();
            this.btCancel = new System.Windows.Forms.Button();
            this.btSave = new System.Windows.Forms.Button();
            this.btEdit = new System.Windows.Forms.Button();
            this.btAdd = new System.Windows.Forms.Button();
            this.dtGridView = new System.Windows.Forms.DataGridView();
            this.lbStockForm = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.grButton = new System.Windows.Forms.GroupBox();
            this.grPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtGridView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.grButton.SuspendLayout();
            this.SuspendLayout();
            // 
            // grPanel
            // 
            this.grPanel.BackColor = System.Drawing.Color.PaleVioletRed;
            this.grPanel.Controls.Add(this.txtQuantity);
            this.grPanel.Controls.Add(this.txtProID);
            this.grPanel.Controls.Add(this.cbStore);
            this.grPanel.Controls.Add(this.lbStoreID);
            this.grPanel.Controls.Add(this.lbProdcutID);
            this.grPanel.Controls.Add(this.lbQuantity);
            this.grPanel.Location = new System.Drawing.Point(12, 63);
            this.grPanel.Name = "grPanel";
            this.grPanel.Size = new System.Drawing.Size(979, 180);
            this.grPanel.TabIndex = 90;
            this.grPanel.TabStop = false;
            // 
            // txtQuantity
            // 
            this.txtQuantity.Location = new System.Drawing.Point(118, 130);
            this.txtQuantity.Name = "txtQuantity";
            this.txtQuantity.Size = new System.Drawing.Size(378, 22);
            this.txtQuantity.TabIndex = 61;
            // 
            // txtProID
            // 
            this.txtProID.Location = new System.Drawing.Point(118, 75);
            this.txtProID.Name = "txtProID";
            this.txtProID.Size = new System.Drawing.Size(378, 22);
            this.txtProID.TabIndex = 60;
            this.txtProID.Leave += new System.EventHandler(this.txtProID_Leave);
            // 
            // cbStore
            // 
            this.cbStore.FormattingEnabled = true;
            this.cbStore.Location = new System.Drawing.Point(118, 16);
            this.cbStore.Name = "cbStore";
            this.cbStore.Size = new System.Drawing.Size(378, 24);
            this.cbStore.TabIndex = 59;
            this.cbStore.Leave += new System.EventHandler(this.cbStore_Leave);
            // 
            // lbStoreID
            // 
            this.lbStoreID.AutoSize = true;
            this.lbStoreID.BackColor = System.Drawing.Color.Pink;
            this.lbStoreID.Font = new System.Drawing.Font("VnTimes", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbStoreID.Location = new System.Drawing.Point(6, 18);
            this.lbStoreID.Name = "lbStoreID";
            this.lbStoreID.Size = new System.Drawing.Size(74, 22);
            this.lbStoreID.TabIndex = 56;
            this.lbStoreID.Text = "Store ID:";
            // 
            // lbProdcutID
            // 
            this.lbProdcutID.AutoSize = true;
            this.lbProdcutID.BackColor = System.Drawing.Color.Pink;
            this.lbProdcutID.Font = new System.Drawing.Font("VnTimes", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbProdcutID.Location = new System.Drawing.Point(6, 75);
            this.lbProdcutID.Name = "lbProdcutID";
            this.lbProdcutID.Size = new System.Drawing.Size(92, 22);
            this.lbProdcutID.TabIndex = 57;
            this.lbProdcutID.Text = "Product ID:";
            // 
            // lbQuantity
            // 
            this.lbQuantity.AutoSize = true;
            this.lbQuantity.BackColor = System.Drawing.Color.Pink;
            this.lbQuantity.Font = new System.Drawing.Font("VnTimes", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbQuantity.Location = new System.Drawing.Point(6, 128);
            this.lbQuantity.Name = "lbQuantity";
            this.lbQuantity.Size = new System.Drawing.Size(77, 22);
            this.lbQuantity.TabIndex = 58;
            this.lbQuantity.Text = "Quantity:";
            // 
            // btReload
            // 
            this.btReload.BackColor = System.Drawing.Color.DeepPink;
            this.btReload.Font = new System.Drawing.Font("Microsoft YaHei UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btReload.Location = new System.Drawing.Point(50, 363);
            this.btReload.Name = "btReload";
            this.btReload.Size = new System.Drawing.Size(105, 49);
            this.btReload.TabIndex = 89;
            this.btReload.Text = "Reload";
            this.btReload.UseVisualStyleBackColor = false;
            this.btReload.Click += new System.EventHandler(this.btReload_Click);
            // 
            // btDelete
            // 
            this.btDelete.BackColor = System.Drawing.Color.DeepPink;
            this.btDelete.Font = new System.Drawing.Font("Microsoft YaHei UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btDelete.Location = new System.Drawing.Point(50, 294);
            this.btDelete.Name = "btDelete";
            this.btDelete.Size = new System.Drawing.Size(105, 49);
            this.btDelete.TabIndex = 88;
            this.btDelete.Text = "Delete";
            this.btDelete.UseVisualStyleBackColor = false;
            this.btDelete.Click += new System.EventHandler(this.btDelete_Click);
            // 
            // btCancel
            // 
            this.btCancel.BackColor = System.Drawing.Color.DeepPink;
            this.btCancel.Font = new System.Drawing.Font("Microsoft YaHei UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btCancel.Location = new System.Drawing.Point(50, 226);
            this.btCancel.Name = "btCancel";
            this.btCancel.Size = new System.Drawing.Size(105, 49);
            this.btCancel.TabIndex = 87;
            this.btCancel.Text = "Cancel";
            this.btCancel.UseVisualStyleBackColor = false;
            this.btCancel.Click += new System.EventHandler(this.btCancel_Click);
            // 
            // btSave
            // 
            this.btSave.BackColor = System.Drawing.Color.DeepPink;
            this.btSave.Font = new System.Drawing.Font("Microsoft YaHei UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btSave.Location = new System.Drawing.Point(50, 158);
            this.btSave.Name = "btSave";
            this.btSave.Size = new System.Drawing.Size(105, 49);
            this.btSave.TabIndex = 86;
            this.btSave.Text = "Save";
            this.btSave.UseVisualStyleBackColor = false;
            this.btSave.Click += new System.EventHandler(this.btSave_Click);
            // 
            // btEdit
            // 
            this.btEdit.BackColor = System.Drawing.Color.DeepPink;
            this.btEdit.Font = new System.Drawing.Font("Microsoft YaHei UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btEdit.Location = new System.Drawing.Point(50, 90);
            this.btEdit.Name = "btEdit";
            this.btEdit.Size = new System.Drawing.Size(105, 49);
            this.btEdit.TabIndex = 85;
            this.btEdit.Text = "Edit";
            this.btEdit.UseVisualStyleBackColor = false;
            this.btEdit.Click += new System.EventHandler(this.btEdit_Click);
            // 
            // btAdd
            // 
            this.btAdd.BackColor = System.Drawing.Color.DeepPink;
            this.btAdd.Font = new System.Drawing.Font("Microsoft YaHei UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btAdd.Location = new System.Drawing.Point(50, 21);
            this.btAdd.Name = "btAdd";
            this.btAdd.Size = new System.Drawing.Size(105, 49);
            this.btAdd.TabIndex = 84;
            this.btAdd.Text = "Add";
            this.btAdd.UseVisualStyleBackColor = false;
            this.btAdd.Click += new System.EventHandler(this.btAdd_Click);
            // 
            // dtGridView
            // 
            this.dtGridView.BackgroundColor = System.Drawing.Color.Pink;
            this.dtGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtGridView.GridColor = System.Drawing.Color.OldLace;
            this.dtGridView.Location = new System.Drawing.Point(12, 249);
            this.dtGridView.Name = "dtGridView";
            this.dtGridView.RowHeadersWidth = 51;
            this.dtGridView.RowTemplate.Height = 24;
            this.dtGridView.Size = new System.Drawing.Size(768, 418);
            this.dtGridView.TabIndex = 83;
            this.dtGridView.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dtGridView_CellClick);
            // 
            // lbStockForm
            // 
            this.lbStockForm.AutoSize = true;
            this.lbStockForm.BackColor = System.Drawing.Color.LightPink;
            this.lbStockForm.Font = new System.Drawing.Font("Perpetua Titling MT", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbStockForm.Location = new System.Drawing.Point(323, 7);
            this.lbStockForm.Name = "lbStockForm";
            this.lbStockForm.Size = new System.Drawing.Size(387, 41);
            this.lbStockForm.TabIndex = 82;
            this.lbStockForm.Text = "Update Stock Form";
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.LightPink;
            this.pictureBox1.Image = global::Project_003.Properties.Resources.d3326b3e67a60d7b86cc2a6f8ca577df;
            this.pictureBox1.Location = new System.Drawing.Point(3, -1);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(1002, 684);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 81;
            this.pictureBox1.TabStop = false;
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
            this.grButton.Location = new System.Drawing.Point(786, 249);
            this.grButton.Name = "grButton";
            this.grButton.Size = new System.Drawing.Size(205, 418);
            this.grButton.TabIndex = 91;
            this.grButton.TabStop = false;
            // 
            // StockForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1003, 679);
            this.Controls.Add(this.grButton);
            this.Controls.Add(this.grPanel);
            this.Controls.Add(this.dtGridView);
            this.Controls.Add(this.lbStockForm);
            this.Controls.Add(this.pictureBox1);
            this.Name = "StockForm";
            this.Text = "StockForm";
            this.Load += new System.EventHandler(this.StockForm_Load);
            this.grPanel.ResumeLayout(false);
            this.grPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtGridView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.grButton.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox grPanel;
        private System.Windows.Forms.Label lbStoreID;
        private System.Windows.Forms.Label lbProdcutID;
        private System.Windows.Forms.Label lbQuantity;
        private System.Windows.Forms.Button btReload;
        private System.Windows.Forms.Button btDelete;
        private System.Windows.Forms.Button btCancel;
        private System.Windows.Forms.Button btSave;
        private System.Windows.Forms.Button btEdit;
        private System.Windows.Forms.Button btAdd;
        private System.Windows.Forms.DataGridView dtGridView;
        private System.Windows.Forms.Label lbStockForm;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.TextBox txtQuantity;
        private System.Windows.Forms.TextBox txtProID;
        private System.Windows.Forms.ComboBox cbStore;
        private System.Windows.Forms.GroupBox grButton;
    }
}