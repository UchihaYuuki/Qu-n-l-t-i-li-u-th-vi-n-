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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace ĐỒ_ÁN_Xây_dựng_ứng_dụng_Quản_lý_sách__tài_liệu_thư_viện
{
    public partial class Form7 : Form
    {
        public Form7()
        {
            InitializeComponent();
        }
        string choiketnoi = @"Data Source=LAPTOP-D6P3RQDB;Initial Catalog=ThongKe;Integrated Security=True;";
        string sql;
        SqlConnection ketnoi;
        SqlCommand thuchien;
        SqlDataReader docdulieu;
        int i = 0;
        public void hienthi()
        {
            listView1.Items.Clear();
            ketnoi.Open();
            sql = @"Select MaSach, MaDocGia, TenDocGia, MaDonHang, SoLuongTonKho, TienLai FROM ThongKe";
            thuchien = new SqlCommand(sql, ketnoi);
            docdulieu = thuchien.ExecuteReader();
            i = 0;
            while (docdulieu.Read())
            {
                listView1.Items.Add(docdulieu[0].ToString());
                listView1.Items[i].SubItems.Add(docdulieu[1].ToString());
                listView1.Items[i].SubItems.Add(docdulieu[2].ToString());
                listView1.Items[i].SubItems.Add(docdulieu[3].ToString());
                listView1.Items[i].SubItems.Add(docdulieu[4].ToString());
                listView1.Items[i].SubItems.Add(docdulieu[5].ToString());


                i++;
            }
            ketnoi.Close();
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {

            if (this.WindowState != FormWindowState.Minimized)
            {
                this.WindowState = FormWindowState.Minimized;
            }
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

        private void pictureBox6_Click(object sender, EventArgs e)
        {
            DialogResult Yuuki = MessageBox.Show("Ban có  muốn thoát không !!!"
           , "Thông báo ",
           MessageBoxButtons.YesNo,
           MessageBoxIcon.Warning);
            if (Yuuki == DialogResult.Yes)
                this.Close();
        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {



        }

        private void bbtmSuaThongTin_Click(object sender, EventArgs e)
        {
            listView1.Items.Clear();
            ketnoi.Open();
            sql = @"UPDATE  ThongKe SET MaSach = N'" + txtMaSach.Text + @"', MaDocGia = N'" + txtMaDocGia.Text + @"' , TenDocGia = N'" + txtTenDocGia.Text + @"', MaDonHang = N'" + txtMaDonHang.Text + @"', SoLuongTonKho = N'" + txtSoLuongTonKho.Text + @"', TienLai = N'" + txtTienLai.Text + @"' WHERE (MaSach = N'" + txtMaSach.Text + @"')";
            thuchien = new SqlCommand(sql, ketnoi);
            thuchien.ExecuteNonQuery();
            ketnoi.Close();
            hienthi();
        }

        private void btmThemThongTin_Click(object sender, EventArgs e)
        {
            listView1.Items.Clear();
            ketnoi.Open();
            sql = @"Insert Into ThongKe (MaSach, MaDocGia, TenDocGia, MaDonHang, SoLuongTonKho, TienLai)
             VALUES  (N'" + txtMaSach.Text + @"', N'" + txtMaDocGia.Text + @"', N'" + txtTenDocGia.Text + @"', N'" + txtMaDonHang.Text + @"', N'" + txtSoLuongTonKho.Text + @"', N'" + txtTienLai.Text + @"')";
            thuchien = new SqlCommand(sql, ketnoi);
            thuchien.ExecuteNonQuery();
            ketnoi.Close();
            hienthi();
        }

        private void btmXoaThongtin_Click(object sender, EventArgs e)
        {
            DialogResult Yuuki = MessageBox.Show("Bạn Có Muốn Xóa  Thống kê  Không !!!"
, "Thông báo ",
MessageBoxButtons.YesNo,
MessageBoxIcon.Question);
            if (Yuuki == DialogResult.Yes)
            {
                listView1.Items.Clear();
                ketnoi.Open();
                sql = @"Delete FROM ThongKe WHERE (MaSach =N'" + txtMaSach.Text + @"')";
                thuchien = new SqlCommand(sql, ketnoi);
                thuchien.ExecuteNonQuery();
                ketnoi.Close();
                hienthi();
            }
            else if (Yuuki == DialogResult.No)
            {
                {
                    this.Hide();
                    Form7 frm7 = new Form7();
                    frm7.ShowDialog();
                    frm7 = null;
                    this.Close();
                }

            }
            
        }

        private void btmQuayLaiManHinhChinh_Click(object sender, EventArgs e)
        {
            this.Hide();
            From3 frm3 = new From3();
            frm3.ShowDialog();
            frm3 = null;
            this.Close();
        }

        private void Form7_Load(object sender, EventArgs e)
        {
            ketnoi = new SqlConnection(choiketnoi);
            hienthi();
        }

        private void lvThongKe_Click(object sender, EventArgs e)
        {
            txtMaSach.Text = listView1.SelectedItems[0].SubItems[0].Text;
            txtMaDocGia.Text = listView1.SelectedItems[0].SubItems[1].Text;
            txtTenDocGia.Text = listView1.SelectedItems[0].SubItems[2].Text;
            txtMaDonHang.Text = listView1.SelectedItems[0].SubItems[3].Text;
            txtSoLuongTonKho.Text = listView1.SelectedItems[0].SubItems[4].Text;
            txtTienLai.Text = listView1.SelectedItems[0].SubItems[5].Text;
        }

        private void lvThongKe_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btmTimKiếmThongTin_Click(object sender, EventArgs e)
        {
            listView1.Items.Clear();
            ketnoi = new SqlConnection(choiketnoi);
            sql = @"SELECT MaSach, MaDocGia, TenDocGia, MaDonHang, SoLuongTonKho, TienLai
            FROM ThongKe
            WHERE (MaSach =N'" + txtMaSach.Text + @"') ";
            ketnoi.Open();
            thuchien = new SqlCommand(sql, ketnoi);
            docdulieu = thuchien.ExecuteReader();
            i = 0;
            while (docdulieu.Read())
            {
                listView1.Items.Add(docdulieu[0].ToString());
                listView1.Items[i].SubItems.Add(docdulieu[1].ToString());
                listView1.Items[i].SubItems.Add(docdulieu[2].ToString());
                listView1.Items[i].SubItems.Add(docdulieu[3].ToString());
                listView1.Items[i].SubItems.Add(docdulieu[4].ToString());
                listView1.Items[i].SubItems.Add(docdulieu[5].ToString());


                i++;
            }
        }

        private void listView1_Click(object sender, EventArgs e)
        {
            txtMaSach.Text = listView1.SelectedItems[0].SubItems[0].Text;
            txtMaDocGia.Text = listView1.SelectedItems[0].SubItems[1].Text;
            txtTenDocGia.Text = listView1.SelectedItems[0].SubItems[2].Text;
            txtMaDonHang.Text = listView1.SelectedItems[0].SubItems[3].Text;
            txtSoLuongTonKho.Text = listView1.SelectedItems[0].SubItems[4].Text;
            txtTienLai.Text = listView1.SelectedItems[0].SubItems[5].Text;
        }
    }
}
