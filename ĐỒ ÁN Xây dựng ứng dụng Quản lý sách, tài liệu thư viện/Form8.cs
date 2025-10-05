using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;

namespace ĐỒ_ÁN_Xây_dựng_ứng_dụng_Quản_lý_sách__tài_liệu_thư_viện
{
    public partial class Form8 : Form
    {
        public Form8()
        {
            InitializeComponent();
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

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            From3 frm3 = new From3();
            frm3.ShowDialog();
            frm3 = null;
            this.Close();
        }

        private void btmThayDoiMatKhau_Click(object sender, EventArgs e)
        {
            //MessageBox.Show("Bạn Đã Thay Đổi Mật Khẩu Thành Công Bạn có Muốn Đăng Nhập Lại Không!!!",
            //  "Thông báo",
            //  MessageBoxButtons.YesNo,
            //  MessageBoxIcon.Asterisk);
            //this.Hide();
            //Form1 frm1 = new Form1();
            //frm1.ShowDialog();
            //frm1 = null;
            //this.Close();
            DialogResult Yuuki = MessageBox.Show("Bạn Đã Thay Đổi Mật Khẩu Thành Công Bạn có Muốn Thoát Không !!!"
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
                    Form8 frm8 = new Form8();
                    frm8.ShowDialog();
                    frm8 = null;
                    this.Close();
                }

            }
        }

        private void TxtNhapLaiMatKhauCu_DoubleClick(object sender, EventArgs e)
        {
           
        }

        private void txtNhapLaiMatKhauCu_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            if (txtNhapLaiMatKhau.UseSystemPasswordChar == true)
            {
                txtNhapLaiMatKhau.UseSystemPasswordChar = false;
            }
            else if (txtNhapLaiMatKhau.UseSystemPasswordChar == false)
            {
                txtNhapLaiMatKhau.UseSystemPasswordChar = true;
            }
        }

        private void txtThayDoiMatKhau_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            if (txtThayDoiMatKhau.UseSystemPasswordChar == true)
            {
                txtThayDoiMatKhau.UseSystemPasswordChar = false;
            }
            else if (txtThayDoiMatKhau.UseSystemPasswordChar == false)
            {
                txtThayDoiMatKhau.UseSystemPasswordChar = true;
            }
        }

        private void txtNhapLaiMatKhau_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            if (txtNhapLaiMatKhau.UseSystemPasswordChar == true)
            {
                txtNhapLaiMatKhau.UseSystemPasswordChar = false;
            }
            else if (txtNhapLaiMatKhau.UseSystemPasswordChar == false)
            {
                txtNhapLaiMatKhau.UseSystemPasswordChar = true;
            }
        }

        private void txtNhapLaiMatKhauCu_TextChanged(object sender, EventArgs e)
        {

        }
    }

}
