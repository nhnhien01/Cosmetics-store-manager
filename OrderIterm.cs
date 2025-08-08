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
    public partial class OrderIterm : Form
    {
        public OrderIterm()
        {
            InitializeComponent();
        }
        //Sql setting
        string connstr = "Data Source =DESKTOP-RG0O9U0\\SQLEXPRESS;Initial Catalog =CosmeticStore; Integrated Security = True";
        SqlConnection conn = null;
        SqlDataAdapter adOItem = null;
        DataTable dtOItem = null;
        bool Add = false;

        private void OderIterm_Load(object sender, EventArgs e)
        {
            LoadData();
        }
        void LoadData()
        {
            ResetAllBox();
            SetBtEdit_Off();

            //Create connection
            try
            {
                //Fill data gridview
                conn = new SqlConnection(connstr);
                adOItem = new SqlDataAdapter("SELECT * FROM order_items", conn);
                dtOItem = new DataTable();
                adOItem.Fill(dtOItem);
                dtGridView.DataSource = dtOItem;


                ////cbOID setting
                ordersTableAdapter.Fill(DsOrder.orders);
                IList<string> oilist = new List<string>();
                foreach (DataRow dr in DsOrder.orders.Rows)
                {
                    oilist.Add(dr[0].ToString());
                }
                oilist = oilist.Distinct().ToList();
                cbOID.DataSource = oilist;

                //cbProID setting
                productsTableAdapter.Fill(DsProduct.products);
                IList<string> plist = new List<string>();
                foreach (DataRow dr in DsProduct.products.Rows)
                {
                    plist.Add(dr[0].ToString());
                }
                plist = plist.Distinct().ToList();
                cbProID.DataSource = plist;
            }
            catch (SqlException)
            {
                MessageBox.Show(" Cannot connect data from orders! ", " Error ");
            }
        }


        void ResetAllBox()
        {
            cbOID.ResetText();
            cbProID.ResetText();
            txtQuantity.ResetText();
            txtPrice.ResetText();
            txtDiscount.ResetText();
        }

        void SetBtEdit_On()
        {
            btSave.Enabled = true;
            btCancel.Enabled = true;
            grPanel.Enabled = true;
            btAdd.Enabled = false;
            btEdit.Enabled = false;
            btDelete.Enabled = false;
            dtGridView.Enabled = false;
        }

        void SetBtEdit_Off()
        {
            btSave.Enabled = false;
            btCancel.Enabled = false;
            grPanel.Enabled = false;
            btAdd.Enabled = true;
            btEdit.Enabled = true;
            btDelete.Enabled = true;
            btReload.Enabled = true;
            dtGridView.Enabled = true;
            Add = false;
        }

        //Check order ID exit
        void CheckOrderIDExit()
        {
            //Open connection
            if (conn.State == ConnectionState.Open)
                conn.Close();
            conn.Open();
            SqlCommand cmd = new SqlCommand();
            try
            {
                //Perform
                cmd.Connection = conn;
                cmd.CommandType = CommandType.Text;
                // Check 
                if (cbOID.Text == "")
                {
                    MessageBox.Show(" Please input Order ID! ", " Command ");
                }
                else
                {
                    cbProID.Focus();
                }
            }
            catch (SqlException)
            {
                MessageBox.Show(" Data query error!", " Error ");
            }

            finally
            {
                conn.Close();
            }
        }

        //Check order ID exit
        void CheckProductIDExit()
        {
            //Open connection
            if (conn.State == ConnectionState.Open)
                conn.Close();
            conn.Open();
            SqlCommand cmd = new SqlCommand();
            try
            {
                //Perform
                cmd.Connection = conn;
                cmd.CommandType = CommandType.Text;
                // Check 
                if (cbProID.Text == "")
                {
                    MessageBox.Show(" Please input Product ID! ", " Command ");
                }
                else
                {
                    txtQuantity.Focus();
                }
            }
            catch (SqlException)
            {
                MessageBox.Show(" Data query error!", " Error ");
            }

            finally
            {
                conn.Close();
            }
        }

        private void btAdd_Click(object sender, EventArgs e)
        {
            Add = true;
            ResetAllBox();
            SetBtEdit_On();
            cbOID.Focus();
        }

        private void btEdit_Click(object sender, EventArgs e)
        {
            Add = false;
            dtGridView_CellClick(null, null);
            SetBtEdit_On();
            cbOID.Focus();
        }

        private void btSave_Click(object sender, EventArgs e)
        {
            if (!cbOID.Text.Trim().Equals(""))
            {
                // Open connection
                if (conn.State == ConnectionState.Open)
                    conn.Close();
                conn.Open();
                SqlCommand cmd = new SqlCommand();

                //Add
                if (Add)
                {
                    try
                    {
                        cmd.Connection = conn;
                        cmd.CommandType = CommandType.Text;
                        cmd.CommandText = "INSERT INTO order_items VALUES('" + cbOID.Text + "','" + cbProID.Text + "','" + txtQuantity.Text + "','" + txtPrice.Text + "','" + txtDiscount.Text + "')";
                        cmd.ExecuteNonQuery();

                        //Reload data from gridview
                        LoadData();

                        MessageBox.Show(" Add data successfully!", "Announcement");
                    }
                    catch (SqlException)
                    {
                        MessageBox.Show(" Insert failed!", " Error ");
                    }
                }

                //Edit
                else
                {
                    try
                    {
                        cmd.Connection = conn;
                        cmd.CommandType = CommandType.Text;

                        //Current line order
                        int r = dtGridView.CurrentCell.RowIndex;
                        //Current strore id
                        string OrderID = dtGridView.Rows[r].Cells[0].Value.ToString();
                        //Sql command
                        cmd.CommandText = "UPDATE orders SET " + "order_id ='" + cbOID.Text + "', product_id ='" + cbProID.Text + "', quantity ='" + txtQuantity.Text + "', price ='" + txtPrice.Text + "', discount ='" + txtDiscount.Text + "'WHERE order_id = '" + OrderID + "'";
                        //Update
                        cmd.ExecuteNonQuery();

                        //Reload data from gridview
                        LoadData();

                        MessageBox.Show(" Successfully! Your edit has been saved! ", " Announcement ");
                    }
                    catch (SqlException)
                    {
                        MessageBox.Show(" Fail edition!", " Error ");
                    }
                }

                //Close connection
                conn.Close();
            }
            else
            {
                MessageBox.Show(" There does not exist Order ID! Input Order ID! ", " Command ");
                cbOID.Focus();
            }
        }

        private void btDelete_Click(object sender, EventArgs e)
        {
            DialogResult CheckYN;
            CheckYN = MessageBox.Show(" Are you sure you want to delete this? ", " Delete Confirm ", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (CheckYN == DialogResult.Yes)
            {
                //Open connection
                if (conn.State == ConnectionState.Open)
                    conn.Close();
                conn.Open();
                try
                {
                    SqlCommand cmd = new SqlCommand();
                    cmd.Connection = conn;
                    cmd.CommandType = CommandType.Text;
                    //Take current row
                    int r = dtGridView.CurrentCell.RowIndex;
                    string OrderID = dtGridView.Rows[r].Cells[0].Value.ToString();
                    // Sql command
                    cmd.CommandText = "DELETE FROM order_items WHERE order_id='" + OrderID + "'";
                    cmd.CommandType = CommandType.Text;
                    //Run sql command
                    cmd.ExecuteNonQuery();
                    //Update
                    LoadData();

                    MessageBox.Show(" Delete Successfully! Order ID = " + OrderID + "!");
                }
                catch (SqlException)
                {
                    MessageBox.Show(" Cannot delete! ", " Announcement ");
                }
                finally
                {
                    conn.Close();
                }
            }
            SetBtEdit_Off();
        }

        private void btReload_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        private void btCancel_Click(object sender, EventArgs e)
        {
            this.SetBtEdit_Off();
            ResetAllBox();
        }

        private void cbOID_Leave(object sender, EventArgs e)
        {
            if (Add == true)
            {
                CheckOrderIDExit();
            }
        }

        private void cbProID_Leave(object sender, EventArgs e)
        {
            if (Add == true)
            {
                CheckProductIDExit();
            }
        }

        private void dtGridView_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            //Take current row
            int r = dtGridView.CurrentCell.RowIndex;
            //Tranfer data from gridview into textboxs above
            cbOID.Text = dtGridView.Rows[r].Cells[0].Value.ToString();
            cbProID.Text = dtGridView.Rows[r].Cells[1].Value.ToString();
            txtQuantity.Text = dtGridView.Rows[r].Cells[2].Value.ToString();
            txtPrice.Text = dtGridView.Rows[r].Cells[3].Value.ToString();
            txtDiscount.Text = dtGridView.Rows[r].Cells[4].Value.ToString();
        }
    }
}
