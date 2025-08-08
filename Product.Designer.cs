
namespace Project_003
{
    partial class Product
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
            this.lbProductForm = new System.Windows.Forms.Label();
            this.lbProductID = new System.Windows.Forms.Label();
            this.lbProductName = new System.Windows.Forms.Label();
            this.dtGridView = new System.Windows.Forms.DataGridView();
            this.btAdd = new System.Windows.Forms.Button();
            this.btEdit = new System.Windows.Forms.Button();
            this.btSave = new System.Windows.Forms.Button();
            this.btCancel = new System.Windows.Forms.Button();
            this.btDelete = new System.Windows.Forms.Button();
            this.btReload = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.grPanel = new System.Windows.Forms.GroupBox();
            this.txtPrice = new System.Windows.Forms.TextBox();
            this.txtYear = new System.Windows.Forms.TextBox();
            this.lbPrice = new System.Windows.Forms.Label();
            this.lbModelYear = new System.Windows.Forms.Label();
            this.lbBrandID = new System.Windows.Forms.Label();
            this.lbCategoryID = new System.Windows.Forms.Label();
            this.cbBraID = new System.Windows.Forms.ComboBox();
            this.cbCaID = new System.Windows.Forms.ComboBox();
            this.txtProName = new System.Windows.Forms.TextBox();
            this.txtProID = new System.Windows.Forms.TextBox();
            this.grButton = new System.Windows.Forms.GroupBox();
            ((System.ComponentModel.ISupportInitialize)(this.dtGridView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.grPanel.SuspendLayout();
            this.grButton.SuspendLayout();
            this.SuspendLayout();
            // 
            // lbProductForm
            // 
            this.lbProductForm.AutoSize = true;
            this.lbProductForm.BackColor = System.Drawing.Color.LightPink;
            this.lbProductForm.Font = new System.Drawing.Font("Perpetua Titling MT", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbProductForm.Location = new System.Drawing.Point(340, 9);
            this.lbProductForm.Name = "lbProductForm";
            this.lbProductForm.Size = new System.Drawing.Size(338, 41);
            this.lbProductForm.TabIndex = 2;
            this.lbProductForm.Text = "List Of Products";
            // 
            // lbProductID
            // 
            this.lbProductID.AutoSize = true;
            this.lbProductID.BackColor = System.Drawing.Color.Pink;
            this.lbProductID.Font = new System.Drawing.Font("VnTimes", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbProductID.Location = new System.Drawing.Point(6, 18);
            this.lbProductID.Name = "lbProductID";
            this.lbProductID.Size = new System.Drawing.Size(92, 22);
            this.lbProductID.TabIndex = 3;
            this.lbProductID.Text = "Product ID:";
            // 
            // lbProductName
            // 
            this.lbProductName.AutoSize = true;
            this.lbProductName.BackColor = System.Drawing.Color.Pink;
            this.lbProductName.Font = new System.Drawing.Font("VnTimes", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbProductName.Location = new System.Drawing.Point(6, 72);
            this.lbProductName.Name = "lbProductName";
            this.lbProductName.Size = new System.Drawing.Size(115, 22);
            this.lbProductName.TabIndex = 4;
            this.lbProductName.Text = "Product Name:";
            // 
            // dtGridView
            // 
            this.dtGridView.BackgroundColor = System.Drawing.Color.Pink;
            this.dtGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtGridView.GridColor = System.Drawing.Color.OldLace;
            this.dtGridView.Location = new System.Drawing.Point(-2, 248);
            this.dtGridView.Name = "dtGridView";
            this.dtGridView.RowHeadersWidth = 51;
            this.dtGridView.RowTemplate.Height = 24;
            this.dtGridView.Size = new System.Drawing.Size(804, 419);
            this.dtGridView.TabIndex = 10;
            this.dtGridView.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dtGridView_CellClick);
            // 
            // btAdd
            // 
            this.btAdd.BackColor = System.Drawing.Color.DeepPink;
            this.btAdd.Font = new System.Drawing.Font("Microsoft YaHei UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btAdd.Location = new System.Drawing.Point(45, 21);
            this.btAdd.Name = "btAdd";
            this.btAdd.Size = new System.Drawing.Size(105, 49);
            this.btAdd.TabIndex = 17;
            this.btAdd.Text = "Add";
            this.btAdd.UseVisualStyleBackColor = false;
            this.btAdd.Click += new System.EventHandler(this.btAdd_Click);
            // 
            // btEdit
            // 
            this.btEdit.BackColor = System.Drawing.Color.DeepPink;
            this.btEdit.Font = new System.Drawing.Font("Microsoft YaHei UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btEdit.Location = new System.Drawing.Point(45, 93);
            this.btEdit.Name = "btEdit";
            this.btEdit.Size = new System.Drawing.Size(105, 49);
            this.btEdit.TabIndex = 18;
            this.btEdit.Text = "Edit";
            this.btEdit.UseVisualStyleBackColor = false;
            this.btEdit.Click += new System.EventHandler(this.btEdit_Click);
            // 
            // btSave
            // 
            this.btSave.BackColor = System.Drawing.Color.DeepPink;
            this.btSave.Font = new System.Drawing.Font("Microsoft YaHei UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btSave.Location = new System.Drawing.Point(45, 148);
            this.btSave.Name = "btSave";
            this.btSave.Size = new System.Drawing.Size(105, 49);
            this.btSave.TabIndex = 19;
            this.btSave.Text = "Save";
            this.btSave.UseVisualStyleBackColor = false;
            this.btSave.Click += new System.EventHandler(this.btSave_Click);
            // 
            // btCancel
            // 
            this.btCancel.BackColor = System.Drawing.Color.DeepPink;
            this.btCancel.Font = new System.Drawing.Font("Microsoft YaHei UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btCancel.Location = new System.Drawing.Point(45, 218);
            this.btCancel.Name = "btCancel";
            this.btCancel.Size = new System.Drawing.Size(105, 49);
            this.btCancel.TabIndex = 20;
            this.btCancel.Text = "Cancel";
            this.btCancel.UseVisualStyleBackColor = false;
            this.btCancel.Click += new System.EventHandler(this.btCancel_Click);
            // 
            // btDelete
            // 
            this.btDelete.BackColor = System.Drawing.Color.DeepPink;
            this.btDelete.Font = new System.Drawing.Font("Microsoft YaHei UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btDelete.Location = new System.Drawing.Point(45, 286);
            this.btDelete.Name = "btDelete";
            this.btDelete.Size = new System.Drawing.Size(105, 49);
            this.btDelete.TabIndex = 21;
            this.btDelete.Text = "Delete";
            this.btDelete.UseVisualStyleBackColor = false;
            this.btDelete.Click += new System.EventHandler(this.btDelete_Click);
            // 
            // btReload
            // 
            this.btReload.BackColor = System.Drawing.Color.DeepPink;
            this.btReload.Font = new System.Drawing.Font("Microsoft YaHei UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btReload.Location = new System.Drawing.Point(45, 354);
            this.btReload.Name = "btReload";
            this.btReload.Size = new System.Drawing.Size(105, 49);
            this.btReload.TabIndex = 22;
            this.btReload.Text = "Reload";
            this.btReload.UseVisualStyleBackColor = false;
            this.btReload.Click += new System.EventHandler(this.btReload_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.LightPink;
            this.pictureBox1.Image = global::Project_003.Properties.Resources.d3326b3e67a60d7b86cc2a6f8ca577df;
            this.pictureBox1.Location = new System.Drawing.Point(-2, -3);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(1008, 686);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 1;
            this.pictureBox1.TabStop = false;
            // 
            // grPanel
            // 
            this.grPanel.BackColor = System.Drawing.Color.PaleVioletRed;
            this.grPanel.Controls.Add(this.txtPrice);
            this.grPanel.Controls.Add(this.txtYear);
            this.grPanel.Controls.Add(this.lbPrice);
            this.grPanel.Controls.Add(this.lbModelYear);
            this.grPanel.Controls.Add(this.lbBrandID);
            this.grPanel.Controls.Add(this.lbCategoryID);
            this.grPanel.Controls.Add(this.cbBraID);
            this.grPanel.Controls.Add(this.cbCaID);
            this.grPanel.Controls.Add(this.txtProName);
            this.grPanel.Controls.Add(this.txtProID);
            this.grPanel.Controls.Add(this.lbProductID);
            this.grPanel.Controls.Add(this.lbProductName);
            this.grPanel.Location = new System.Drawing.Point(-2, 60);
            this.grPanel.Name = "grPanel";
            this.grPanel.Size = new System.Drawing.Size(1008, 182);
            this.grPanel.TabIndex = 23;
            this.grPanel.TabStop = false;
            // 
            // txtPrice
            // 
            this.txtPrice.Location = new System.Drawing.Point(626, 127);
            this.txtPrice.Name = "txtPrice";
            this.txtPrice.Size = new System.Drawing.Size(362, 22);
            this.txtPrice.TabIndex = 18;
            // 
            // txtYear
            // 
            this.txtYear.Location = new System.Drawing.Point(626, 74);
            this.txtYear.Name = "txtYear";
            this.txtYear.Size = new System.Drawing.Size(362, 22);
            this.txtYear.TabIndex = 17;
            // 
            // lbPrice
            // 
            this.lbPrice.AutoSize = true;
            this.lbPrice.BackColor = System.Drawing.Color.Pink;
            this.lbPrice.Font = new System.Drawing.Font("VnTimes", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbPrice.Location = new System.Drawing.Point(511, 125);
            this.lbPrice.Name = "lbPrice";
            this.lbPrice.Size = new System.Drawing.Size(82, 22);
            this.lbPrice.TabIndex = 16;
            this.lbPrice.Text = "List Price:";
            // 
            // lbModelYear
            // 
            this.lbModelYear.AutoSize = true;
            this.lbModelYear.BackColor = System.Drawing.Color.Pink;
            this.lbModelYear.Font = new System.Drawing.Font("VnTimes", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbModelYear.Location = new System.Drawing.Point(513, 70);
            this.lbModelYear.Name = "lbModelYear";
            this.lbModelYear.Size = new System.Drawing.Size(99, 22);
            this.lbModelYear.TabIndex = 15;
            this.lbModelYear.Text = "Model Year:";
            // 
            // lbBrandID
            // 
            this.lbBrandID.AutoSize = true;
            this.lbBrandID.BackColor = System.Drawing.Color.Pink;
            this.lbBrandID.Font = new System.Drawing.Font("VnTimes", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbBrandID.Location = new System.Drawing.Point(513, 23);
            this.lbBrandID.Name = "lbBrandID";
            this.lbBrandID.Size = new System.Drawing.Size(80, 22);
            this.lbBrandID.TabIndex = 14;
            this.lbBrandID.Text = "Brand ID:";
            // 
            // lbCategoryID
            // 
            this.lbCategoryID.AutoSize = true;
            this.lbCategoryID.BackColor = System.Drawing.Color.Pink;
            this.lbCategoryID.Font = new System.Drawing.Font("VnTimes", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbCategoryID.Location = new System.Drawing.Point(6, 123);
            this.lbCategoryID.Name = "lbCategoryID";
            this.lbCategoryID.Size = new System.Drawing.Size(102, 22);
            this.lbCategoryID.TabIndex = 13;
            this.lbCategoryID.Text = "Category ID:";
            // 
            // cbBraID
            // 
            this.cbBraID.FormattingEnabled = true;
            this.cbBraID.Location = new System.Drawing.Point(626, 21);
            this.cbBraID.Name = "cbBraID";
            this.cbBraID.Size = new System.Drawing.Size(362, 24);
            this.cbBraID.TabIndex = 12;
            this.cbBraID.SelectedIndexChanged += new System.EventHandler(this.comboBox2_SelectedIndexChanged);
            // 
            // cbCaID
            // 
            this.cbCaID.FormattingEnabled = true;
            this.cbCaID.Location = new System.Drawing.Point(127, 125);
            this.cbCaID.Name = "cbCaID";
            this.cbCaID.Size = new System.Drawing.Size(319, 24);
            this.cbCaID.TabIndex = 11;
            // 
            // txtProName
            // 
            this.txtProName.Location = new System.Drawing.Point(127, 72);
            this.txtProName.Name = "txtProName";
            this.txtProName.Size = new System.Drawing.Size(319, 22);
            this.txtProName.TabIndex = 10;
            this.txtProName.Leave += new System.EventHandler(this.txtProName_Leave);
            // 
            // txtProID
            // 
            this.txtProID.Location = new System.Drawing.Point(126, 21);
            this.txtProID.Name = "txtProID";
            this.txtProID.Size = new System.Drawing.Size(320, 22);
            this.txtProID.TabIndex = 9;
            this.txtProID.TextChanged += new System.EventHandler(this.txtProID_TextChanged);
            this.txtProID.Leave += new System.EventHandler(this.txtProID_Leave);
            // 
            // grButton
            // 
            this.grButton.BackColor = System.Drawing.Color.PaleVioletRed;
            this.grButton.Controls.Add(this.btAdd);
            this.grButton.Controls.Add(this.btEdit);
            this.grButton.Controls.Add(this.btReload);
            this.grButton.Controls.Add(this.btSave);
            this.grButton.Controls.Add(this.btDelete);
            this.grButton.Controls.Add(this.btCancel);
            this.grButton.Location = new System.Drawing.Point(808, 248);
            this.grButton.Name = "grButton";
            this.grButton.Size = new System.Drawing.Size(192, 419);
            this.grButton.TabIndex = 24;
            this.grButton.TabStop = false;
            // 
            // Product
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1003, 679);
            this.Controls.Add(this.grButton);
            this.Controls.Add(this.grPanel);
            this.Controls.Add(this.dtGridView);
            this.Controls.Add(this.lbProductForm);
            this.Controls.Add(this.pictureBox1);
            this.Name = "Product";
            this.Text = "ProductForm";
            this.Load += new System.EventHandler(this.Product_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dtGridView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.grPanel.ResumeLayout(false);
            this.grPanel.PerformLayout();
            this.grButton.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label lbProductForm;
        private System.Windows.Forms.Label lbProductID;
        private System.Windows.Forms.Label lbProductName;
        private System.Windows.Forms.DataGridView dtGridView;
        private System.Windows.Forms.Button btAdd;
        private System.Windows.Forms.Button btEdit;
        private System.Windows.Forms.Button btSave;
        private System.Windows.Forms.Button btCancel;
        private System.Windows.Forms.Button btDelete;
        private System.Windows.Forms.Button btReload;
        private System.Windows.Forms.GroupBox grPanel;
        private System.Windows.Forms.Label lbPrice;
        private System.Windows.Forms.Label lbModelYear;
        private System.Windows.Forms.Label lbBrandID;
        private System.Windows.Forms.Label lbCategoryID;
        private System.Windows.Forms.ComboBox cbBraID;
        private System.Windows.Forms.ComboBox cbCaID;
        private System.Windows.Forms.TextBox txtProName;
        private System.Windows.Forms.TextBox txtProID;
        private System.Windows.Forms.GroupBox grButton;
        private System.Windows.Forms.TextBox txtPrice;
        private System.Windows.Forms.TextBox txtYear;
    }
}

