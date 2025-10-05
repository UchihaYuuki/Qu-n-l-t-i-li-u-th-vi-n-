using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace ĐỒ_ÁN_Xây_dựng_ứng_dụng_Quản_lý_sách__tài_liệu_thư_viện
{
    public partial class Form6 : Form
    {
        public Form6()
        {
            InitializeComponent();
        }
        string choiketnoi = @"Data Source=LAPTOP-D6P3RQDB;Initial Catalog=QuanLyMuonTra;Integrated Security=True;";
        string sql;
        SqlConnection ketnoi;
        SqlCommand thuchien;
        SqlDataReader docdulieu;
        int i = 0;
        public void hienthi()
        {
            listView1.Items.Clear();
            ketnoi.Open();
            sql = @"Select MaSach, MaDocGia, MaTheMuon, NamSinh, DiaChi, NgayMuon, NgayTra FROM QuanLyMuonTra";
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
                listView1.Items[i].SubItems.Add(docdulieu[6].ToString());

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


        private void lvQuanLyMuonTra_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            
        }

        private void btmThemPhieuMuon_Click(object sender, EventArgs e)
        {
            listView1.Items.Clear();
            ketnoi.Open();
            sql = @"Insert Into QuanLyMuonTra(MaSach, MaDocGia, MaTheMuon, NamSinh, DiaChi, NgayMuon, NgayTra)
             VALUES  (N'" + txtMaSach.Text + @"', N'" + txtMaDocGia.Text + @"', N'" + txtMaTheMuon.Text + @"', N'" + txtNamSinh.Text + @"', N'" + txtDiaChi.Text + @"', N'" + txtNgayMuon.Text + @"', N'" + txtNgayTra.Text + @"')";
            thuchien = new SqlCommand(sql, ketnoi);
            thuchien.ExecuteNonQuery();
            ketnoi.Close();
            hienthi();
        }

        private void btmCapNhatThongTin_Click(object sender, EventArgs e)
        {
            listView1.Items.Clear();
            ketnoi.Open();
            sql = @"UPDATE  QuanLyMuonTra SET MaSach = N'" + txtMaSach.Text + @"', MaDocGia = N'" + txtMaDocGia.Text + @"' , MaTheMuon = N'" + txtMaTheMuon.Text + @"', NamSinh = N'" + txtNamSinh.Text + @"', DiaChi = N'" + txtDiaChi.Text + @"', NgayMuon = N'" + txtNgayMuon.Text + @"', NgayTra = N'" + txtNgayTra.Text + @"' WHERE (MaSach = N'" + txtMaSach.Text + @"')";
            thuchien = new SqlCommand(sql, ketnoi);
            thuchien.ExecuteNonQuery(); 
            ketnoi.Close();
            hienthi();
        }

        private void btmXoaPhieuMuon_Click(object sender, EventArgs e)
        {
            DialogResult Yuuki = MessageBox.Show("Bạn Có Muốn Xóa Phiếu Mượn Không !!!"
    , "Thông báo ",
    MessageBoxButtons.YesNo,
    MessageBoxIcon.Question);
            if (Yuuki == DialogResult.Yes)
            {
                listView1.Items.Clear();
                ketnoi.Open();
                sql = @"Delete FROM QuanLyMuonTra WHERE (MaSach =N'" + txtMaSach.Text + @"')";
                thuchien = new SqlCommand(sql, ketnoi);
                thuchien.ExecuteNonQuery();
                ketnoi.Close();
                hienthi();
            }
            else if (Yuuki == DialogResult.No)
            {
                {
                    this.Hide();
                    Form6 frm6 = new Form6();
                    frm6.ShowDialog();
                    frm6 = null;
                    this.Close();
                }

            }
        }

        private void btmQuayVeManHinhChinh_Click(object sender, EventArgs e)
        {
            this.Hide();
            From3 frm3 = new From3();
            frm3.ShowDialog();
            frm3 = null;
            this.Close();
        }

        private void datagv6_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void Form6_Load(object sender, EventArgs e)
        {
            ketnoi = new SqlConnection(choiketnoi);
            hienthi();
        }

        private void btmTimKiemPhieuMuon_Click(object sender, EventArgs e)
        {
            listView1.Items.Clear();
            ketnoi = new SqlConnection(choiketnoi);
            sql = @"SELECT MaSach, MaDocGia, MaTheMuon, NamSinh, DiaChi, NgayMuon, NgayTra
            FROM QuanLyMuonTra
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
                listView1.Items[i].SubItems.Add(docdulieu[6].ToString());

                i++;
            }
            ketnoi.Close();
        }

        private void lvQuanLyMuonTra_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void lvQuanLyMuonTra_Click(object sender, EventArgs e)
        {
            
        }

        private void Form6_Click(object sender, EventArgs e)
        {

        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void listView1_Click(object sender, EventArgs e)
        {
            txtMaSach.Text = listView1.SelectedItems[0].SubItems[0].Text;
            txtMaDocGia.Text = listView1.SelectedItems[0].SubItems[1].Text;
            txtMaTheMuon.Text = listView1.SelectedItems[0].SubItems[2].Text;
            txtNamSinh.Text = listView1.SelectedItems[0].SubItems[3].Text;
            txtDiaChi.Text = listView1.SelectedItems[0].SubItems[4].Text;
            txtNgayMuon.Text = listView1.SelectedItems[0].SubItems[5].Text;
            txtNgayTra.Text = listView1.SelectedItems[0].SubItems[6].Text;
        }
    }
}
