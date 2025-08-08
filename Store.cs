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
    public partial class Store : Form
    {
        public Store()
        {
            InitializeComponent();
            
        }
        // Chuỗi kết nối
        string connstr = "Data Source =DESKTOP-RG0O9U0\\SQLEXPRESS;Initial Catalog =CosmeticStore; Integrated Security = True";
   
        SqlConnection conn = null;
        // Đối tượng đưa dữ liệu vào Data Table SqlStore
        SqlDataAdapter adStore = null;
        // Đối tượng hiển thị dữ liệu lên Form
        DataTable dtStore = null;
        // Khai báo biến kiểm tra việc Thêm hay Sửa dữ liệu
        bool Add = false;
        void ResetAllTextBox()
        {
            txtStoreID.ResetText();
            txtStoreName.ResetText();
            txtEmail.ResetText();
            txtPhone.ResetText();
            txtStreet.ResetText();
            txtDistrictName.ResetText();
            txtCommuneName.ResetText();
            txtProvinceName.ResetText();
        }
        void SetBtEdit_On()
        {
            btSave.Enabled = true;
            btCancel.Enabled = true;
            grPanel.Enabled = true;
            // Enable các control Add, Edit, Delete, Exit...
            btAdd.Enabled = false;
            btExit.Enabled = false;
            btDelete.Enabled = false;
            btReload.Enabled = false;
            dtGridview.Enabled = false;
        }
        void SetBtEdit_Off()
        {
            btSave.Enabled = false;
            btCancel.Enabled = false;
            grPanel.Enabled = false;

            // Enable các control Add, Edit, Delete, Exit...
            btAdd.Enabled = true;
            btExit.Enabled = true;
            btDelete.Enabled = true;
            btReload.Enabled = true;
            dtGridview.Enabled = true;
            Add = false;
        }
        void LoadData()
        {
            ResetAllTextBox();
            SetBtEdit_Off();
            // Không kích hoạt các control Save, Cancel, Panel chưa các text
            //Tạo kết nối
            try
            {
                conn = new SqlConnection(connstr);
                adStore = new SqlDataAdapter("SELECT * FROM stores", conn);
                dtStore = new DataTable();
                adStore.Fill(dtStore);
                dtGridview.DataSource = dtStore;
            }
            catch (SqlException)
            {
                MessageBox.Show(" Cannot connect data from Store! ", " Error ");
            }

        }
        void CheckStoreIDExit()
        {
            // Mở kết nối
            if (conn.State == ConnectionState.Open)
                conn.Close();
            conn.Open();
            SqlCommand cmd = new SqlCommand();
            try
            {
                // Thực hiện lệnh
                cmd.Connection = conn;
                cmd.CommandType = CommandType.Text;
                // Lệnh kiem tra thanh pho ton tai ?
                cmd.CommandText = "SELECT Count(*) FROM stores WHERE store_id = '" +
                txtStoreID.Text.Trim() + "'";
                int nCount;
                nCount = Int32.Parse(cmd.ExecuteScalar().ToString());
                if (nCount > 0)
                {
                    MessageBox.Show("StoreID (" + txtStoreID.Text.Trim() + ") Data already exists. Please re-enter!");
                    txtStoreID.ResetText();
                    txtStoreID.Focus();
                }
                else
                {
                    txtStoreName.Focus();
                }
            }
            catch (SqlException)
            {
                MessageBox.Show("Error!");
            }

            finally
            {
                conn.Close();
            }
        }
        void CheckStoreNameExit()
        {
            // Mở kết nối
            if (conn.State == ConnectionState.Open)
                conn.Close();
            conn.Open();
            SqlCommand cmd = new SqlCommand();
            try
            {
                // Thực hiện lệnh
                cmd.Connection = conn;
                cmd.CommandType = CommandType.Text;
                // Lệnh kiem tra thanh pho ton tai ?
                cmd.CommandText = "SELECT Count(*) FROM stores WHERE store_name = '" +
                txtStoreName.Text.Trim() + "'";
                int nCount;
                nCount = Int32.Parse(cmd.ExecuteScalar().ToString());
                if (nCount > 0)
                {
                    MessageBox.Show("Store name (" + txtStoreName.Text.Trim() + ") Data already exists. Please re-enter!");
                    txtStoreName.ResetText();
                    txtStoreName.Focus();
                }
                else
                {
                    txtPhone.Focus();
                }
            }
            catch (SqlException)
            {
                MessageBox.Show("Error!");
            }
            finally
            {
                conn.Close();
            }
        }



        private void txtEmail_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtStoreID_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtStoreID_Leave(object sender, EventArgs e)
        {
            if (Add)
            {
                CheckStoreIDExit();
            }
        }

        private void txtStoreName_Leave(object sender, EventArgs e)
        {
            if (Add)
            {
                CheckStoreNameExit();
            }
        }

        private void Store_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void btAdd_Click(object sender, EventArgs e)
        {
            // Kich hoạt biến Them
            Add = true;
            // Xóa trống các đối tượng trong Panel
            ResetAllTextBox();
            // Kích hoạt chế độ nhập/sửa dữ liệu
            SetBtEdit_On();
            // Đưa con trỏ đến đầu TextBox Stores ID
            txtStoreID.Focus();
        }

        

        private void btSave_Click(object sender, EventArgs e)
        {
            if (!txtStoreID.Text.Trim().Equals(""))
            {
                // Mở kết nối
                if (conn.State == ConnectionState.Open)
                    conn.Close();
                conn.Open();
                SqlCommand cmd = new SqlCommand();
                if (Add) // Thêm dữ liệu
                {
                    try
                    {
                        // Thực hiện lệnh
                        cmd.Connection = conn;
                        cmd.CommandType = CommandType.Text;
                        // Lệnh Insert InTo
                        cmd.CommandText = "INSERT INTO stores VALUES('" + txtStoreID.Text
                        + "','" + txtStoreName.Text + "','" + txtPhone.Text + "','" +
                        txtEmail.Text + "','" + txtStreet.Text + "','" + txtDistrictName.Text +
                        "','" + txtCommuneName.Text + "','" + txtProvinceName.Text + "')";
                        cmd.ExecuteNonQuery();
                        // Load lại dữ liệu trên DataGridView
                        LoadData();
                        // Thông báo
                        MessageBox.Show("Đã thêm dữ liệu thành công!");
                    }
                    catch (SqlException)
                    {
                        MessageBox.Show(cmd.CommandText);
                    }
                }
                else // sua doi
                {
                    try
                    {
                        cmd.Connection = conn;
                        cmd.CommandType = CommandType.Text;
                        // Thứ tự dòng hiện hành
                        int r = dtGridview.CurrentCell.RowIndex;// MaKH hiện hành
                        string strStoreID =
                        dtGridview.Rows[r].Cells[0].Value.ToString();
                        // Câu lệnh SQL
                        cmd.CommandText = "UPDATE stores SET " + "store_id='" +
                        txtStoreID.Text + "', store_name='" + txtStoreName.Text + "',phone ='" +
                        txtPhone.Text + "',email ='" + txtEmail.Text + "', street='" +
                        txtStreet.Text + "',city ='" + txtDistrictName.Text + "', state='" +
                        txtCommuneName.Text + "',zip_code='" + txtProvinceName.Text + "' WHERE store_id = '" + strStoreID + "'";

                        // Cập nhật cmd.ExecuteNonQuery();
                        // Load lại dữ liệu trên DataGridView
                        LoadData();
                        // Thông báo
                        MessageBox.Show("Đã sửa xong!");
                    }
                    catch (SqlException)
                    {
                        MessageBox.Show(cmd.CommandText);// "Không sửa được. Lỗi rồi!");

                    }
                }
                // Đóng kết nối15
                conn.Close();
            }
            else
            {
                MessageBox.Show("City data not available yet. Error!");
                txtStoreID.Focus();
            }
        }

        private void btCancel_Click(object sender, EventArgs e)
        {
            this.SetBtEdit_Off();
            ResetAllTextBox();
        }

        private void btDelete_Click(object sender, EventArgs e)
        {
            // Kiểm tra User có muốn xóa hàng dữ liệu
            DialogResult CheckYN;
            CheckYN = MessageBox.Show("Do You Want Delete?", "Reply", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (CheckYN == DialogResult.Yes)
            {
                // Mở kết nối
                if (conn.State == ConnectionState.Open)
                    conn.Close();
                conn.Open();
                try
                {
                    SqlCommand cmd = new SqlCommand();
                    cmd.Connection = conn;
                    cmd.CommandType = CommandType.Text;
                    // Lấy Row hiện tại
                    int r = dtGridview.CurrentCell.RowIndex;
                    // Store_ID của record hiện hành
                    string StoreID = dtGridview.Rows[r].Cells[0].Value.ToString();
                    // Lệnh truy vấn SQL
                    cmd.CommandText = "DELETE FROM stores WHERE store_id='" + StoreID +
                    "'";
                    cmd.CommandType = CommandType.Text;
                    // Thực hiện lệnh truy vấn
                    cmd.ExecuteNonQuery();
                    // Cập nhật lại dữ liệu trên DataGridView
                    LoadData();
                    // Thông báo
                    MessageBox.Show("Deleted StoreID Successfully =" + StoreID + ".");
                }
                catch (SqlException)
                {
                    MessageBox.Show("Can not delete Store now!.");
                }
                finally
                {
                    conn.Close();
                }
            }
            SetBtEdit_Off();
        }

        private void btExit_Click(object sender, EventArgs e)
        {

            DialogResult CheckExit = MessageBox.Show("Do You Want To Exit?", "Exit confirm!",
           MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (CheckExit == DialogResult.Yes) this.Close();
        }

        private void dtGridview_CellClick(object sender, DataGridViewCellEventArgs e)
        {

            // Lấy Row hiện tại
            int r = dtGridview.CurrentCell.RowIndex;
            // Chuyển thông tin từ Gridview lên các textbox ở panel
            txtStoreID.Text = dtGridview.Rows[r].Cells[0].Value.ToString();
            txtStoreName.Text = dtGridview.Rows[r].Cells[1].Value.ToString();
            txtPhone.Text = dtGridview.Rows[r].Cells[2].Value.ToString();
            txtEmail.Text = dtGridview.Rows[r].Cells[3].Value.ToString();
            txtStreet.Text = dtGridview.Rows[r].Cells[4].Value.ToString();
            txtDistrictName.Text = dtGridview.Rows[r].Cells[5].Value.ToString();
            txtCommuneName.Text = dtGridview.Rows[r].Cells[6].Value.ToString();
            txtProvinceName.Text = dtGridview.Rows[r].Cells[7].Value.ToString();
            
        }
    }
}
