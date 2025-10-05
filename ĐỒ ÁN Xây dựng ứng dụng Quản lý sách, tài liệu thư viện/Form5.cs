using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;
using System.Data.SqlClient;
using System.Windows.Forms;


namespace ĐỒ_ÁN_Xây_dựng_ứng_dụng_Quản_lý_sách__tài_liệu_thư_viện
{
    public partial class Form5 : Form
    {
        public Form5()
        {
            InitializeComponent();
        }
        string choiketnoi = @"Data Source=LAPTOP-D6P3RQDB\MSSQLSERVER04;Initial Catalog=QuanLyThuVien;Integrated Security=True;";
        string sql;
        SqlConnection ketnoi;
        SqlCommand thuchien;
        SqlDataReader docdulieu;
        int i = 0;


        private void Form5_Load(object sender, EventArgs e)
        {
            ketnoi = new SqlConnection(choiketnoi);
            hienthi();
        }
        public  void hienthi()
        {
            lvQuanLyDocGia.Items.Clear();
            ketnoi.Open();
            sql = @"Select MaDocGia, TenDocGia, NamSinh, DiaChi, SoDienThoai, SoCMT, HanThe FROM QuanLyDocGia";
            thuchien = new SqlCommand(sql, ketnoi);
            docdulieu = thuchien.ExecuteReader();
            i = 0;
            while (docdulieu.Read())
            {
                lvQuanLyDocGia.Items.Add(docdulieu[0].ToString());
                lvQuanLyDocGia.Items[i].SubItems.Add(docdulieu[1].ToString());
                lvQuanLyDocGia.Items[i].SubItems.Add(docdulieu[2].ToString());
                lvQuanLyDocGia.Items[i].SubItems.Add(docdulieu[3].ToString());
                lvQuanLyDocGia.Items[i].SubItems.Add(docdulieu[4].ToString());
                lvQuanLyDocGia.Items[i].SubItems.Add(docdulieu[5].ToString());
                lvQuanLyDocGia.Items[i].SubItems.Add(docdulieu[6].ToString());
    
                i++;
            }
            ketnoi.Close();
        }

        private void label1_Click(object sender, EventArgs e)
        {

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

        private void btmTimKiem_Click(object sender, EventArgs e)
        {
            lvQuanLyDocGia.Items.Clear();
            ketnoi = new SqlConnection(choiketnoi);
            sql = @"SELECT MaDocGia, TenDocGia, NamSinh, DiaChi, SoDienThoai, SoCMT, HanThe
            FROM QuanLyDocGia
            WHERE (MaDocGia =N'" + txtMaDocGia.Text + @"') ";
            ketnoi.Open();
            thuchien = new SqlCommand(sql, ketnoi);
            docdulieu = thuchien.ExecuteReader();
            i = 0;
            while (docdulieu.Read())
            {
                lvQuanLyDocGia.Items.Add(docdulieu[0].ToString());
                lvQuanLyDocGia.Items[i].SubItems.Add(docdulieu[1].ToString());
                lvQuanLyDocGia.Items[i].SubItems.Add(docdulieu[2].ToString());
                lvQuanLyDocGia.Items[i].SubItems.Add(docdulieu[3].ToString());
                lvQuanLyDocGia.Items[i].SubItems.Add(docdulieu[4].ToString());
                lvQuanLyDocGia.Items[i].SubItems.Add(docdulieu[5].ToString());
                lvQuanLyDocGia.Items[i].SubItems.Add(docdulieu[6].ToString());

                i++;
            }
            ketnoi.Close();

        }

        private void btmThemTk_Click(object sender, EventArgs e)
        {
            lvQuanLyDocGia.Items.Clear();
            ketnoi.Open();
            sql = @"Insert Into QuanLyDocGia(MaDocGia, TenDocGia , NamSinh , DiaChi, SoDienThoai, SoCMT, HanThe)
             VALUES  (N'" + txtMaDocGia.Text + @"', N'" + txtTenDocGia.Text + @"', N'" + txtNamSinh.Text + @"',  N'" + txtDiaChi.Text + @"', N'" + txtDienThoai.Text + @"',  N'"+txtCanMt.Text+@"',  N'"+txtHanThe.Text+@"')";
            thuchien = new SqlCommand(sql, ketnoi);
            thuchien.ExecuteNonQuery();
            ketnoi.Close();
            hienthi();
        }

        private void lvQuanLyDocGia_SelectedIndexChanged(object sender, EventArgs e)
        {
            
            
        }

        private void btmSuaThongTintK_Click(object sender, EventArgs e)
        {
            lvQuanLyDocGia.Items.Clear();
            ketnoi.Open();
            sql = @"UPDATE  QuanLyDocGia SET MaDocGia =N'"+txtMaDocGia.Text+ @"', TenDocGia = N'"+txtTenDocGia.Text+ @"' , NamSinh = N'" + txtNamSinh.Text+ @"' , DiaChi = N'" + txtDiaChi.Text+ @"', SoDienThoai = N'" + txtDienThoai.Text+ @"', SoCMT = N'" + txtCanMt.Text+ @"',  HanThe = N'" + txtHanThe.Text+@"' WHERE (MaDocGia =N'"+txtMaDocGia.Text+ @"')";
           thuchien = new SqlCommand (sql, ketnoi);
            thuchien.ExecuteNonQuery(); 
            ketnoi.Close();
            hienthi();

        }

        private void btmXoaDocgia_Click(object sender, EventArgs e)
        {

            DialogResult Yuuki = MessageBox.Show("Bạn Có Muốn Xóa Độc Giả Không !!!"
     , "Thông báo ",
     MessageBoxButtons.YesNo,
     MessageBoxIcon.Question);
            if (Yuuki == DialogResult.Yes)
            {
                lvQuanLyDocGia.Items.Clear();
                ketnoi.Open();
                sql = @"Delete FROM QuanLyDocGia WHERE (MaDocGia =N'" + txtMaDocGia.Text + @"')";
                thuchien = new SqlCommand(sql, ketnoi);
                thuchien.ExecuteNonQuery();
                ketnoi.Close();
                hienthi();
            }
            else if (Yuuki == DialogResult.No)
            {
                {
                    this.Hide();
                    Form5 frm5 = new Form5();
                    frm5.ShowDialog();
                    frm5 = null;
                    this.Close();
                }

            }
           

        }

        private void btmQuayLaiManHinh_Click(object sender, EventArgs e)
        {
            this.Hide();
            From3 frm3 = new From3();
            frm3.ShowDialog();
            frm3 = null;
            this.Close();
        }

        private void Form5_Click(object sender, EventArgs e)
        {

        }

        private void lvQuanLyDocGia_Click(object sender, EventArgs e)
        {
            txtMaDocGia.Text = lvQuanLyDocGia.SelectedItems[0].SubItems[0].Text;
            txtTenDocGia.Text = lvQuanLyDocGia.SelectedItems[0].SubItems[1].Text;
            txtNamSinh.Text = lvQuanLyDocGia.SelectedItems[0].SubItems[2].Text;
            txtDiaChi.Text = lvQuanLyDocGia.SelectedItems[0].SubItems[3].Text;
            txtDienThoai.Text = lvQuanLyDocGia.SelectedItems[0].SubItems[4].Text;
            txtCanMt.Text = lvQuanLyDocGia.SelectedItems[0].SubItems[5].Text;
            txtHanThe.Text = lvQuanLyDocGia.SelectedItems[0].SubItems[6].Text;
        }

        private void lvQuanLyDocGia_SelectedIndexChanged_1(object sender, EventArgs e)
        {

        }
    }
}
