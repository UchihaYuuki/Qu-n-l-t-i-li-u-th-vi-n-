using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace ĐỒ_ÁN_Xây_dựng_ứng_dụng_Quản_lý_sách__tài_liệu_thư_viện
{
    public partial class From3 : Form
    {


        public From3()
        {
            InitializeComponent();


        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            DialogResult Yuuki = MessageBox.Show("Ban có  muốn thoát không !!!"
              , "Thông báo ",
              MessageBoxButtons.YesNo,
              MessageBoxIcon.Warning);
            if (Yuuki == DialogResult.Yes)
                this.Close();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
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

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            if (this.WindowState != FormWindowState.Minimized)
            {
                this.WindowState = FormWindowState.Minimized;
            }
        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }



        private void btmThayDoiThongTCN_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form8 frm8 = new Form8();
            frm8.ShowDialog();
            frm8 = null;
            this.Close();
        }

        private void btmTimKiem_Click(object sender, EventArgs e)
        {
            comboBox1.Items.Add("Sách lập trình C#");
            comboBox1.Items.Add("Sách Nhà Giả KimNhà Giả Kim");
            comboBox1.Items.Add("Sách Tôi Tài Giỏi, Bạn Cũng Thế");
            comboBox1.Items.Add("Sách Hạt Giống Tâm Hồn");
            comboBox1.Items.Add("Sách Chiến Binh Cầu Vồng");
            comboBox1.Items.Add("Sách Những Kẻ Xuất Chúng");
            comboBox1.Items.Add("Sách Thiên Thần Và Ác Quỷ");

        }

        private void lblQuảnLyThuVien_Click(object sender, EventArgs e)
        {

        }

        private void btmDangXuat_Click(object sender, EventArgs e)
        {
            DialogResult Yuuki = MessageBox.Show("Bạn Có Muốn  Đăng Xuất !!!"
               , "Thông báo ",
               MessageBoxButtons.YesNo,
               MessageBoxIcon.Question);
            if (Yuuki == DialogResult.Yes)
            {
                this.Hide();
                Form1 frm1 = new Form1();
                frm1.ShowDialog();
                frm1 = null;
                this.Close();
            }
            else if (Yuuki == DialogResult.No)
            {
                {
                    this.Hide();
                    From3 frm3 = new From3();
                    frm3.ShowDialog();
                    frm3 = null;
                    this.Close();
                }
            }
        }

        private void progressBar2_Click(object sender, EventArgs e)
        {

        }

        private void btmThongKe_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form7 frm7 = new Form7();
            frm7.ShowDialog();
            frm7 = null;
            this.Close();
        }

        private void btmQuanLyMuonTra_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form6 frm6 = new Form6();
            frm6.ShowDialog();
            frm6 = null;
            this.Close();
        }

        private void btmQuanLyDocGia_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form5 frm5 = new Form5();
            frm5.ShowDialog();
            frm5 = null;
            this.Close();
        }

        private void btmQuanLyKhoSach_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form4 frm4 = new Form4();
            frm4.ShowDialog();
            frm4 = null;
            this.Close();


        }

        private void progressBar1_Click(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            comboBox1.Items.Add("sách đắc nhân tâm ");
        }

        private void lblAdmin_Click(object sender, EventArgs e)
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

        private void btmXoaTaiKhoan_Click(object sender, EventArgs e)
        {
            DialogResult Yuuki = MessageBox.Show("Bạn Có Muốn Xóa Tài Khoản !!!"
                , "Thông báo ",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);
            if (Yuuki == DialogResult.Yes)
            {
                this.Hide();
                Form1 frm1 = new Form1();
                frm1.ShowDialog();
                frm1 = null;
                this.Close();
            }
            else if (Yuuki == DialogResult.No)
            {
                {
                    this.Hide();
                    From3 frm3 = new From3();
                    frm3.ShowDialog();
                    frm3 = null;
                    this.Close();
                }
            }
        }
    }
}
