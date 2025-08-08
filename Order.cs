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
    public partial class Order : Form
    {
        public Order()
        {
            InitializeComponent();
        }
        //Sql setting
        string connstr = "Data Source =DESKTOP-RG0O9U0\\SQLEXPRESS;Initial Catalog =CosmeticStore; Integrated Security = True";
        SqlConnection conn = null;
        SqlDataAdapter adOrder = null;
        DataTable dtOrder = null;
        bool Add = false;

        private void Order_Load(object sender, EventArgs e)
        {
            LoadData();
        }
        void LoadData()
        {
            ResetAllBox();
            SetBtEdit_Off();
            dtpShipper.Enabled = false;
            //Create connection
            try
            {
                //Fill data gridview
                conn = new SqlConnection(connstr);
                adOrder = new SqlDataAdapter("SELECT * FROM orders", conn);
                dtOrder = new DataTable();
                adOrder.Fill(dtOrder);
                dtGridView.DataSource = dtOrder;

                //cbCusID setting
                customersTableAdapter.Fill(DsOrder.customers);
                IList<string> clist = new List<string>();
                foreach (DataRow dr in DsOrder.customers.Rows)
                {
                    clist.Add(dr[0].ToString());
                }
                clist = clist.Distinct().ToList();
                cbCusID.DataSource = clist;

                //cbStatus setting
                IList<string> oslist = new List<string>();
                foreach (DataRow dr in dtOrder.Rows)
                {
                    oslist.Add(dr[2].ToString());
                }
                oslist = oslist.Distinct().ToList();
                cbStatus.DataSource = oslist;

                //cbStore setting
                storesTableAdapter.Fill(DsOrder.stores);
                IList<string> slist = new List<string>();
                foreach (DataRow dr in DsOrder.stores.Rows)
                {
                    slist.Add(dr[0].ToString());
                }
                slist = slist.Distinct().ToList();
                cbSID.DataSource = slist;

                //cbStaff setting
                staffsTableAdapter.Fill(DsOrder.staffs);
                IList<string> stlist = new List<string>();
                foreach (DataRow dr in DsOrder.staffs.Rows)
                {
                    stlist.Add(dr[0].ToString());
                }
                stlist = stlist.Distinct().ToList();
                cbStaff.DataSource = stlist;

                //Datetime picker format setting
                dtpOrderDate.Format = DateTimePickerFormat.Custom;
                dtpOrderDate.CustomFormat = "yyyy-MM-dd";
                dtpRequired.Format = DateTimePickerFormat.Custom;
                dtpRequired.CustomFormat = "yyyy-MM-dd";
                dtpShipper.Format = DateTimePickerFormat.Custom;
                dtpShipper.CustomFormat = "yyyy-MM-dd";
            }
            catch (SqlException)
            {
                MessageBox.Show(" Cannot connect data from orders! ", " Error ");
            }
        }


        void ResetAllBox()
        {
            txtOID.ResetText();
            cbCusID.ResetText();
            cbSID.ResetText();
            cbStaff.ResetText();
            cbStatus.SelectedIndex = -1;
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
                cmd.CommandText = "SELECT Count(*) FROM orders WHERE order_id = '" + txtOID.Text + "'";
                int nCount;
                nCount = Int32.Parse(cmd.ExecuteScalar().ToString());
                if (nCount > 0)
                {
                    MessageBox.Show("Order ID: " + txtOID.Text + " existed. Input again!", " Warning ");

                    txtOID.ResetText();
                    txtOID.Focus();
                }
                else if (txtOID.Text == "")
                {
                    MessageBox.Show(" Please input Order ID! ", " Command ");
                }
                else
                {
                    cbCusID.Focus();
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

        private void dtGridView_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            //Take current row
            int r = dtGridView.CurrentCell.RowIndex;
            //Tranfer data from gridview into textboxs above
            txtOID.Text = dtGridView.Rows[r].Cells[0].Value.ToString();
            cbCusID.Text = dtGridView.Rows[r].Cells[1].Value.ToString();
            cbSID.Text = dtGridView.Rows[r].Cells[6].Value.ToString();
            cbStaff.Text = dtGridView.Rows[r].Cells[7].Value.ToString();
            cbStatus.Text = dtGridView.Rows[r].Cells[2].Value.ToString();
            dtpOrderDate.Text = dtGridView.Rows[r].Cells[3].Value.ToString();
            dtpRequired.Text = dtGridView.Rows[r].Cells[4].Value.ToString();
            dtpShipper.Text = dtGridView.Rows[r].Cells[5].Value.ToString();
            btEdit.Enabled = true;
        }

        private void btAdd_Click(object sender, EventArgs e)
        {
            Add = true;
            ResetAllBox();
            SetBtEdit_On();
            txtOID.Focus();

        }

        private void btEdit_Click(object sender, EventArgs e)
        {
            Add = false;
            dtGridView_CellClick(null, null);
            SetBtEdit_On();
            txtOID.Focus();

        }

        private void btSave_Click(object sender, EventArgs e)
        {
            if (!txtOID.Text.Trim().Equals(""))
            {
                // Open connection
                if (conn.State == ConnectionState.Open)
                    conn.Close();
                conn.Open();
                SqlCommand cmd = new SqlCommand();

                //Add
                if (Add)
                {
                    cmd.Connection = conn;
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "INSERT INTO orders VALUES('" + txtOID.Text + "','" + cbCusID.Text + "','" + cbStatus.Text + "','" + dtpOrderDate.Text + "','" + dtpRequired.Text + "','" + dtpShipper.Text + "','" + cbSID.Text + "','" + cbStaff.Text + "')";
                    cmd.ExecuteNonQuery();

                    //Reload data from gridview
                    LoadData();

                    MessageBox.Show(" Add data successfully!", "Announcement");
                    //try
                    //{

                    //}
                    //catch (SqlException)
                    //{
                    //    MessageBox.Show(" Insert failed!"," Error ");
                    //}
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
                        cmd.CommandText = "UPDATE orders SET " + "order_id ='" + txtOID.Text + "', customer_id ='" + cbCusID.Text + "', order_status ='" + cbStatus.Text + "', order_date ='" + dtpOrderDate.Text + "', required_date ='" + dtpRequired.Text + "', shipped_date ='" + dtpShipper.Text + "', store_id ='" + cbSID + "'staff_id = '" + cbStaff + "'WHERE order_id = '" + OrderID + "'";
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
                txtOID.Focus();
            }

        }

        private void btCancel_Click(object sender, EventArgs e)
        {
            this.SetBtEdit_Off();
            ResetAllBox();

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
                    cmd.CommandText = "DELETE FROM orders WHERE order_id='" + OrderID + "'";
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

        private void txtOID_Leave(object sender, EventArgs e)
        {
            if (Add == true)
            {
                CheckOrderIDExit();
            }

        }

        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {

        }
    }
}
