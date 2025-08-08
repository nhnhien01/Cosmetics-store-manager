using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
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
using System.Configuration;

namespace Project_003
{
    public partial class Category : Form
    {
        public Category()
        {
            InitializeComponent();
        }
        //Sql setting
        string connstr = "Data Source =DESKTOP-RG0O9U0\\SQLEXPRESS;Initial Catalog =CosmeticStore; Integrated Security = True";
        SqlConnection conn = null;
        SqlDataAdapter adCate = null;
        DataTable dtCate = null;

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void Category_Load(object sender, EventArgs e)
        {

        }

        private void btFaceMask_Click(object sender, EventArgs e)
        {
            //Create connection
            try
            {
                conn = new SqlConnection(connstr);

                string sqlquery = "SELECT categories.category_id, categories.category_name, products.product_name, products.product_id, products.list_price FROM categories INNER JOIN products ON categories.category_id = products.category_id WHERE categories.category_id = 1";
                SqlCommand command = new SqlCommand(sqlquery, conn);
                conn.Open();
                adCate = new SqlDataAdapter(command);
                dtCate = new DataTable();
                adCate.Fill(dtCate);
                dtGridView.DataSource = dtCate;
                conn.Close();

            }
            catch (SqlException)
            {
                MessageBox.Show(" Cannot connect data from categories and product! ", " Error ");
            }

        }

        private void btTonner_Click(object sender, EventArgs e)
        {
            //Create connection
            try
            {
                conn = new SqlConnection(connstr);

                string sqlquery = "SELECT categories.category_id, categories.category_name, products.product_name, products.product_id, products.list_price FROM categories INNER JOIN products ON categories.category_id = products.category_id WHERE categories.category_id = 2";
                SqlCommand command = new SqlCommand(sqlquery, conn);
                conn.Open();
                adCate = new SqlDataAdapter(command);
                dtCate = new DataTable();
                adCate.Fill(dtCate);
                dtGridView.DataSource = dtCate;
                conn.Close();

            }
            catch (SqlException)
            {
                MessageBox.Show(" Cannot connect data from categories and product! ", " Error ");
            }

        }

        private void btMoistrurizer_Click(object sender, EventArgs e)
        {
            //Create connection
            try
            {
                conn = new SqlConnection(connstr);

                string sqlquery = "SELECT categories.category_id, categories.category_name, products.product_name, products.product_id, products.list_price FROM categories INNER JOIN products ON categories.category_id = products.category_id WHERE categories.category_id = 3";
                SqlCommand command = new SqlCommand(sqlquery, conn);
                conn.Open();
                adCate = new SqlDataAdapter(command);
                dtCate = new DataTable();
                adCate.Fill(dtCate);
                dtGridView.DataSource = dtCate;
                conn.Close();

            }
            catch (SqlException)
            {
                MessageBox.Show(" Cannot connect data from categories and product! ", " Error ");
            }

        }

        private void btCompactPowder_Click(object sender, EventArgs e)
        {
            //Create connection
            try
            {
                conn = new SqlConnection(connstr);

                string sqlquery = "SELECT categories.category_id, categories.category_name, products.product_name, products.product_id, products.list_price FROM categories INNER JOIN products ON categories.category_id = products.category_id WHERE categories.category_id = 4";
                SqlCommand command = new SqlCommand(sqlquery, conn);
                conn.Open();
                adCate = new SqlDataAdapter(command);
                dtCate = new DataTable();
                adCate.Fill(dtCate);
                dtGridView.DataSource = dtCate;
                conn.Close();

            }
            catch (SqlException)
            {
                MessageBox.Show(" Cannot connect data from categories and product! ", " Error ");
            }

        }

