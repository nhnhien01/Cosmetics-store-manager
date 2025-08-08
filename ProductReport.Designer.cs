
namespace Project_003
{
    partial class ProductReport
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
            Microsoft.Reporting.WinForms.ReportDataSource reportDataSource1 = new Microsoft.Reporting.WinForms.ReportDataSource();
            this.productsBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.DsProduct = new Project_003.DsProduct();
            this.ordersTableAdapter = new Project_003.DsOrderTableAdapters.ordersTableAdapter();
            this.ordersBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.btRefresh = new System.Windows.Forms.Button();
            this.cbBrand = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.gpStock = new System.Windows.Forms.GroupBox();
            this.cbChoose = new System.Windows.Forms.ComboBox();
            this.cbYear = new System.Windows.Forms.ComboBox();
            this.cbCate = new System.Windows.Forms.ComboBox();
            this.btShow = new System.Windows.Forms.Button();
            this.RW_Product = new Microsoft.Reporting.WinForms.ReportViewer();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.productsTableAdapter = new Project_003.DsProductTableAdapters.productsTableAdapter();
            this.categoriesTableAdapter = new Project_003.DsProductTableAdapters.categoriesTableAdapter();
            this.brandsTableAdapter = new Project_003.DsProductTableAdapters.brandsTableAdapter();
            ((System.ComponentModel.ISupportInitialize)(this.productsBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.DsProduct)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ordersBindingSource)).BeginInit();
            this.gpStock.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // productsBindingSource
            // 
            this.productsBindingSource.DataMember = "products";
            this.productsBindingSource.DataSource = this.DsProduct;
            // 
            // DsProduct
            // 
            this.DsProduct.DataSetName = "DsProduct";
            this.DsProduct.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // ordersTableAdapter
            // 
            this.ordersTableAdapter.ClearBeforeFill = true;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Lucida Calligraphy", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.SystemColors.MenuHighlight;
            this.label5.Location = new System.Drawing.Point(465, 49);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(130, 20);
            this.label5.TabIndex = 11;
            this.label5.Text = "Choose Filter:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.DarkTurquoise;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(7, 6);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(122, 20);
            this.label4.TabIndex = 8;
            this.label4.Text = "Report Product";
            // 
            // btRefresh
            // 
            this.btRefresh.BackColor = System.Drawing.Color.DeepPink;
            this.btRefresh.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btRefresh.Location = new System.Drawing.Point(731, 112);
            this.btRefresh.Name = "btRefresh";
            this.btRefresh.Size = new System.Drawing.Size(127, 54);
            this.btRefresh.TabIndex = 7;
            this.btRefresh.Text = "Refresh";
            this.btRefresh.UseVisualStyleBackColor = false;
            this.btRefresh.Click += new System.EventHandler(this.btRefresh_Click);
            // 
            // cbBrand
            // 
            this.cbBrand.FormattingEnabled = true;
            this.cbBrand.Location = new System.Drawing.Point(134, 45);
            this.cbBrand.Name = "cbBrand";
            this.cbBrand.Size = new System.Drawing.Size(237, 24);
            this.cbBrand.TabIndex = 3;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Lucida Calligraphy", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.SystemColors.MenuHighlight;
            this.label3.Location = new System.Drawing.Point(6, 144);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(116, 20);
            this.label3.TabIndex = 2;
            this.label3.Text = "Model Year:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Lucida Calligraphy", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.SystemColors.MenuHighlight;
            this.label2.Location = new System.Drawing.Point(24, 94);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(123, 20);
            this.label2.TabIndex = 1;
            this.label2.Text = "Category ID:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Lucida Calligraphy", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.MenuHighlight;
            this.label1.Location = new System.Drawing.Point(12, 49);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(100, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "Brand ID:";
            // 
            // gpStock
            // 
            this.gpStock.BackColor = System.Drawing.Color.Pink;
            this.gpStock.Controls.Add(this.cbChoose);
            this.gpStock.Controls.Add(this.cbYear);
            this.gpStock.Controls.Add(this.cbCate);
            this.gpStock.Controls.Add(this.label5);
            this.gpStock.Controls.Add(this.label4);
            this.gpStock.Controls.Add(this.btRefresh);
            this.gpStock.Controls.Add(this.btShow);
            this.gpStock.Controls.Add(this.cbBrand);
            this.gpStock.Controls.Add(this.label3);
            this.gpStock.Controls.Add(this.label2);
            this.gpStock.Controls.Add(this.label1);
            this.gpStock.Dock = System.Windows.Forms.DockStyle.Top;
            this.gpStock.Location = new System.Drawing.Point(0, 0);
            this.gpStock.Name = "gpStock";
            this.gpStock.Size = new System.Drawing.Size(884, 182);
            this.gpStock.TabIndex = 3;
            this.gpStock.TabStop = false;
            this.gpStock.Enter += new System.EventHandler(this.gpStock_Enter);
            // 
            // cbChoose
            // 
            this.cbChoose.FormattingEnabled = true;
            this.cbChoose.Location = new System.Drawing.Point(435, 81);
            this.cbChoose.Name = "cbChoose";
            this.cbChoose.Size = new System.Drawing.Size(237, 24);
            this.cbChoose.TabIndex = 14;
            this.cbChoose.SelectedIndexChanged += new System.EventHandler(this.cbChoose_SelectedIndexChanged);
            // 
            // cbYear
            // 
            this.cbYear.FormattingEnabled = true;
            this.cbYear.Location = new System.Drawing.Point(153, 140);
            this.cbYear.Name = "cbYear";
            this.cbYear.Size = new System.Drawing.Size(237, 24);
            this.cbYear.TabIndex = 13;
            // 
            // cbCate
            // 
            this.cbCate.FormattingEnabled = true;
            this.cbCate.Location = new System.Drawing.Point(153, 93);
            this.cbCate.Name = "cbCate";
            this.cbCate.Size = new System.Drawing.Size(237, 24);
            this.cbCate.TabIndex = 12;
            // 
            // btShow
            // 
            this.btShow.BackColor = System.Drawing.Color.DeepPink;
            this.btShow.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btShow.Location = new System.Drawing.Point(731, 35);
            this.btShow.Name = "btShow";
            this.btShow.Size = new System.Drawing.Size(127, 54);
            this.btShow.TabIndex = 6;
            this.btShow.Text = "Show";
            this.btShow.UseVisualStyleBackColor = false;
            this.btShow.Click += new System.EventHandler(this.btShow_Click);
            // 
            // RW_Product
            // 
            this.RW_Product.Dock = System.Windows.Forms.DockStyle.Fill;
            reportDataSource1.Name = "DataSet1";
            reportDataSource1.Value = this.productsBindingSource;
            this.RW_Product.LocalReport.DataSources.Add(reportDataSource1);
            this.RW_Product.LocalReport.ReportEmbeddedResource = "Project_003.ProductReport.rdlc";
            this.RW_Product.Location = new System.Drawing.Point(3, 18);
            this.RW_Product.Name = "RW_Product";
            this.RW_Product.ServerReport.BearerToken = null;
            this.RW_Product.Size = new System.Drawing.Size(878, 425);
            this.RW_Product.TabIndex = 0;
            this.RW_Product.ZoomMode = Microsoft.Reporting.WinForms.ZoomMode.PageWidth;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.RW_Product);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.groupBox1.Location = new System.Drawing.Point(0, 172);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(884, 446);
            this.groupBox1.TabIndex = 4;
            this.groupBox1.TabStop = false;
            // 
            // productsTableAdapter
            // 
            this.productsTableAdapter.ClearBeforeFill = true;
            // 
            // categoriesTableAdapter
            // 
            this.categoriesTableAdapter.ClearBeforeFill = true;
            // 
            // brandsTableAdapter
            // 
            this.brandsTableAdapter.ClearBeforeFill = true;
            // 
            // ProductReport
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(884, 618);
            this.Controls.Add(this.gpStock);
            this.Controls.Add(this.groupBox1);
            this.Name = "ProductReport";
            this.Text = "FProductReport";
            this.Load += new System.EventHandler(this.FProductReport_Load);
            ((System.ComponentModel.ISupportInitialize)(this.productsBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.DsProduct)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ordersBindingSource)).EndInit();
            this.gpStock.ResumeLayout(false);
            this.gpStock.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.BindingSource productsBindingSource;
        private DsProduct DsProduct;
        private DsProductTableAdapters.productsTableAdapter productsTableAdapter;
        private DsOrderTableAdapters.ordersTableAdapter ordersTableAdapter;
        private System.Windows.Forms.BindingSource ordersBindingSource;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btRefresh;
        private System.Windows.Forms.ComboBox cbBrand;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox gpStock;
        private System.Windows.Forms.Button btShow;
        private Microsoft.Reporting.WinForms.ReportViewer RW_Product;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.ComboBox cbChoose;
        private System.Windows.Forms.ComboBox cbYear;
        private System.Windows.Forms.ComboBox cbCate;
        private DsProductTableAdapters.categoriesTableAdapter categoriesTableAdapter;
        private DsProductTableAdapters.brandsTableAdapter brandsTableAdapter;
    }
}