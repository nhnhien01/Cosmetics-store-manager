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
    public partial class MainForm : Form
    {
        Store store = new Store();
        StaffForm staff = new StaffForm();
        CustomerForm customer = new CustomerForm();
        Product product = new Product();
        BrandForm brand = new BrandForm();
        StockForm stock = new StockForm();
        ProductReport productreport = new ProductReport();
        OrderReport oderreport = new OrderReport();
          FStockReportcs stockreport = new FStockReportcs ();
        //AccountForm ac = new AccountForm();
        Category cate = new Category ();
        Order  od = new Order();
        OrderIterm oi = new OrderIterm();
        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {

        }

        private void btStore_Click(object sender, EventArgs e)
        {

            store.TopLevel = false;

            store.Visible = true;
            staff.Visible = false;
            customer.Visible = false;
            product.Visible = false;
            brand.Visible = false;
            stock.Visible = false;
            productreport.Visible = false;
            oderreport.Visible = false;
            stockreport.Visible = false;
           // ac.Visible = false;
            cate.Visible = false;
            od.Visible = false;
            oi.Visible = false;

            pnMain.Controls.Add(store);
        }

        private void btStaff_Click(object sender, EventArgs e)
        {
            staff.TopLevel = false;

            store.Visible = false;
            staff.Visible = true;
            customer.Visible = false;
            product.Visible = false;
            brand.Visible = false;
            stock.Visible = false;
            productreport.Visible = false;
            oderreport.Visible = false;
            stockreport.Visible = false;
           // ac.Visible = false;
            cate.Visible = false;
            od.Visible = false;
            oi.Visible = false;

            pnMain.Controls.Add(staff);
        }

        private void btCustomer_Click(object sender, EventArgs e)
        {
            customer.TopLevel = false;

            store.Visible = false;
            staff.Visible = false;
            customer.Visible = true;
            product.Visible = false;
            brand.Visible = false;
            stock.Visible = false;
            productreport.Visible = false;
            oderreport.Visible = false;
            stockreport.Visible = false;
           // ac.Visible = false;
            cate.Visible = false;
            od.Visible = false;
            oi.Visible = false;

            pnMain.Controls.Add(customer);
        }

        private void btProduct_Click(object sender, EventArgs e)
        {
            product.TopLevel = false;

            store.Visible = false;
            staff.Visible = false;
            customer.Visible = false;
            product.Visible = true;
            brand.Visible = false;
            stock.Visible = false;
            productreport.Visible = false;
            oderreport.Visible = false;
            stockreport.Visible = false;
           // ac.Visible = false;
            cate.Visible = false;
            od.Visible = false;
            oi.Visible = false;

            pnMain.Controls.Add(product);
        }

        private void btBrand_Click(object sender, EventArgs e)
        {
            brand.TopLevel = false;

            store.Visible = false;
            staff.Visible = false;
            customer.Visible = false;
            product.Visible = false;
            brand.Visible = true;
            stock.Visible = false;
            productreport.Visible = false;
            oderreport.Visible = false;
            stockreport.Visible = false;
            //ac.Visible = false;
            cate.Visible = false;
            od.Visible = false;
            oi.Visible = false;

            pnMain.Controls.Add(brand);
        }

        private void btStock_Click(object sender, EventArgs e)
        {
            stock.TopLevel = false;

            store.Visible = false;
            staff.Visible = false;
            customer.Visible = false;
            product.Visible = false;
            brand.Visible = false;
            stock.Visible = true;
            productreport.Visible = false;
            stockreport.Visible = false;
            oderreport.Visible = false;
           // ac.Visible = false;
            cate.Visible = false;
            od.Visible = false;
            oi.Visible = false;

            pnMain.Controls.Add(stock);
        }

        private void btCategory_Click(object sender, EventArgs e)
        {
            cate.TopLevel = false;

            store.Visible = false;
            staff.Visible = false;
            customer.Visible = false;
            product.Visible = false;
            brand.Visible = false;
            stock.Visible = false;
            productreport.Visible = false;
            stockreport.Visible = false;
            oderreport.Visible = false;
           // ac.Visible = false;
            cate.Visible = true;
            od.Visible = false;
            oi.Visible = false;

            pnMain.Controls.Add(cate);
        }

        private void btReportPro_Click(object sender, EventArgs e)
        {
            productreport.TopLevel = false;

            store.Visible = false;
            staff.Visible = false;
            customer.Visible = false;
            product.Visible = false;
            brand.Visible = false;
            stock.Visible = false;
            productreport.Visible = true;
            stockreport.Visible = false;
            oderreport.Visible = false;
            //ac.Visible = false;
            cate.Visible = false;
            od.Visible = false;
            oi.Visible = false;

            pnMain.Controls.Add(productreport);
        }

        private void btReportStock_Click(object sender, EventArgs e)
        {
            stockreport.TopLevel = false;

            store.Visible = false;
            staff.Visible = false;
            customer.Visible = false;
            product.Visible = false;
            brand.Visible = false;
            stock.Visible = false;
            productreport.Visible = false;
            stockreport.Visible = true;
            oderreport.Visible = false;
           // ac.Visible = false;
            cate.Visible = false;
            od.Visible = false;
            oi.Visible = false;

            pnMain.Controls.Add(stockreport);
        }

        private void btReportOr_Click(object sender, EventArgs e)
        {
            oderreport.TopLevel = false;

            store.Visible = false;
            staff.Visible = false;
            customer.Visible = false;
            product.Visible = false;
            brand.Visible = false;
            stock.Visible = false;
            productreport.Visible = false;
            stockreport.Visible = false;
            oderreport.Visible = true;
           // ac.Visible = false;
            cate.Visible = false;
            od.Visible = false;
            oi.Visible = false;

            pnMain.Controls.Add(oderreport);
        }

        
        

        private void btOderI_Click(object sender, EventArgs e)
        {
            oi.TopLevel = false;

            store.Visible = false;
            staff.Visible = false;
            customer.Visible = false;
            product.Visible = false;
            brand.Visible = false;
            stock.Visible = false;
            productreport.Visible = false;
            stockreport.Visible = false;
            oderreport.Visible = false;
            //ac.Visible = false;
            cate.Visible = false;
            od.Visible = true;
            oi.Visible = false;

            pnMain.Controls.Add(oi);
        }

        private void btOrder_Click(object sender, EventArgs e)
        {
            od.TopLevel = false;

            store.Visible = false;
            staff.Visible = false;
            customer.Visible = false;
            product.Visible = false;
            brand.Visible = false;
            stock.Visible = false;
            productreport.Visible = false;
            stockreport.Visible = false;
            oderreport.Visible = false;
            //ac.Visible = false;
            cate.Visible = false;
            od.Visible = true;
            oi.Visible = false;

            pnMain.Controls.Add(od);
        }
    }
}