        private void btBlusher_Click(object sender, EventArgs e)
        {
            //Create connection
            try
            {
                conn = new SqlConnection(connstr);

                string sqlquery = "SELECT categories.category_id, categories.category_name, products.product_name, products.product_id, products.list_price FROM categories INNER JOIN products ON categories.category_id = products.category_id WHERE categories.category_id = 5";
                SqlCommand command = new SqlCommand(sqlquery, conn);
                conn.Open();
                adCate = new SqlDataAdapter(command);
                dtCate = new DataTable();
                adCate.Fill(dtCate);
                dtGridView.DataSource = dtCate;
                conn.Close();

            }
            catch (SqlException)
            {
                MessageBox.Show(" Cannot connect data from categories and product! ", " Error ");
            }

        }

        private void btLipstrick_Click(object sender, EventArgs e)
        {
            //Create connection
            try
            {
                conn = new SqlConnection(connstr);

                string sqlquery = "SELECT categories.category_id, categories.category_name, products.product_name, products.product_id, products.list_price FROM categories INNER JOIN products ON categories.category_id = products.category_id WHERE categories.category_id = 6";
                SqlCommand command = new SqlCommand(sqlquery, conn);
                conn.Open();
                adCate = new SqlDataAdapter(command);
                dtCate = new DataTable();
                adCate.Fill(dtCate);
                dtGridView.DataSource = dtCate;
                conn.Close();

            }
            catch (SqlException)
            {
                MessageBox.Show(" Cannot connect data from categories and product! ", " Error ");
            }

        }

        private void btHighlighte_Click(object sender, EventArgs e)
        {
            //Create connection
            try
            {
                conn = new SqlConnection(connstr);

                string sqlquery = "SELECT categories.category_id, categories.category_name, products.product_name, products.product_id, products.list_price FROM categories INNER JOIN products ON categories.category_id = products.category_id WHERE categories.category_id = 7";
                SqlCommand command = new SqlCommand(sqlquery, conn);
                conn.Open();
                adCate = new SqlDataAdapter(command);
                dtCate = new DataTable();
                adCate.Fill(dtCate);
                dtGridView.DataSource = dtCate;
                conn.Close();

            }
            catch (SqlException)
            {
                MessageBox.Show(" Cannot connect data from categories and product! ", " Error ");
            }

        }

        private void btCleasingmilk_Click(object sender, EventArgs e)
        {
            //Create connection
            try
            {
                conn = new SqlConnection(connstr);

                string sqlquery = "SELECT categories.category_id, categories.category_name, products.product_name, products.product_id, products.list_price FROM categories INNER JOIN products ON categories.category_id = products.category_id WHERE categories.category_id = 8";
                SqlCommand command = new SqlCommand(sqlquery, conn);
                conn.Open();
                adCate = new SqlDataAdapter(command);
                dtCate = new DataTable();
                adCate.Fill(dtCate);
                dtGridView.DataSource = dtCate;
                conn.Close();

            }
            catch (SqlException)
            {
                MessageBox.Show(" Cannot connect data from categories and product! ", " Error ");
            }

        }

        private void btSkinlotion_Click(object sender, EventArgs e)
        {
            //Create connection
            try
            {
                conn = new SqlConnection(connstr);

                string sqlquery = "SELECT categories.category_id, categories.category_name, products.product_name, products.product_id, products.list_price FROM categories INNER JOIN products ON categories.category_id = products.category_id WHERE categories.category_id = 9";
                SqlCommand command = new SqlCommand(sqlquery, conn);
                conn.Open();
                adCate = new SqlDataAdapter(command);
                dtCate = new DataTable();
                adCate.Fill(dtCate);
                dtGridView.DataSource = dtCate;
                conn.Close();

            }
            catch (SqlException)
            {
                MessageBox.Show(" Cannot connect data from categories and product! ", " Error ");
            }

        }

        private void btLiquidfoundtion_Click(object sender, EventArgs e)
        {
            //Create connection
            try
            {
                conn = new SqlConnection(connstr);

                string sqlquery = "SELECT categories.category_id, categories.category_name, products.product_name, products.product_id, products.list_price FROM categories INNER JOIN products ON categories.category_id = products.category_id WHERE categories.category_id = 10";
                SqlCommand command = new SqlCommand(sqlquery, conn);
                conn.Open();
                adCate = new SqlDataAdapter(command);
                dtCate = new DataTable();
                adCate.Fill(dtCate);
                dtGridView.DataSource = dtCate;
                conn.Close();

            }
            catch (SqlException)
            {
                MessageBox.Show(" Cannot connect data from categories and product! ", " Error ");
            }

        }

        

