using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Project_003
{
    public partial class FStockReportcs : Form
    {
        public FStockReportcs()
        {
            InitializeComponent();
        }

        private void FStockRPcs_Load(object sender, EventArgs e)
        {
            cbChoose.Items.Add("Store ID + Product ID");
            cbChoose.Items.Add("Store ID");
            cbChoose.Items.Add("Product ID");

            //cbStore setting
           // storesTableAdapter.Fill(DsStock.stores);
            IList<string> slist = new List<string>();
            foreach (DataRow dr in DsStock.stores.Rows)
            {
                slist.Add(dr[0].ToString());
            }
            slist = slist.Distinct().ToList();
            cbSID.DataSource = slist;

            //cbProduct setting
            //productsTableAdapter.Fill(DsStock.products);
            IList<string> plist = new List<string>();
            foreach (DataRow dr in DsStock.products.Rows)
            {
                plist.Add(dr[0].ToString());
            }
            plist = plist.Distinct().ToList();
            cbPID.DataSource = plist;

            // TODO: This line of code loads data into the 'DsStock.stocks' table. You can move, or remove it, as needed.
            this.stocksTableAdapter.Fill(this.DsStock.stocks);

            this.RW_Stock.RefreshReport();

            btShow.Enabled = false;
            cbSID.Enabled = false;
            cbPID.Enabled = false;
            // TODO: This line of code loads data into the 'DsStock.stocks' table. You can move, or remove it, as needed.
            this.stocksTableAdapter.Fill(this.DsStock.stocks);

            this.RW_Stock.RefreshReport();
        }

        private void btShow_Click(object sender, EventArgs e)
        {
            if (cbChoose.SelectedIndex == cbChoose.FindStringExact("Store ID + Product ID"))
            {
                this.stocksTableAdapter.FillByStock(this.DsStock.stocks, cbSID.Text.ToString(), ((int)(System.Convert.ChangeType(cbPID.Text, typeof(int)))));
                this.RW_Stock.LocalReport.Refresh();
                this.RW_Stock.RefreshReport();
            }
            else if (cbChoose.SelectedIndex == cbChoose.FindStringExact("Store ID"))
            {
                this.stocksTableAdapter.FillBySID(this.DsStock.stocks, cbSID.Text.ToString());
                this.RW_Stock.LocalReport.Refresh();
                this.RW_Stock.RefreshReport();
            }
            if (cbChoose.SelectedIndex == cbChoose.FindStringExact("Product ID"))
            {
                this.stocksTableAdapter.FillByPID(this.DsStock.stocks, ((int)(System.Convert.ChangeType(cbPID.Text, typeof(int)))));
                this.RW_Stock.LocalReport.Refresh();
                this.RW_Stock.RefreshReport();
            }

            cbChoose.Enabled = false;
            btShow.Enabled = false;
            cbChoose.Enabled = false;
            cbChoose.Enabled = false;
        }

        private void btRefresh_Click(object sender, EventArgs e)
        {
            btShow.Enabled = false;
            btRefresh.Enabled = true;
            cbChoose.Enabled = true;
            cbSID.Enabled = false;
            cbPID.Enabled = false;
            cbChoose.SelectedIndex = -1;
            cbSID.SelectedIndex = -1;
            cbPID.Text = "";
            this.stocksTableAdapter.Fill(this.DsStock.stocks);
            this.RW_Stock.RefreshReport();
        }

        private void cbChoose_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbChoose.SelectedIndex == cbChoose.FindStringExact("Store ID + Product ID"))
            {
                cbSID.Enabled = true;
                cbPID.Enabled = true;
                btShow.Enabled = true;
            }
            else if (cbChoose.SelectedIndex == cbChoose.FindStringExact("Store ID"))
            {
                cbSID.Enabled = true;
                cbPID.Enabled = false;
                btShow.Enabled = true;
            }
            else if (cbChoose.SelectedIndex == cbChoose.FindStringExact("Product ID"))
            {
                cbSID.Enabled = false;
                cbPID.Enabled = true;
                btShow.Enabled = true;
            }
        }
    }
}
