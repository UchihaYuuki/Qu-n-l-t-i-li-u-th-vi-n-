using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using System.Data.SqlClient;

namespace ĐỒ_ÁN_Xây_dựng_ứng_dụng_Quản_lý_sách__tài_liệu_thư_viện
{
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
        }
        SqlConnection conn = new SqlConnection(@"Data Source=LAPTOP-D6P3RQDB\MSSQLSERVER04;Initial Catalog=QuanLyThuVien;Integrated Security=True;");
        private void openCon()
        {
            if(conn.State == ConnectionState.Closed)
            {
                conn.Open();
            }
        }
        private void closedCon()
        {
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }
        }
        private  Boolean Exe(string cmd)
        {
            openCon();
            Boolean check;
            try
            {
               SqlCommand  sc = new SqlCommand(cmd, conn);
                sc.ExecuteNonQuery();
                check = true;
            }
            catch (Exception)
            {  
                check = false;
 

            }
            
            closedCon();
            return check;
        }
        private DataTable Red(string cmd)
        {
            openCon();
            DataTable dt  = new DataTable();
            try
            {
                SqlCommand sc = new SqlCommand(cmd, conn);
                SqlDataAdapter sda = new SqlDataAdapter(sc);
                sda.Fill(dt);
            }
            catch (Exception)
            {
                dt = null;
                throw;
            }
            closedCon();
            return dt;
        }
        private void load()
        {
            DataTable dt = Red("SELECT * FROM QuanLyKhoSach");
            if (dt != null)
            {
                dataGV4.DataSource = dt;
            }
        }


        private void pictureBox6_Click(object sender, EventArgs e)
        {
            DialogResult Yuuki = MessageBox.Show("Ban có  muốn thoát không !!!"
             , "Thông báo ",
             MessageBoxButtons.YesNo,
             MessageBoxIcon.Warning);
            if (Yuuki == DialogResult.Yes)
                this.Close();
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
                if (this.WindowState != FormWindowState.Maximized)
                {
                    this.WindowState = FormWindowState.Maximized;
                }
                else
                {
                    this.WindowState = FormWindowState.Normal;
                }
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            if (this.WindowState != FormWindowState.Minimized)
            {
                this.WindowState = FormWindowState.Minimized;
            }
        }

        private void lvSanPham_SelectedIndexChanged(object sender, EventArgs e)
        {
           
        }

        private void lvSanPham_ColumnClick(object sender, ColumnClickEventArgs e)
        {

        }

        private void btmSuaThongTinSach_Click(object sender, EventArgs e)
        {
            cbdTheLoai.Items.Add("Tiểu Thuyết");
            cbdTheLoai.Items.Add("Fantasy");
            cbdTheLoai.Items.Add("Kỹ Năng Sống");
            cbdTheLoai.Items.Add("Trinh Thám");
            cbdTheLoai.Items.Add("Văn Học Cổ Điển");
            cbdTheLoai.Items.Add("Khoa Học Viễn Tưởng");
            cbdTheLoai.Items.Add("Lịch Sử");

            // ----------------
            cbdNgonNgu.Items.Add("Tiếng Việt");
            cbdNgonNgu.Items.Add("Tiếng Hàn");
            cbdNgonNgu.Items.Add("Tiếng Anh ");
            cbdNgonNgu.Items.Add("Tiếng Nhật");
            //------------------------

            Exe("UPDATE QuanLyKhoSach SET  TenSach = N'" + txtTenSach.Text + "', TacGia = N'" + txtTacGia.Text + "', TheLoai = N'" + cbdTheLoai.Text + "', NgonNgu = N'" + cbdNgonNgu.Text + "',NgayNhap = N'" + txtNgayNhap.Text + "', GiaBia = N'" + txtGiaBia.Text + "', NhaXuatBan = N'" + txtNhaXuatBan.Text + "',  SoLuong = N'" + txtSoLuong.Text + "', ChoPhepMuon = N'" + txtChoPhepMuon.Text + "' WHERE MaSach = '" + txtMaSach.Text + "' ");
            load();
        }

        private void btmThemSach_Click(object sender, EventArgs e)
        {
            

            Exe("INSERT INTO QuanLyKhoSach(MaSach, TenSach, TacGia,  TheLoai, NgonNgu, NgayNhap, GiaBia, NhaXuatBan, SoLuong, ChoPhepMuon) VALUES(N'" + txtMaSach.Text + "',N'" + txtTenSach.Text + "', N'" + txtTacGia.Text + "', N'" + cbdTheLoai.Text + "', N'" + cbdNgonNgu.Text + "', N'" + txtNgayNhap.Text + "', N'" + txtGiaBia.Text + "', N'" + txtNhaXuatBan.Text + "', N'" + txtSoLuong.Text + "', N'" + txtChoPhepMuon.Text + "')");
            load();

        }

        private void btmXoaSach_Click(object sender, EventArgs e)
        {
            DialogResult Yuuki = MessageBox.Show("Bạn Có Muốn Xóa Sách Không !!!"
     , "Thông báo ",
     MessageBoxButtons.YesNo,
     MessageBoxIcon.Question);
            if (Yuuki == DialogResult.Yes)
            {
                Exe("DELETE FROM  QuanLyKhoSach  WHERE MaSach = '" + txtMaSach.Text + "'");
                load();
            }
            else if (Yuuki == DialogResult.No)
            {
                {
                    this.Hide();
                    Form4 frm4 = new Form4();
                    frm4.ShowDialog();
                    frm4 = null;
                    this.Close();
                }

            }
        }

        private void btmTimKiemsach_Click(object sender, EventArgs e)
        {
            DataTable dt = Red("SELECT * FROM QuanLyKhoSach  WHERE MaSach = '" + txtTimKiem.Text + "'");
            if (dt != null)
            {
                dataGV4.DataSource = dt; 
            }
           
        }

        private void btmPhanLoaiSach_Click(object sender, EventArgs e)
        {
           
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            From3 frm3 = new From3();
            frm3.ShowDialog();
            frm3 = null;
            this.Close();
        }

        private void Form4_Load(object sender, EventArgs e)
        {
            load();
        }

        private void dataGV4_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            txtMaSach.Text = dataGV4.CurrentRow.Cells[0].Value.ToString();
            txtTenSach.Text = dataGV4.CurrentRow.Cells[1].Value.ToString();
            txtTacGia.Text = dataGV4.CurrentRow.Cells[2].Value.ToString();
            cbdTheLoai.Text = dataGV4.CurrentRow.Cells[3].Value.ToString();
            cbdNgonNgu.Text = dataGV4.CurrentRow.Cells[4].Value.ToString();
            txtNgayNhap.Text = dataGV4.CurrentRow.Cells[5].Value.ToString();
            txtGiaBia.Text = dataGV4.CurrentRow.Cells[6].Value.ToString();
            txtNhaXuatBan.Text = dataGV4.CurrentRow.Cells[7].Value.ToString();
            txtSoLuong.Text = dataGV4.CurrentRow.Cells[8].Value.ToString();
            txtChoPhepMuon.Text = dataGV4.CurrentRow.Cells[9].Value.ToString();
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
