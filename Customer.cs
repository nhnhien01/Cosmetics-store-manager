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
    public partial class CustomerForm : Form
    {
        public CustomerForm()
        {
            InitializeComponent();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void CustomerForm_Load(object sender, EventArgs e)
        {
            LoadData();
        }
        //sql
        string connstr = "Data Source =DESKTOP-RG0O9U0\\SQLEXPRESS;Initial Catalog =CosmeticStore; Integrated Security = True";

        SqlConnection conn = null;
        SqlDataAdapter adCus = null;
        DataTable dtCus = null;
        bool Add = false;

        //General methods
        void ResetAllTextBox()
        {
            txtCID.ResetText();
            txtFName.ResetText();
            txtLName.ResetText();
            txtPhone.ResetText();
            txtEmail.ResetText();
            txtStreet.ResetText();
            txtComName.ResetText();
            txtDisName.ResetText();
            txtProName.ResetText();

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
                conn = new SqlConnection(connstr);
                adCus = new SqlDataAdapter("SELECT * FROM customers", conn);
                dtCus = new DataTable();
                adCus.Fill(dtCus);
                dtGridView.DataSource = dtCus;
            }
            catch (SqlException)
            {
                MessageBox.Show(" Cannot connect data from customers! ", " Error ");
            }
        }

        //Check customer ID exit
        void CheckCustomerIDExit()
        {
            //Open connection
            if (conn.State == ConnectionState.Open)
                conn.Close();
            conn.Open();
            SqlCommand cmd = new SqlCommand();

            try
            {
                cmd.Connection = conn;
                cmd.CommandType = CommandType.Text;

                // Check 
                cmd.CommandText = "SELECT Count(*) FROM customers WHERE customer_id = '" + txtCID.Text + "'";
                int nCount;
                nCount = Int32.Parse(cmd.ExecuteScalar().ToString());

                if (nCount > 0 && !txtCID.Text.Trim().Equals(""))
                {
                    MessageBox.Show("Customer ID: " + txtCID.Text + " existed. Input again!", " Warning ");

                    txtCID.ResetText();
                    txtCID.Focus();
                }
                else if (txtCID.Text == "")
                {
                    MessageBox.Show(" Please input Customer ID! ", " Command ");
                }
                else
                {
                    txtFName.Focus();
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

        //Check first name exit
        void CheckFirstNameExit()
        {
            //Open connection
            if (conn.State == ConnectionState.Open)
                conn.Close();
            conn.Open();
            SqlCommand cmd = new SqlCommand();
            try
            {
                cmd.Connection = conn;
                cmd.CommandType = CommandType.Text;

                //Check last name
                if (txtFName.Text.Trim().Equals(""))
                {
                    MessageBox.Show(" Please input First Name! ", " Command ");
                }
                else
                {
                    txtLName.Focus();
                }
            }
            catch (SqlException)
            {
                MessageBox.Show(" Data query error ", " Error ");
            }
            finally
            {
                conn.Close();
            }
        }

        //Check last name exit
        void CheckLastNameExit()
        {
            //Open connection
            if (conn.State == ConnectionState.Open)
                conn.Close();
            conn.Open();
            SqlCommand cmd = new SqlCommand();
            try
            {
                cmd.Connection = conn;
                cmd.CommandType = CommandType.Text;

                //Check last name
                if (txtLName.Text.Trim().Equals(""))
                {
                    MessageBox.Show(" Please input Last Name! ", " Command ");
                }
                else
                {
                    txtPhone.Focus();
                }
            }
            catch (SqlException)
            {
                MessageBox.Show(" Data query error ", " Error ");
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
            txtCID.Focus();

        }

        private void btEdit_Click(object sender, EventArgs e)
        {
            Add = false;
            dtGridView_CellClick(null, null);
            SetBtEdit_On();
            txtCID.Focus();

        }

        private void btSave_Click(object sender, EventArgs e)
        {
            if (!txtCID.Text.Trim().Equals(""))
            {
                //Open connection
                if (conn.State == ConnectionState.Open)
                    conn.Close();
                conn.Open();
                SqlCommand cmd = new SqlCommand();

                if (Add)
                {
                    try
                    {
                        cmd.Connection = conn;
                        cmd.CommandType = CommandType.Text;
                        cmd.CommandText = "INSERT INTO customers VALUES('" + txtCID.Text + "','" + txtFName.Text + "','" + txtLName.Text + "','" + txtPhone.Text + "','" + txtEmail.Text + "','" + txtStreet.Text + "','" + txtDisName.Text + "','" + txtComName.Text + "','" + txtProName.Text + "')";
                        cmd.ExecuteNonQuery();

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
                        int r = dtGridView.CurrentCell.RowIndex;
                        string CusID = dtGridView.Rows[r].Cells[0].Value.ToString();
                        cmd.CommandText = "UPDATE customers SET " + "customer_id='" + txtCID.Text + "', first_name='" + txtFName.Text + "', last_name ='" + txtLName.Text + "', phone ='" + txtPhone.Text + "', email ='" + txtEmail.Text + "', street ='" + txtStreet.Text + "', district_name='" + txtDisName.Text + "', commune_name='" + txtComName.Text + "', province_name='" + txtProName.Text + "', zip_code='" + "'WHERE customer_id = '" + CusID + "'";

                        cmd.ExecuteNonQuery();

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
                MessageBox.Show(" There does not exist Customer ID! Input Customer ID! ", " Command ");
                txtCID.Focus();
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
                    string CusID = dtGridView.Rows[r].Cells[0].Value.ToString();
                    // Sql command
                    cmd.CommandText = "DELETE FROM customers WHERE customer_id ='" + CusID + "'";
                    cmd.CommandType = CommandType.Text;
                    //Run sql command
                    cmd.ExecuteNonQuery();
                    //Update
                    LoadData();

                    MessageBox.Show(" Delete Successfully! Customer ID = " + CusID + "!");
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
            txtCID.Text = dtGridView.Rows[r].Cells[0].Value.ToString();
            txtFName.Text = dtGridView.Rows[r].Cells[1].Value.ToString();
            txtLName.Text = dtGridView.Rows[r].Cells[2].Value.ToString();
            txtPhone.Text = dtGridView.Rows[r].Cells[3].Value.ToString();
            txtEmail.Text = dtGridView.Rows[r].Cells[4].Value.ToString();
            txtStreet.Text = dtGridView.Rows[r].Cells[5].Value.ToString();
            txtComName.Text = dtGridView.Rows[r].Cells[7].Value.ToString();
            txtDisName.Text = dtGridView.Rows[r].Cells[6].Value.ToString();
            txtProName.Text = dtGridView.Rows[r].Cells[8].Value.ToString();
            btEdit.Enabled = true;

        }

        private void txtCID_Leave(object sender, EventArgs e)
        {

            if (Add == true)
            {
                CheckCustomerIDExit();
            }

        }

        private void txtFName_Leave(object sender, EventArgs e)
        {
            if (Add == true)
            {
                CheckFirstNameExit();
            }

        }

        private void txtLName_Leave(object sender, EventArgs e)
        {
            if (Add == true)
            {
                CheckLastNameExit();

            }
        }
    }
}
