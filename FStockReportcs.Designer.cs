
namespace Project_003
{
    partial class FStockReportcs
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
            this.brandsTableAdapter = new Project_003.DsProductTableAdapters.brandsTableAdapter();
            this.productsTableAdapter = new Project_003.DsProductTableAdapters.productsTableAdapter();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.RW_Stock = new Microsoft.Reporting.WinForms.ReportViewer();
            this.cbChoose = new System.Windows.Forms.ComboBox();
            this.cbPID = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.btRefresh = new System.Windows.Forms.Button();
            this.btShow = new System.Windows.Forms.Button();
            this.cbSID = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.categoriesTableAdapter = new Project_003.DsProductTableAdapters.categoriesTableAdapter();
            this.ordersBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.ordersTableAdapter = new Project_003.DsOrderTableAdapters.ordersTableAdapter();
            this.label1 = new System.Windows.Forms.Label();
            this.gpStock = new System.Windows.Forms.GroupBox();
            this.storesTableAdapter = new Project_003.DsOrderTableAdapters.storesTableAdapter();
            this.stocksBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.stocksTableAdapter = new Project_003.DsStockTableAdapters.stocksTableAdapter();
            this.DsStock = new Project_003.DsStock();
            ((System.ComponentModel.ISupportInitialize)(this.productsBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.DsProduct)).BeginInit();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ordersBindingSource)).BeginInit();
            this.gpStock.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.stocksBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.DsStock)).BeginInit();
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
            // brandsTableAdapter
            // 
            this.brandsTableAdapter.ClearBeforeFill = true;
            // 
            // productsTableAdapter
            // 
            this.productsTableAdapter.ClearBeforeFill = true;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.RW_Stock);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.groupBox1.Location = new System.Drawing.Point(0, 172);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(884, 446);
            this.groupBox1.TabIndex = 6;
            this.groupBox1.TabStop = false;
            // 
            // RW_Stock
            // 
            this.RW_Stock.Dock = System.Windows.Forms.DockStyle.Fill;
            reportDataSource1.Name = "DataSet1";
            reportDataSource1.Value = this.productsBindingSource;
            this.RW_Stock.LocalReport.DataSources.Add(reportDataSource1);
            this.RW_Stock.LocalReport.ReportEmbeddedResource = "Project_003.ProductReport.rdlc";
            this.RW_Stock.Location = new System.Drawing.Point(3, 18);
            this.RW_Stock.Name = "RW_Stock";
            this.RW_Stock.ServerReport.BearerToken = null;
            this.RW_Stock.Size = new System.Drawing.Size(878, 425);
            this.RW_Stock.TabIndex = 0;
            this.RW_Stock.ZoomMode = Microsoft.Reporting.WinForms.ZoomMode.PageWidth;
            // 
            // cbChoose
            // 
            this.cbChoose.FormattingEnabled = true;
            this.cbChoose.Location = new System.Drawing.Point(201, 142);
            this.cbChoose.Name = "cbChoose";
            this.cbChoose.Size = new System.Drawing.Size(237, 24);
            this.cbChoose.TabIndex = 14;
            this.cbChoose.SelectedIndexChanged += new System.EventHandler(this.cbChoose_SelectedIndexChanged);
            // 
            // cbPID
            // 
            this.cbPID.FormattingEnabled = true;
            this.cbPID.Location = new System.Drawing.Point(201, 95);
            this.cbPID.Name = "cbPID";
            this.cbPID.Size = new System.Drawing.Size(237, 24);
            this.cbPID.TabIndex = 12;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Lucida Calligraphy", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.SystemColors.MenuHighlight;
            this.label5.Location = new System.Drawing.Point(61, 143);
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
            this.label4.Size = new System.Drawing.Size(106, 20);
            this.label4.TabIndex = 8;
            this.label4.Text = "Report Stock";
            // 
            // btRefresh
            // 
            this.btRefresh.BackColor = System.Drawing.Color.DeepPink;
            this.btRefresh.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btRefresh.Location = new System.Drawing.Point(711, 65);
            this.btRefresh.Name = "btRefresh";
            this.btRefresh.Size = new System.Drawing.Size(127, 54);
            this.btRefresh.TabIndex = 7;
            this.btRefresh.Text = "Refresh";
            this.btRefresh.UseVisualStyleBackColor = false;
            this.btRefresh.Click += new System.EventHandler(this.btRefresh_Click);
            // 
            // btShow
            // 
            this.btShow.BackColor = System.Drawing.Color.DeepPink;
            this.btShow.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btShow.Location = new System.Drawing.Point(554, 65);
            this.btShow.Name = "btShow";
            this.btShow.Size = new System.Drawing.Size(127, 54);
            this.btShow.TabIndex = 6;
            this.btShow.Text = "Show";
            this.btShow.UseVisualStyleBackColor = false;
            this.btShow.Click += new System.EventHandler(this.btShow_Click);
            // 
            // cbSID
            // 
            this.cbSID.FormattingEnabled = true;
            this.cbSID.Location = new System.Drawing.Point(201, 45);
            this.cbSID.Name = "cbSID";
            this.cbSID.Size = new System.Drawing.Size(237, 24);
            this.cbSID.TabIndex = 3;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Lucida Calligraphy", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.SystemColors.MenuHighlight;
            this.label2.Location = new System.Drawing.Point(61, 99);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(114, 20);
            this.label2.TabIndex = 1;
            this.label2.Text = "Product ID:";
            // 
            // categoriesTableAdapter
            // 
            this.categoriesTableAdapter.ClearBeforeFill = true;
            // 
            // ordersTableAdapter
            // 
            this.ordersTableAdapter.ClearBeforeFill = true;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Lucida Calligraphy", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.MenuHighlight;
            this.label1.Location = new System.Drawing.Point(61, 46);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(90, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "Store ID:";
            // 
            // gpStock
            // 
            this.gpStock.BackColor = System.Drawing.Color.Pink;
            this.gpStock.Controls.Add(this.cbChoose);
            this.gpStock.Controls.Add(this.cbPID);
            this.gpStock.Controls.Add(this.label5);
            this.gpStock.Controls.Add(this.label4);
            this.gpStock.Controls.Add(this.btRefresh);
            this.gpStock.Controls.Add(this.btShow);
            this.gpStock.Controls.Add(this.cbSID);
            this.gpStock.Controls.Add(this.label2);
            this.gpStock.Controls.Add(this.label1);
            this.gpStock.Dock = System.Windows.Forms.DockStyle.Top;
            this.gpStock.Location = new System.Drawing.Point(0, 0);
            this.gpStock.Name = "gpStock";
            this.gpStock.Size = new System.Drawing.Size(884, 182);
            this.gpStock.TabIndex = 5;
            this.gpStock.TabStop = false;
            // 
            // storesTableAdapter
            // 
            this.storesTableAdapter.ClearBeforeFill = true;
            // 
            // stocksTableAdapter
            // 
            this.stocksTableAdapter.ClearBeforeFill = true;
            // 
            // DsStock
            // 
            this.DsStock.DataSetName = "DsStock";
            this.DsStock.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // FStockReportcs
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(884, 618);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.gpStock);
            this.Name = "FStockReportcs";
            this.Text = "Stock Report";
            this.Load += new System.EventHandler(this.FStockRPcs_Load);
            ((System.ComponentModel.ISupportInitialize)(this.productsBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.DsProduct)).EndInit();
            this.groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.ordersBindingSource)).EndInit();
            this.gpStock.ResumeLayout(false);
            this.gpStock.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.stocksBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.DsStock)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.BindingSource stocksBindingSource;
        private DsStockTableAdapters.stocksTableAdapter stocksTableAdapter;
        private DsProductTableAdapters.brandsTableAdapter brandsTableAdapter;
        private DsProductTableAdapters.productsTableAdapter productsTableAdapter;
        private System.Windows.Forms.GroupBox groupBox1;
        private Microsoft.Reporting.WinForms.ReportViewer RW_Stock;
        private System.Windows.Forms.BindingSource productsBindingSource;
        private DsProduct DsProduct;
        private System.Windows.Forms.ComboBox cbChoose;
        private System.Windows.Forms.ComboBox cbPID;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btRefresh;
        private System.Windows.Forms.Button btShow;
        private System.Windows.Forms.ComboBox cbSID;
        private System.Windows.Forms.Label label2;
        private DsProductTableAdapters.categoriesTableAdapter categoriesTableAdapter;
        private System.Windows.Forms.BindingSource ordersBindingSource;
        private DsOrderTableAdapters.ordersTableAdapter ordersTableAdapter;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox gpStock;
        private DsOrderTableAdapters.storesTableAdapter storesTableAdapter;
        private DsStock DsStock;
    }
}