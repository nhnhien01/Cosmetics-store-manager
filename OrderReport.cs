using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace Project_003
{
    public partial class OrderReport : Form
    {
        public OrderReport()
        {
            InitializeComponent();
        }

        private void OrderReport_Load(object sender, EventArgs e)
        {
            //cbChoose setting
            cbChoose.Items.Add("Order status");
            cbChoose.Items.Add("Order date");
            cbChoose.Items.Add("Shipped date");

            //cbStatus setting
            ordersTableAdapter.Fill(DsOrder.orders);
            IList<string> oslist = new List<string>();
            foreach (DataRow dr in DsOrder.orders.Rows)
            {
                oslist.Add(dr[2].ToString());
            }
            oslist = oslist.Distinct().ToList();
            cbStatus.DataSource = oslist;

            //Datetime picker format setting
            tpOrder.Format = DateTimePickerFormat.Custom;
            tpOrder.CustomFormat = "yyyy-MM-dd";
            tpShip.Format = DateTimePickerFormat.Custom;
            tpShip.CustomFormat = "yyyy-MM-dd";

            btShow.Enabled = false;
            cbStatus.Enabled = false;
            tpOrder.Enabled = false;
            tpShip.Enabled = false;

            // TODO: This line of code loads data into the 'DsOrder.orders' table. You can move, or remove it, as needed.
            this.ordersTableAdapter.Fill(this.DsOrder.orders);

            this.RW_Order.RefreshReport();
            
        }

        private void btShow_Click(object sender, EventArgs e)
        {
            if (cbChoose.SelectedIndex == cbChoose.FindStringExact("Order status"))
            {
                this.ordersTableAdapter.FillByOrderStatus(this.DsOrder.orders, cbStatus.Text);
                this.RW_Order.LocalReport.Refresh();
                this.RW_Order.RefreshReport();
            }

            else if (cbChoose.SelectedIndex == cbChoose.FindStringExact("Order date"))
            {

                this.ordersTableAdapter.FillByOrderDate(this.DsOrder.orders, tpOrder.Text);
                this.RW_Order.LocalReport.Refresh();
                this.RW_Order.RefreshReport();
            }

            else if (cbChoose.SelectedIndex == cbChoose.FindStringExact("Shipped date"))
            {
                this.ordersTableAdapter.FillByShippedDate(this.DsOrder.orders, tpShip.Text);
                this.RW_Order.LocalReport.Refresh();
                this.RW_Order.RefreshReport();
            }

            cbChoose.Enabled = false;
            btShow.Enabled = false;
            cbStatus.Enabled = false;
            tpOrder.Enabled = false;
            tpShip.Enabled = false;
            btRefresh.Enabled = true;
        }

        private void btRefresh_Click(object sender, EventArgs e)
        {
            cbChoose.SelectedIndex = -1;
            cbChoose.Enabled = true;
            cbStatus.SelectedIndex = -1;
            btShow.Enabled = false;
            this.ordersTableAdapter.Fill(this.DsOrder.orders);
            this.RW_Order.RefreshReport();
        }

        private void cbChoose_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbChoose.SelectedIndex == cbChoose.FindStringExact("Order status"))
            {
                cbStatus.Enabled = true;
                tpOrder.Enabled = false;
                tpShip.Enabled = false;
            }
            else if (cbChoose.SelectedIndex == cbChoose.FindStringExact("Order date"))
            {
                cbStatus.Enabled = false;
                tpOrder.Enabled = true;
                tpShip.Enabled = false;
                btShow.Enabled = true;
            }
            else if (cbChoose.SelectedIndex == cbChoose.FindStringExact("Shipped date"))
            {
                cbStatus.Enabled = false;
                tpOrder.Enabled = false;
                tpShip.Enabled = true;
                btShow.Enabled = true;
            }
        }

        private void cbStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            btShow.Enabled = true;
        }
    }
}
