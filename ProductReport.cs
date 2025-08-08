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
    public partial class ProductReport : Form
    {
        public ProductReport()
        {
            InitializeComponent();
        }

        private void FProductReport_Load(object sender, EventArgs e)
        {
            //cbChoose setting
            cbChoose.Items.Add("Brand ID");
            cbChoose.Items.Add("Category ID");
            cbChoose.Items.Add("Model Year");
           

            //cbCate setting
            categoriesTableAdapter.Fill(DsProduct.categories);
            IList<string> clist = new List<string>();
            foreach (DataRow dr in DsProduct.categories.Rows)
            {
                clist.Add(dr[0].ToString());
            }
            clist = clist.Distinct().ToList();
            cbCate.DataSource = clist;

            //cbBrand setting
            brandsTableAdapter.Fill(DsProduct.brands);
            IList<string> blist = new List<string>();
            foreach (DataRow dr in DsProduct.brands.Rows)
            {
                blist.Add(dr[0].ToString());
            }
            blist = blist.Distinct().ToList();
            cbBrand.DataSource = blist;

            //cbYear setting
            productsTableAdapter.Fill(DsProduct.products);
            IList<string> ylist = new List<string>();
            foreach (DataRow dr in DsProduct.products.Rows)
            {
                ylist.Add(dr[4].ToString());
            }
            ylist = ylist.Distinct().ToList();
            cbYear.DataSource = ylist;

            btShow.Enabled = false;
            cbBrand.Enabled = false;
            cbCate.Enabled = false;
            cbYear.Enabled = false;

            // TODO: This line of code loads data into the 'DsProduct.products' table. You can move, or remove it, as needed.
            this.productsTableAdapter.Fill(this.DsProduct.products);
            this.RW_Product.RefreshReport();
            
        }
        private void SetCateIDOff()
        {
            cbBrand.Enabled = true;
            cbCate.Enabled = false;
            cbYear.Enabled = false;
            btShow.Enabled = true;
        }

        private void SetBIDOff()
        {
            cbBrand.Enabled = false;
            cbCate.Enabled = true;
            cbYear.Enabled = false;
            btShow.Enabled = true;
        }

        private void SetYearOff()
        {
            cbBrand.Enabled = false;
            cbCate.Enabled = false;
            cbYear.Enabled = true;
            btShow.Enabled = true;
        }

        private void gpStock_Enter(object sender, EventArgs e)
        {

        }

        private void btShow_Click(object sender, EventArgs e)
        {
            if (cbChoose.SelectedIndex == cbChoose.FindStringExact("Brand ID"))
            {
                this.productsTableAdapter.FillByBrand(this.DsProduct.products, ((int)(System.Convert.ChangeType(cbBrand.Text, typeof(int)))));
                this.RW_Product.LocalReport.Refresh();
                this.RW_Product.RefreshReport();
            }
            else if (cbChoose.SelectedIndex == cbChoose.FindStringExact("Category ID"))
            {
                this.productsTableAdapter.FillByCategory(this.DsProduct.products, ((int)(System.Convert.ChangeType(cbCate.Text, typeof(int)))));
                this.RW_Product.LocalReport.Refresh();
                this.RW_Product.RefreshReport();
            }
            else if (cbChoose.SelectedIndex == cbChoose.FindStringExact("Model Year"))
            {
                this.productsTableAdapter.FillByYear(this.DsProduct.products, ((short)(System.Convert.ChangeType(cbYear.Text, typeof(short)))));
                this.RW_Product.LocalReport.Refresh();
                this.RW_Product.RefreshReport();
            }
            

            btRefresh.Enabled = true;
            btShow.Enabled = false;
            cbChoose.Enabled = false;
            cbBrand.Enabled = false;
            cbCate.Enabled = false;
            cbYear.Enabled = false;
        }

        private void btRefresh_Click(object sender, EventArgs e)
        {
            cbChoose.SelectedIndex = -1;
            cbChoose.Enabled = true;
            btShow.Enabled = false;
            cbBrand.Enabled = false;
            cbCate.Enabled = false;
            cbYear.Enabled = false;
            cbBrand.Text = "";
            cbCate.Text = "";
            cbYear.Text = "";
            this.productsTableAdapter.Fill(this.DsProduct.products);
            this.RW_Product.RefreshReport();
        }

        private void cbChoose_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbChoose.SelectedIndex == cbChoose.FindStringExact("Brand ID"))
            {
                SetCateIDOff();
            }
            else if (cbChoose.SelectedIndex == cbChoose.FindStringExact("Category ID"))
            {
                SetBIDOff();
            }
            else if (cbChoose.SelectedIndex == cbChoose.FindStringExact("Model Year"))
            {
                SetYearOff();
            }
            else if (cbChoose.SelectedIndex == cbChoose.FindStringExact("All"))
            {
                cbBrand.Enabled = true;
                cbCate.Enabled = true;
                cbYear.Enabled = true;
                btShow.Enabled = true;
            }
        }
    }
}
