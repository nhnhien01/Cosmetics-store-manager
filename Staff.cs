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
    public partial class StaffForm : Form
    {
        public StaffForm()
        {
            InitializeComponent();
        }


        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void Staff_Load(object sender, EventArgs e)
        {
            LoadData();
        }
        //Sql setting
        string connstr = "Data Source =DESKTOP-RG0O9U0\\SQLEXPRESS;Initial Catalog =CosmeticStore; Integrated Security = True";
        SqlConnection conn = null;
        SqlDataAdapter adStaff = null;
        DataTable dtStaff = null;
        bool Add = false;

        //General methods
        void ResetAllTextBox()
        {
            txtStaffID.ResetText();
            txtFName.ResetText();
            txtLName.ResetText();
            txtPhone.ResetText();
            txtEmail.ResetText();
            cbStaffType.ResetText();
            txtMID.ResetText();
            cbStoreID.ResetText();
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
                adStaff = new SqlDataAdapter("SELECT * FROM staffs", conn);
                dtStaff = new DataTable();
                adStaff.Fill(dtStaff);
                dtGridView.DataSource = dtStaff;

                //cbType setting
                IList<string> tlist = new List<string>();
                foreach (DataRow dr in dtStaff.Rows)
                {
                    tlist.Add(dr[5].ToString());
                }
                tlist = tlist.Distinct().ToList();
                cbStaffType.DataSource = tlist;

                //cbStore setting
                IList<string> slist = new List<string>();
                foreach (DataRow dr in dtStaff.Rows)
                {
                    slist.Add(dr[6].ToString());
                }
                slist = slist.Distinct().ToList();
                cbStoreID.DataSource = slist;
            }
            catch (SqlException)
            {
                MessageBox.Show(" Cannot connect data from staffs! ", " Error ");
            }
        }
        //Check staff ID exit
        void CheckStaffIDExit()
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
                cmd.CommandText = "SELECT Count(*) FROM staffs WHERE staff_id = '" + txtStaffID.Text + "'";
                int nCount;
                nCount = Int32.Parse(cmd.ExecuteScalar().ToString());

                if (nCount > 0 && !txtStaffID.Text.Trim().Equals(""))
                {
                    MessageBox.Show("Staff ID: " + txtStaffID.Text + " existed. Input again!", " Warning ");

                    cbStoreID.ResetText();
                    cbStoreID.Focus();
                }
                else if (txtStaffID.Text == "")
                {
                    MessageBox.Show(" Please input Staff ID! ", " Command ");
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
                MessageBox.Show(" Data query error! ", " Error ");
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
                if (txtLName.Text.Equals(""))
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
            cbStoreID.Focus();


        }

        private void btEdit_Click(object sender, EventArgs e)
        {
            Add = false;
            dtGridView_CellClick(null, null);
            SetBtEdit_On();
            cbStoreID.Focus();

        }

        private void btSave_Click(object sender, EventArgs e)
        {


            if (!txtStaffID.Text.Trim().Equals(""))
            {
                //Open connection
                if (conn.State == ConnectionState.Open)
                    conn.Close();
                conn.Open();
                SqlCommand cmd = new SqlCommand();

                if (Add)
                {
                    cmd.Connection = conn;
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "INSERT INTO staffs VALUES('" + txtStaffID.Text + "','" + txtFName.Text + "','" + txtLName.Text + "','" + txtEmail.Text + "','" + txtPhone.Text + "','" + cbStaffType.Text + "','" + cbStoreID.Text + "','" + txtMID.Text + "')";
                    cmd.ExecuteNonQuery();

                    LoadData();

                    MessageBox.Show(" Add data successfully!", "Announcement");
                }
                //Edit
                else
                {
                    try
                    {
                        cmd.Connection = conn;
                        cmd.CommandType = CommandType.Text;
                        int r = dtGridView.CurrentCell.RowIndex;
                        string StaffID = dtGridView.Rows[r].Cells[0].Value.ToString();
                        cmd.CommandText = "UPDATE staffs SET " + "staff_id='" + txtStaffID.Text + "', first_name='" + txtFName.Text + "', last_name ='" + txtLName.Text + "', email ='" + txtEmail.Text + "', phone ='" + txtPhone.Text + "', staff_type ='" + cbStaffType.Text + "', store_id ='" + cbStoreID.Text + "', manager_id ='" + txtMID.Text + "'WHERE staff_id = '" + StaffID + "'";

                        cmd.ExecuteNonQuery();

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
                MessageBox.Show(" There does not exist Staff ID! Input Staff ID! ", " Command ");
                txtStaffID.Focus();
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
                    string StaffID = dtGridView.Rows[r].Cells[0].Value.ToString();
                    // Sql command
                    cmd.CommandText = "DELETE FROM staffs WHERE staff_id ='" + StaffID + "'";
                    cmd.CommandType = CommandType.Text;
                    //Run sql command
                    cmd.ExecuteNonQuery();
                    //Update
                    LoadData();

                    MessageBox.Show(" Delete Successfully! Staff ID = " + StaffID + "!");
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
            txtStaffID.Text = dtGridView.Rows[r].Cells[0].Value.ToString();
            txtFName.Text = dtGridView.Rows[r].Cells[1].Value.ToString();
            txtLName.Text = dtGridView.Rows[r].Cells[2].Value.ToString();
            txtPhone.Text = dtGridView.Rows[r].Cells[4].Value.ToString();
            txtEmail.Text = dtGridView.Rows[r].Cells[3].Value.ToString();
            cbStaffType.Text = dtGridView.Rows[r].Cells[5].Value.ToString();
            cbStoreID.Text = dtGridView.Rows[r].Cells[6].Value.ToString();
            txtMID.Text = dtGridView.Rows[r].Cells[7].Value.ToString();
            btEdit.Enabled = true;

        }

        private void txtStaffID_Leave(object sender, EventArgs e)
        {
            if (Add == true)
            {
                CheckStaffIDExit();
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
