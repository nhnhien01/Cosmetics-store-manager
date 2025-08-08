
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
    public partial class Product : Form
    {
        public Product()
        {
            InitializeComponent();
        }
        // Chuỗi kết nối
        string connstr = "Data Source =DESKTOP-RG0O9U0\\SQLEXPRESS;Initial Catalog =CosmeticStore; Integrated Security = True";
    
        SqlConnection conn = null;
        // Đối tượng đưa dữ liệu vào Data Table SqlStore
        SqlDataAdapter adProduct= null;
        // Đối tượng hiển thị dữ liệu lên Form
        DataTable dtProduct = null;
        // Khai báo biến kiểm tra việc Thêm hay Sửa dữ liệu
        bool Add = false;
        void ResetAllTextBox()
        {
            txtProID.ResetText();
            txtProName.ResetText();
            cbCaID.ResetText();
            cbBraID.ResetText();
            txtYear.ResetText();
            txtPrice.ResetText();
            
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
        void LoadData()
        {
            ResetAllTextBox();
            SetBtEdit_Off();

            //Create connection
            try
            {
                //Fill data gridview
                conn = new SqlConnection(connstr);
                adProduct = new SqlDataAdapter("SELECT * FROM products", conn);
                dtProduct = new DataTable();
                adProduct.Fill(dtProduct);
                dtGridView.DataSource = dtProduct;

                //cbCate setting
                IList<string> clist = new List<string>();
                foreach (DataRow dr in dtProduct.Rows)
                {
                    clist.Add(dr[3].ToString());
                }
                clist = clist.Distinct().ToList();
                cbCaID.DataSource = clist;

                //cbBrand setting
                IList<string> blist = new List<string>();
                foreach (DataRow dr in dtProduct.Rows)
                {
                    blist.Add(dr[2].ToString());
                }
                blist = blist.Distinct().ToList();
                cbBraID.DataSource = blist;
            }
            catch (SqlException)
            {
                MessageBox.Show(" Cannot connect data from products! ", " Error ");
            }
        }

        //Check Product ID exit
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
                cmd.CommandText = "SELECT Count(*) FROM products WHERE product_id = '" + txtProID.Text + "'";
                int nCount;
                nCount = Int32.Parse(cmd.ExecuteScalar().ToString());
                if (nCount > 0 && !txtProName.Text.Trim().Equals(""))
                {
                    MessageBox.Show("Product ID (" + txtProID.Text + ") existed. Input again!", " Warning ");
                    txtProID.ResetText();
                    txtProID.Focus();
                }
                else if (txtProID.Text == "")
                {
                    MessageBox.Show(" Please input Product ID! ", " Command ");
                }
                else
                {
                    txtProName.Focus();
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
        void CheckProductNameExit()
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

                //Check store ID
                cmd.CommandText = "SELECT Count(*) FROM products WHERE product_name = '" + txtProName.Text + "'";
                int nCount;
                nCount = Int32.Parse(cmd.ExecuteScalar().ToString());
                if (nCount > 0 && !txtProName.Text.Trim().Equals(""))
                {
                    MessageBox.Show("Product name: " + txtProName.Text + " existed. Input again!", " Warning ");
                    txtProName.ResetText();
                    txtProName.Focus();
                }
                else if (txtProName.Text == "")
                {
                    MessageBox.Show(" Please input Product Name! ", " Command ");
                }
                else
                {
                    cbBraID.Focus();
                }
            }
            catch (SqlException)
            {
                MessageBox.Show(" Data query error! ", " Error ");
            }
            finally
            {
                conn.Close();
            }
        }
        //Button control

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txtProID_TextChanged(object sender, EventArgs e)
        {
            
        }


        private void Product_Load(object sender, EventArgs e)
        {
            LoadData();
        }
        //Button control
        private void btAdd_Click(object sender, EventArgs e)
        {
            Add = true;
            ResetAllTextBox();
            SetBtEdit_On();
            txtProID.Focus();
        }

        private void btEdit_Click(object sender, EventArgs e)
        {
            Add = false;
            dtGridView_CellClick(null, null);
            SetBtEdit_On();
            txtProID.Focus();

        }

        private void btSave_Click(object sender, EventArgs e)
        {
            if (!txtProID.Text.Trim().Equals(""))
            {
                // Open connection
                if (conn.State == ConnectionState.Open)
                    conn.Close();
                conn.Open();
                SqlCommand cmd = new SqlCommand();

                if (Add)
                {

                    cmd.Connection = conn;
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "INSERT INTO products VALUES('" + txtProID.Text + "','" + txtProName.Text + "','" + cbBraID.Text + "','" + cbCaID.Text + "','" + txtYear.Text + "','" + txtPrice + "')";
                    cmd.ExecuteNonQuery();

                    //Reload data from gridview
                    LoadData();

                    MessageBox.Show(" Add data successfully!", "Announcement");

                }

                //if (Add)
                //{
                //    try
                //    {
                //        cmd.Connection = conn;
                //        cmd.CommandType = CommandType.Text;
                //        cmd.CommandText = "INSERT INTO products VALUES('" + txtProID.Text + "','" + txtProName.Text + "','" + cbBrand.Text + "','" + cbCate.Text + "','" + txtYear.Text + "','" + txtPrice + "')";
                //        cmd.ExecuteNonQuery();

                //        //Reload data from gridview
                //        LoadData();

                //        MessageBox.Show(" Add data successfully!", "Announcement");
                //    }
                //    catch (SqlException)
                //    {
                //        MessageBox.Show(" Insert failed! "," Error ");
                //    }
                //}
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
                        string ProID = dtGridView.Rows[r].Cells[0].Value.ToString();
                        //Sql command
                        cmd.CommandText = "UPDATE products SET " + "produc_id='" + txtProID.Text + "', product_name='" + txtProName.Text + "', brand_id ='" + cbBraID.Text + "', category_id ='" + cbCaID.Text + "', model_year='" + txtYear.Text + "', list_price ='" + txtPrice.Text + "'WHERE product_id = '" + ProID + "'";
                        //Update
                        cmd.ExecuteNonQuery();

                        //Reload data from gridview
                        LoadData();

                        MessageBox.Show(" Successful! Your edit has been saved! ", " Announcement ");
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
                MessageBox.Show(" There does not exist Product ID! Input Product ID! ", " Command ");
                txtProID.Focus();
            }

        }

        private void btCancel_Click(object sender, EventArgs e)
        {
            this.SetBtEdit_Off();
            ResetAllTextBox();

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
                    string ProID = dtGridView.Rows[r].Cells[0].Value.ToString();
                    // Sql command
                    cmd.CommandText = "DELETE FROM products WHERE product_id ='" + ProID + "'";
                    cmd.CommandType = CommandType.Text;
                    //Run sql command
                    cmd.ExecuteNonQuery();
                    //Update
                    LoadData();

                    MessageBox.Show(" Delete Successfully! Product ID = " + ProID + "!");
                }
                catch (SqlException)
                {
                    MessageBox.Show(" Cannot delete! ", " Announcement! ");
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

        private void dtGridView_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            //Take current row
            int r = dtGridView.CurrentCell.RowIndex;
            //Tranfer data from gridview into textboxs above
            txtProID.Text = dtGridView.Rows[r].Cells[0].Value.ToString();
            txtProName.Text = dtGridView.Rows[r].Cells[1].Value.ToString();
            cbBraID.Text = dtGridView.Rows[r].Cells[2].Value.ToString();
            cbCaID.Text = dtGridView.Rows[r].Cells[3].Value.ToString();
            txtYear.Text = dtGridView.Rows[r].Cells[4].Value.ToString();
            txtPrice.Text = dtGridView.Rows[r].Cells[5].Value.ToString();
            btEdit.Enabled = true;

        }

        private void txtProID_Leave(object sender, EventArgs e)
        {
            if (Add == true)
            {
                CheckProductIDExit();
            }

        }

        private void txtProName_Leave(object sender, EventArgs e)
        {
            if (Add == true)
            {
                CheckProductNameExit();
            }

        }
    }
}
