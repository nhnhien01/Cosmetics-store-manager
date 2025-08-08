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


namespace Project_003
{
    public partial class BrandForm : Form
    {
        public BrandForm()
        {
            InitializeComponent();
        }
        //Sql setting
        string connstr = "Data Source =DESKTOP-RG0O9U0\\SQLEXPRESS;Initial Catalog =CosmeticStore; Integrated Security = True";
        SqlConnection conn = null;
        SqlDataAdapter adBrand = null;
        DataTable dtBrand = null;
        bool Add = false;
        //General methods

        void ResetAllTextBox()
        {
            txtBraID.ResetText();
            txtBraName.ResetText();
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
            //btEdit.Enabled = true;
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
                adBrand = new SqlDataAdapter("SELECT * FROM brands", conn);
                dtBrand = new DataTable();
                adBrand.Fill(dtBrand);
                dtGridView.DataSource = dtBrand;
            }
            catch (SqlException)
            {
                MessageBox.Show(" Cannot connect data from brands! ", " Error ");
            }
        }

        //Check brand ID exit
        void CheckBrandIDExit()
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
                cmd.CommandText = "SELECT Count(*) FROM brands WHERE brand_id = '" + txtBraID.Text + "'";
                int nCount;
                nCount = Int32.Parse(cmd.ExecuteScalar().ToString());
                if (nCount > 0 && !txtBraID.Text.Trim().Equals(""))
                {
                    MessageBox.Show("Brand ID: " + txtBraID.Text + " existed. Input again!", " Warning ");

                    txtBraID.ResetText();
                    txtBraID.Focus();
                }
                else if (txtBraID.Text == "")
                {
                    MessageBox.Show(" Please input Brand ID! ", " Command ");
                }
                else
                {
                    txtBraName.Focus();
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

        //Check brand name exit
        void CheckBrandNameExit()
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

                //Check brand Name
                cmd.CommandText = "SELECT Count(*) FROM brands WHERE brand_name = '" + txtBraName.Text + "'";
                int nCount;
                nCount = Int32.Parse(cmd.ExecuteScalar().ToString());
                if (nCount > 0 && !txtBraName.Text.Trim().Equals(""))
                {
                    MessageBox.Show("Brand name: " + txtBraName.Text + " existed. Input again!");
                    txtBraName.ResetText();
                    txtBraName.Focus();
                }
                else if (txtBraName.Text == "")
                {
                    MessageBox.Show(" Please input Brand Name! ", " Command ");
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


        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Brand_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void btAdd_Click(object sender, EventArgs e)
        {
            Add = true;
            ResetAllTextBox();
            SetBtEdit_On();
            txtBraID.Focus();

        }

        private void btEdit_Click(object sender, EventArgs e)
        {
            Add = false;
            dtGridView_CellClick(null, null);
            SetBtEdit_On();
            txtBraID.Focus();

        }

        private void btSave_Click(object sender, EventArgs e)
        {
            if (!txtBraID.Text.Trim().Equals(""))
            {
                // Open connection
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
                        cmd.CommandText = "INSERT INTO brands VALUES('" + txtBraID.Text + "','" + txtBraName.Text + "')";
                        cmd.ExecuteNonQuery();

                        //Reload data from gridview
                        LoadData();

                        MessageBox.Show(" Add data successfully!", "Announcement");
                    }
                    catch (SqlException)
                    {
                        MessageBox.Show(" Insert failed! ", " Error");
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
                        string BrandID = dtGridView.Rows[r].Cells[0].Value.ToString();
                        //Sql command
                        cmd.CommandText = "UPDATE brands SET " + "brand_id='" + txtBraID.Text + "', brand_name='" + txtBraName.Text + "'WHERE brand_id = '" + BrandID + "'";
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
                MessageBox.Show(" There does not exist Brand ID! Input Brand ID! ", " Command ");
                txtBraID.Focus();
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
                    string BrandID = dtGridView.Rows[r].Cells[0].Value.ToString();
                    // Sql command
                    cmd.CommandText = "DELETE FROM brands WHERE brand_id='" + BrandID + "'";
                    cmd.CommandType = CommandType.Text;
                    //Run sql command
                    cmd.ExecuteNonQuery();
                    //Update
                    LoadData();

                    MessageBox.Show(" Delete Successfully! BrandID = " + BrandID + "!");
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

        private void txtBraID_Leave(object sender, EventArgs e)
        {
            if (Add == true)
            {
                CheckBrandIDExit();
            }

        }

        private void txtBraName_Leave(object sender, EventArgs e)
        {
            if (Add == true)
            {
                CheckBrandNameExit();
            }

        }

        private void dtGridView_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            //Take current row
            int r = dtGridView.CurrentCell.RowIndex;
            txtBraID.Text = dtGridView.Rows[r].Cells[0].Value.ToString();
            txtBraName.Text = dtGridView.Rows[r].Cells[1].Value.ToString();

        }
    }
}