        private void btPowde_Click(object sender, EventArgs e)
        {
            //Create connection
            try
            {
                conn = new SqlConnection(connstr);

                string sqlquery = "SELECT categories.category_id, categories.category_name, products.product_name, products.product_id, products.list_price FROM categories INNER JOIN products ON categories.category_id = products.category_id WHERE categories.category_id = 12";
                SqlCommand command = new SqlCommand(sqlquery, conn);
                conn.Open();
                adCate = new SqlDataAdapter(command);
                dtCate = new DataTable();
                adCate.Fill(dtCate);
                dtGridView.DataSource = dtCate;
                conn.Close();

            }
            catch (SqlException)
            {
                MessageBox.Show(" Cannot connect data from categories and product! ", " Error ");
            }

        }

        private void btLoosePowder_Click(object sender, EventArgs e)
        {
            //Create connection
            try
            {
                conn = new SqlConnection(connstr);

                string sqlquery = "SELECT categories.category_id, categories.category_name, products.product_name, products.product_id, products.list_price FROM categories INNER JOIN products ON categories.category_id = products.category_id WHERE categories.category_id = 13";
                SqlCommand command = new SqlCommand(sqlquery, conn);
                conn.Open();
                adCate = new SqlDataAdapter(command);
                dtCate = new DataTable();
                adCate.Fill(dtCate);
                dtGridView.DataSource = dtCate;
                conn.Close();

            }
            catch (SqlException)
            {
                MessageBox.Show(" Cannot connect data from categories and product! ", " Error ");
            }

        }

        private void btPressedPowder_Click(object sender, EventArgs e)
        {
            //Create connection
            try
            {
                conn = new SqlConnection(connstr);

                string sqlquery = "SELECT categories.category_id, categories.category_name, products.product_name, products.product_id, products.list_price FROM categories INNER JOIN products ON categories.category_id = products.category_id WHERE categories.category_id = 14";
                SqlCommand command = new SqlCommand(sqlquery, conn);
                conn.Open();
                adCate = new SqlDataAdapter(command);
                dtCate = new DataTable();
                adCate.Fill(dtCate);
                dtGridView.DataSource = dtCate;
                conn.Close();

            }
            catch (SqlException)
            {
                MessageBox.Show(" Cannot connect data from categories and product! ", " Error ");
            }

        }

        private void btLuminouspowder_Click(object sender, EventArgs e)
        {
            //Create connection
            try
            {
                conn = new SqlConnection(connstr);

                string sqlquery = "SELECT categories.category_id, categories.category_name, products.product_name, products.product_id, products.list_price FROM categories INNER JOIN products ON categories.category_id = products.category_id WHERE categories.category_id = 15";
                SqlCommand command = new SqlCommand(sqlquery, conn);
                conn.Open();
                adCate = new SqlDataAdapter(command);
                dtCate = new DataTable();
                adCate.Fill(dtCate);
                dtGridView.DataSource = dtCate;
                conn.Close();

            }
            catch (SqlException)
            {
                MessageBox.Show(" Cannot connect data from categories and product! ", " Error ");
            }

        }

        private void btforsensitiveskin_Click(object sender, EventArgs e)
        {
            //Create connection
            try
            {
                conn = new SqlConnection(connstr);

                string sqlquery = "SELECT categories.category_id, categories.category_name, products.product_name, products.product_id, products.list_price FROM categories INNER JOIN products ON categories.category_id = products.category_id WHERE categories.category_id = 16";
                SqlCommand command = new SqlCommand(sqlquery, conn);
                conn.Open();
                adCate = new SqlDataAdapter(command);
                dtCate = new DataTable();
                adCate.Fill(dtCate);
                dtGridView.DataSource = dtCate;
                conn.Close();

            }
            catch (SqlException)
            {
                MessageBox.Show(" Cannot connect data from categories and product! ", " Error ");
            }

        }

