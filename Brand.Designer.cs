
namespace Project_003
{
    partial class BrandForm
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
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.btAdd = new System.Windows.Forms.Button();
            this.btReload = new System.Windows.Forms.Button();
            this.btDelete = new System.Windows.Forms.Button();
            this.btCancel = new System.Windows.Forms.Button();
            this.btSave = new System.Windows.Forms.Button();
            this.btEdit = new System.Windows.Forms.Button();
            this.dtGridView = new System.Windows.Forms.DataGridView();
            this.lbBrandName = new System.Windows.Forms.Label();
            this.lbBrandID = new System.Windows.Forms.Label();
            this.lbBrandForm = new System.Windows.Forms.Label();
            this.grPanel = new System.Windows.Forms.GroupBox();
            this.txtBraName = new System.Windows.Forms.TextBox();
            this.txtBraID = new System.Windows.Forms.TextBox();
            this.grButton = new System.Windows.Forms.GroupBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtGridView)).BeginInit();
            this.grPanel.SuspendLayout();
            this.grButton.SuspendLayout();
            this.SuspendLayout();
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::Project_003.Properties.Resources.d3326b3e67a60d7b86cc2a6f8ca577df;
            this.pictureBox1.Location = new System.Drawing.Point(-5, -3);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(1015, 683);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // btAdd
            // 
            this.btAdd.BackColor = System.Drawing.Color.DeepPink;
            this.btAdd.Font = new System.Drawing.Font("Microsoft YaHei UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btAdd.Location = new System.Drawing.Point(51, 21);
            this.btAdd.Name = "btAdd";
            this.btAdd.Size = new System.Drawing.Size(105, 49);
            this.btAdd.TabIndex = 18;
            this.btAdd.Text = "Add";
            this.btAdd.UseVisualStyleBackColor = false;
            this.btAdd.Click += new System.EventHandler(this.btAdd_Click);
            // 
            // btReload
            // 
            this.btReload.BackColor = System.Drawing.Color.DeepPink;
            this.btReload.Font = new System.Drawing.Font("Microsoft YaHei UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btReload.Location = new System.Drawing.Point(51, 371);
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
            this.btDelete.Location = new System.Drawing.Point(51, 305);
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
            this.btCancel.Location = new System.Drawing.Point(51, 232);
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
            this.btSave.Location = new System.Drawing.Point(51, 163);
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
            this.btEdit.Location = new System.Drawing.Point(51, 93);
            this.btEdit.Name = "btEdit";
            this.btEdit.Size = new System.Drawing.Size(105, 49);
            this.btEdit.TabIndex = 39;
            this.btEdit.Text = "Edit";
            this.btEdit.UseVisualStyleBackColor = false;
            this.btEdit.Click += new System.EventHandler(this.btEdit_Click);
            // 
            // dtGridView
            // 
            this.dtGridView.BackgroundColor = System.Drawing.Color.Pink;
            this.dtGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtGridView.GridColor = System.Drawing.Color.OldLace;
            this.dtGridView.Location = new System.Drawing.Point(10, 224);
            this.dtGridView.Name = "dtGridView";
            this.dtGridView.RowHeadersWidth = 51;
            this.dtGridView.RowTemplate.Height = 24;
            this.dtGridView.Size = new System.Drawing.Size(789, 437);
            this.dtGridView.TabIndex = 31;
            this.dtGridView.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dtGridView_CellClick);
            // 
            // lbBrandName
            // 
            this.lbBrandName.AutoSize = true;
            this.lbBrandName.BackColor = System.Drawing.Color.Pink;
            this.lbBrandName.Font = new System.Drawing.Font("VnTimes", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbBrandName.Location = new System.Drawing.Point(14, 82);
            this.lbBrandName.Name = "lbBrandName";
            this.lbBrandName.Size = new System.Drawing.Size(103, 22);
            this.lbBrandName.TabIndex = 26;
            this.lbBrandName.Text = "Brand Name:";
            // 
            // lbBrandID
            // 
            this.lbBrandID.AutoSize = true;
            this.lbBrandID.BackColor = System.Drawing.Color.Pink;
            this.lbBrandID.Font = new System.Drawing.Font("VnTimes", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbBrandID.Location = new System.Drawing.Point(14, 18);
            this.lbBrandID.Name = "lbBrandID";
            this.lbBrandID.Size = new System.Drawing.Size(80, 22);
            this.lbBrandID.TabIndex = 25;
            this.lbBrandID.Text = "Brand ID:";
            // 
            // lbBrandForm
            // 
            this.lbBrandForm.AutoSize = true;
            this.lbBrandForm.BackColor = System.Drawing.Color.LightPink;
            this.lbBrandForm.Font = new System.Drawing.Font("Perpetua Titling MT", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbBrandForm.Location = new System.Drawing.Point(361, 9);
            this.lbBrandForm.Name = "lbBrandForm";
            this.lbBrandForm.Size = new System.Drawing.Size(271, 41);
            this.lbBrandForm.TabIndex = 24;
            this.lbBrandForm.Text = "List Of Brand";
            this.lbBrandForm.Click += new System.EventHandler(this.label1_Click);
            // 
            // grPanel
            // 
            this.grPanel.BackColor = System.Drawing.Color.PaleVioletRed;
            this.grPanel.Controls.Add(this.txtBraName);
            this.grPanel.Controls.Add(this.txtBraID);
            this.grPanel.Controls.Add(this.lbBrandID);
            this.grPanel.Controls.Add(this.lbBrandName);
            this.grPanel.Location = new System.Drawing.Point(12, 70);
            this.grPanel.Name = "grPanel";
            this.grPanel.Size = new System.Drawing.Size(994, 148);
            this.grPanel.TabIndex = 44;
            this.grPanel.TabStop = false;
            // 
            // txtBraName
            // 
            this.txtBraName.Location = new System.Drawing.Point(133, 84);
            this.txtBraName.Name = "txtBraName";
            this.txtBraName.Size = new System.Drawing.Size(304, 22);
            this.txtBraName.TabIndex = 28;
            this.txtBraName.Leave += new System.EventHandler(this.txtBraName_Leave);
            // 
            // txtBraID
            // 
            this.txtBraID.Location = new System.Drawing.Point(133, 18);
            this.txtBraID.Name = "txtBraID";
            this.txtBraID.Size = new System.Drawing.Size(304, 22);
            this.txtBraID.TabIndex = 27;
            this.txtBraID.Leave += new System.EventHandler(this.txtBraID_Leave);
            // 
            // grButton
            // 
            this.grButton.BackColor = System.Drawing.Color.PaleVioletRed;
            this.grButton.Controls.Add(this.btReload);
            this.grButton.Controls.Add(this.btAdd);
            this.grButton.Controls.Add(this.btDelete);
            this.grButton.Controls.Add(this.btEdit);
            this.grButton.Controls.Add(this.btCancel);
            this.grButton.Controls.Add(this.btSave);
            this.grButton.Location = new System.Drawing.Point(801, 221);
            this.grButton.Name = "grButton";
            this.grButton.Size = new System.Drawing.Size(198, 440);
            this.grButton.TabIndex = 45;
            this.grButton.TabStop = false;
            // 
            // BrandForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1003, 679);
            this.Controls.Add(this.grButton);
            this.Controls.Add(this.grPanel);
            this.Controls.Add(this.dtGridView);
            this.Controls.Add(this.lbBrandForm);
            this.Controls.Add(this.pictureBox1);
            this.Name = "BrandForm";
            this.Text = "BrandForm";
            this.Load += new System.EventHandler(this.Brand_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtGridView)).EndInit();
            this.grPanel.ResumeLayout(false);
            this.grPanel.PerformLayout();
            this.grButton.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button btReload;
        private System.Windows.Forms.Button btDelete;
        private System.Windows.Forms.Button btCancel;
        private System.Windows.Forms.Button btSave;
        private System.Windows.Forms.Button btEdit;
        private System.Windows.Forms.Button btAdd;
        private System.Windows.Forms.DataGridView dtGridView;
        private System.Windows.Forms.Label lbBrandName;
        private System.Windows.Forms.Label lbBrandID;
        private System.Windows.Forms.Label lbBrandForm;
        private System.Windows.Forms.GroupBox grPanel;
        private System.Windows.Forms.TextBox txtBraName;
        private System.Windows.Forms.TextBox txtBraID;
        private System.Windows.Forms.GroupBox grButton;
    }
}