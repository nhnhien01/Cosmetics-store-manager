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
    public partial class StockForm : Form
    {
        public StockForm()
        {
            InitializeComponent();
        }

        private void StockForm_Load(object sender, EventArgs e)
        {
            LoadData();
        }
        //Sql setting
        string connstr = "Data Source =DESKTOP-RG0O9U0\\SQLEXPRESS;Initial Catalog =CosmeticStore; Integrated Security = True";
        SqlConnection conn = null;
        SqlDataAdapter adStock = null;
        DataTable dtStock = null;
        bool Add = false;

        //General methods
        void ResetAllTextBox()
        {
            cbStore.ResetText();
            txtProID.ResetText();
            txtQuantity.ResetText();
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
                adStock = new SqlDataAdapter("SELECT * FROM stocks", conn);
                dtStock = new DataTable();
                adStock.Fill(dtStock);
                dtGridView.DataSource = dtStock;

                //cbStore setting
                cbStore.Items.Clear();
                IList<string> slist = new List<string>();
                foreach (DataRow dr in dtStock.Rows)
                {
                    slist.Add(dr[0].ToString());
                }
                slist = slist.Distinct().ToList();
                cbStore.DataSource = slist;
            }
            catch (SqlException)
            {
                MessageBox.Show(" Cannot connect data from stocks! ", " Error ");
            }
        }
        void CheckStoreIDExit()
        {
            //Open connection
            if (conn.State == ConnectionState.Open)
                conn.Close();
            conn.Open();
            SqlCommand cmd = new SqlCommand();
            try
            {
                //Sql command
                cmd.Connection = conn;
                cmd.CommandType = CommandType.Text;

                //Check Store ID and Product ID
                cmd.CommandText = "SELECT Count(*) FROM stocks WHERE store_id = '" + cbStore.Text + "'";
                if (cbStore.Text == "")
                {
                    MessageBox.Show(" Please input Store ID! ", " Command ");
                }
                else
                {
                    txtProID.Focus();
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

        void CheckProductIDExit()
        {
            //Open connection
            if (conn.State == ConnectionState.Open)
                conn.Close();
            conn.Open();
            SqlCommand cmd = new SqlCommand();
            try
            {
                //Sql command
                cmd.Connection = conn;
                cmd.CommandType = CommandType.Text;

                //Check Store ID and Product ID
                cmd.CommandText = "SELECT Count(*) FROM stocks WHERE product_id = '" + txtProID.Text + "' AND store_id = '" + cbStore.Text + "'";
                int nCount;
                nCount = Int32.Parse(cmd.ExecuteScalar().ToString());
                if (nCount > 0)
                {
                    MessageBox.Show(" Store ID and Product ID : " + cbStore.Text + " and " + txtProID.Text + " existed. Input again!", " Warning ");
                    txtProID.ResetText();
                    txtProID.Focus();
                }
                else if (txtProID.Text == "")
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
                MessageBox.Show(" Data query error! ", " Error ");
            }
            finally
            {
                conn.Close();
            }
        }
        //Button control
        private void btAdd_Click(object sender, EventArgs e)
        {
            Add = true;
            ResetAllTextBox();
            SetBtEdit_On();
            cbStore.Focus();


        }

        private void btEdit_Click(object sender, EventArgs e)
        {
            Add = false;
            dtGridView_CellClick(null, null);
            SetBtEdit_On();
            cbStore.Focus();

        }

        private void btSave_Click(object sender, EventArgs e)
        {
            if (!cbStore.Text.Trim().Equals(""))
            {
                //Open connection
                if (conn.State == ConnectionState.Open)
                    conn.Close();
                conn.Open();
                SqlCommand cmd = new SqlCommand();

                //Add
                if (Add)
                {
                    cmd.Connection = conn;
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "INSERT INTO stocks VALUES('" + cbStore.Text + "','" + txtProID.Text + "','" + txtQuantity.Text + "')";

                    cmd.ExecuteNonQuery();
                    conn.Close();

                    LoadData();
                    MessageBox.Show(" Add data successfully! ", " Announcement ");
                }

                //Edit
                else
                {
                    try
                    {
                        cmd.Connection = conn;
                        cmd.CommandType = CommandType.Text;
                        int r = dtGridView.CurrentCell.RowIndex;
                        string StoreID = dtGridView.Rows[r].Cells[0].Value.ToString();
                        string ProID = dtGridView.Rows[r].Cells[1].Value.ToString();

                        cmd.CommandText = "UPDATE stocks SET " + "'quantity ='" + txtQuantity.Text + "'WHERE store_id = '" + StoreID + "', product_id = '" + ProID + "'";

                        cmd.ExecuteNonQuery();

                        LoadData();

                        MessageBox.Show(" Successfully! Your edit has been saved! ", " Announcement ");
                        conn.Close();
                    }
                    catch (SqlException)
                    {
                        MessageBox.Show(" Fail edition!", " Error ");
                    }
                }
            }
            else if (cbStore.Text == "" || txtProID.Text == "")
            {
                MessageBox.Show(" Input StoreID and ProductID! ", " Command ");
                cbStore.ResetText();
                cbStore.Focus();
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
                if (conn.State == ConnectionState.Open)
                    conn.Close();
                conn.Open();
                try
                {
                    SqlCommand cmd = new SqlCommand();
                    cmd.Connection = conn;
                    cmd.CommandType = CommandType.Text;

                    int r = dtGridView.CurrentCell.RowIndex;
                    string StoreID = dtGridView.Rows[r].Cells[0].Value.ToString();
                    string ProID = dtGridView.Rows[r].Cells[1].Value.ToString();

                    cmd.CommandText = "DELETE FROM stocks WHERE store_id ='" + StoreID + "'AND product_id = '" + ProID + "'";
                    cmd.CommandType = CommandType.Text;

                    cmd.ExecuteNonQuery();

                    LoadData();

                    MessageBox.Show(" Delete Successfully! StoreID = " + StoreID + " and Product ID = " + ProID + "!");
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

        private void dtGridView_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int r = dtGridView.CurrentCell.RowIndex;
            cbStore.Text = dtGridView.Rows[r].Cells[0].Value.ToString();
            txtProID.Text = dtGridView.Rows[r].Cells[1].Value.ToString();
            txtQuantity.Text = dtGridView.Rows[r].Cells[2].Value.ToString();
            btEdit.Enabled = true;

        }

        private void txtProID_Leave(object sender, EventArgs e)
        {

            if (Add == true)
            {
                CheckProductIDExit();
            }

        }

        private void btReload_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        private void cbStore_Leave(object sender, EventArgs e)
        {
            if (Add == true)
            {
                CheckStoreIDExit();
            }

        }
    }
}
