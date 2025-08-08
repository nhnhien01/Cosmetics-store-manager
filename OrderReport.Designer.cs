
namespace Project_003
{
    partial class OrderReport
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
            this.RW_Order = new Microsoft.Reporting.WinForms.ReportViewer();
            this.gpStock = new System.Windows.Forms.GroupBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.cbStatus = new System.Windows.Forms.ComboBox();
            this.btShow = new System.Windows.Forms.Button();
            this.btRefresh = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.tpOrder = new System.Windows.Forms.DateTimePicker();
            this.tpShip = new System.Windows.Forms.DateTimePicker();
            this.label5 = new System.Windows.Forms.Label();
            this.cbChoose = new System.Windows.Forms.ComboBox();
            this.ordersBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.DsOrder = new Project_003.DsOrder();
            this.ordersTableAdapter = new Project_003.DsOrderTableAdapters.ordersTableAdapter();
            this.gpStock.SuspendLayout();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ordersBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.DsOrder)).BeginInit();
            this.SuspendLayout();
            // 
            // RW_Order
            // 
            this.RW_Order.Dock = System.Windows.Forms.DockStyle.Fill;
            reportDataSource1.Name = "DataSet1";
            reportDataSource1.Value = this.ordersBindingSource;
            this.RW_Order.LocalReport.DataSources.Add(reportDataSource1);
            this.RW_Order.LocalReport.ReportEmbeddedResource = "Project_003.OrderReport.rdlc";
            this.RW_Order.Location = new System.Drawing.Point(3, 18);
            this.RW_Order.Name = "RW_Order";
            this.RW_Order.ServerReport.BearerToken = null;
            this.RW_Order.Size = new System.Drawing.Size(878, 425);
            this.RW_Order.TabIndex = 0;
            this.RW_Order.ZoomMode = Microsoft.Reporting.WinForms.ZoomMode.PageWidth;
            // 
            // gpStock
            // 
            this.gpStock.BackColor = System.Drawing.Color.Pink;
            this.gpStock.Controls.Add(this.cbChoose);
            this.gpStock.Controls.Add(this.label5);
            this.gpStock.Controls.Add(this.tpShip);
            this.gpStock.Controls.Add(this.tpOrder);
            this.gpStock.Controls.Add(this.label4);
            this.gpStock.Controls.Add(this.btRefresh);
            this.gpStock.Controls.Add(this.btShow);
            this.gpStock.Controls.Add(this.cbStatus);
            this.gpStock.Controls.Add(this.label3);
            this.gpStock.Controls.Add(this.label2);
            this.gpStock.Controls.Add(this.label1);
            this.gpStock.Dock = System.Windows.Forms.DockStyle.Top;
            this.gpStock.Location = new System.Drawing.Point(0, 0);
            this.gpStock.Name = "gpStock";
            this.gpStock.Size = new System.Drawing.Size(884, 182);
            this.gpStock.TabIndex = 1;
            this.gpStock.TabStop = false;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.RW_Order);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.groupBox1.Location = new System.Drawing.Point(0, 172);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(884, 446);
            this.groupBox1.TabIndex = 2;
            this.groupBox1.TabStop = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Lucida Calligraphy", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.MenuHighlight;
            this.label1.Location = new System.Drawing.Point(12, 49);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(127, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "Order Status:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Lucida Calligraphy", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.SystemColors.MenuHighlight;
            this.label2.Location = new System.Drawing.Point(24, 94);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(115, 20);
            this.label2.TabIndex = 1;
            this.label2.Text = "Order Date:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Lucida Calligraphy", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.SystemColors.MenuHighlight;
            this.label3.Location = new System.Drawing.Point(6, 144);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(132, 20);
            this.label3.TabIndex = 2;
            this.label3.Text = "Shipper Date:";
            // 
            // cbStatus
            // 
            this.cbStatus.FormattingEnabled = true;
            this.cbStatus.Location = new System.Drawing.Point(145, 49);
            this.cbStatus.Name = "cbStatus";
            this.cbStatus.Size = new System.Drawing.Size(237, 24);
            this.cbStatus.TabIndex = 3;
            this.cbStatus.SelectedIndexChanged += new System.EventHandler(this.cbStatus_SelectedIndexChanged);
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
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.DarkTurquoise;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(7, 6);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(107, 20);
            this.label4.TabIndex = 8;
            this.label4.Text = "Report Order";
            // 
            // tpOrder
            // 
            this.tpOrder.Location = new System.Drawing.Point(157, 91);
            this.tpOrder.Name = "tpOrder";
            this.tpOrder.Size = new System.Drawing.Size(225, 22);
            this.tpOrder.TabIndex = 9;
            // 
            // tpShip
            // 
            this.tpShip.Location = new System.Drawing.Point(157, 144);
            this.tpShip.Name = "tpShip";
            this.tpShip.Size = new System.Drawing.Size(225, 22);
            this.tpShip.TabIndex = 10;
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
            // cbChoose
            // 
            this.cbChoose.FormattingEnabled = true;
            this.cbChoose.Location = new System.Drawing.Point(425, 89);
            this.cbChoose.Name = "cbChoose";
            this.cbChoose.Size = new System.Drawing.Size(237, 24);
            this.cbChoose.TabIndex = 12;
            this.cbChoose.SelectedIndexChanged += new System.EventHandler(this.cbChoose_SelectedIndexChanged);
            // 
            // ordersBindingSource
            // 
            this.ordersBindingSource.DataMember = "orders";
            this.ordersBindingSource.DataSource = this.DsOrder;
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
            // OrderReport
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(884, 618);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.gpStock);
            this.Name = "OrderReport";
            this.Text = "OrderReport";
            this.Load += new System.EventHandler(this.OrderReport_Load);
            this.gpStock.ResumeLayout(false);
            this.gpStock.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.ordersBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.DsOrder)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Microsoft.Reporting.WinForms.ReportViewer RW_Order;
        private System.Windows.Forms.BindingSource ordersBindingSource;
        private DsOrder DsOrder;
        private DsOrderTableAdapters.ordersTableAdapter ordersTableAdapter;
        private System.Windows.Forms.GroupBox gpStock;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btRefresh;
        private System.Windows.Forms.Button btShow;
        private System.Windows.Forms.ComboBox cbStatus;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.ComboBox cbChoose;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.DateTimePicker tpShip;
        private System.Windows.Forms.DateTimePicker tpOrder;
    }
}