        private void btFordryskin_Click(object sender, EventArgs e)
        {
            //Create connection
            try
            {
                conn = new SqlConnection(connstr);

                string sqlquery = "SELECT categories.category_id, categories.category_name, products.product_name, products.product_id, products.list_price FROM categories INNER JOIN products ON categories.category_id = products.category_id WHERE categories.category_id = 17";
                SqlCommand command = new SqlCommand(sqlquery, conn);
                conn.Open();
                adCate = new SqlDataAdapter(command);
                dtCate = new DataTable();
                adCate.Fill(dtCate);
                dtGridView.DataSource = dtCate;
                conn.Close();

            }
            catch (SqlException)
            {
                MessageBox.Show(" Cannot connect data from categories and product! ", " Error ");
            }

        }

        private void btFornormalskin_Click(object sender, EventArgs e)
        {
            //Create connection
            try
            {
                conn = new SqlConnection(connstr);

                string sqlquery = "SELECT categories.category_id, categories.category_name, products.product_name, products.product_id, products.list_price FROM categories INNER JOIN products ON categories.category_id = products.category_id WHERE categories.category_id = 18";
                SqlCommand command = new SqlCommand(sqlquery, conn);
                conn.Open();
                adCate = new SqlDataAdapter(command);
                dtCate = new DataTable();
                adCate.Fill(dtCate);
                dtGridView.DataSource = dtCate;
                conn.Close();

            }
            catch (SqlException)
            {
                MessageBox.Show(" Cannot connect data from categories and product! ", " Error ");
            }

        }

        private void btHydrating_Click(object sender, EventArgs e)
        {
            //Create connection
            try
            {
                conn = new SqlConnection(connstr);

                string sqlquery = "SELECT categories.category_id, categories.category_name, products.product_name, products.product_id, products.list_price FROM categories INNER JOIN products ON categories.category_id = products.category_id WHERE categories.category_id = 19";
                SqlCommand command = new SqlCommand(sqlquery, conn);
                conn.Open();
                adCate = new SqlDataAdapter(command);
                dtCate = new DataTable();
                adCate.Fill(dtCate);
                dtGridView.DataSource = dtCate;
                conn.Close();

            }
            catch (SqlException)
            {
                MessageBox.Show(" Cannot connect data from categories and product! ", " Error ");
            }

        }

        private void btOilfree_Click(object sender, EventArgs e)
        {
            //Create connection
            try
            {
                conn = new SqlConnection(connstr);

                string sqlquery = "SELECT categories.category_id, categories.category_name, products.product_name, products.product_id, products.list_price FROM categories INNER JOIN products ON categories.category_id = products.category_id WHERE categories.category_id = 20";
                SqlCommand command = new SqlCommand(sqlquery, conn);
                conn.Open();
                adCate = new SqlDataAdapter(command);
                dtCate = new DataTable();
                adCate.Fill(dtCate);
                dtGridView.DataSource = dtCate;
                conn.Close();

            }
            catch (SqlException)
            {
                MessageBox.Show(" Cannot connect data from categories and product! ", " Error ");
            }

        }

        private void btBronzer_Click(object sender, EventArgs e)
        {

            //Create connection
            try
            {
                conn = new SqlConnection(connstr);

                string sqlquery = "SELECT categories.category_id, categories.category_name, products.product_name, products.product_id, products.list_price FROM categories INNER JOIN products ON categories.category_id = products.category_id WHERE categories.category_id = 11";
                SqlCommand command = new SqlCommand(sqlquery, conn);
                conn.Open();
                adCate = new SqlDataAdapter(command);
                dtCate = new DataTable();
                adCate.Fill(dtCate);
                dtGridView.DataSource = dtCate;
                conn.Close();

            }
            catch (SqlException)
            {
                MessageBox.Show(" Cannot connect data from categories and product! ", " Error ");
            }

        }
    }
}
