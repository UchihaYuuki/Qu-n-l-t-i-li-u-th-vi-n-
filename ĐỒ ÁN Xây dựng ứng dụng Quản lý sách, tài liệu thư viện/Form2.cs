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
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form1 frm1 = new Form1();
            frm1.ShowDialog();
            frm1 = null;
            this.Close();
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            DialogResult Yuuki = MessageBox.Show("Ban có  muốn thoát không !!!"
               , "Thông báo ",
               MessageBoxButtons.YesNo,
               MessageBoxIcon.Warning);
            if (Yuuki == DialogResult.Yes)
                this.Close();
        ;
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

        private void button2_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Ban đã đăng kí tài khoản thành công !!!",
                "Thông báo ", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
        }

        private void txtMatKhau_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            if (txtMatKhau.UseSystemPasswordChar == true)
            {
                txtMatKhau.UseSystemPasswordChar = false;
            }
            else if (txtMatKhau.UseSystemPasswordChar == false)
            {
                txtMatKhau.UseSystemPasswordChar = true;
            }
        }

        private void txtNhapLaiMK_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            if (txtNhapLaiMK.UseSystemPasswordChar == true)
            {
                txtNhapLaiMK.UseSystemPasswordChar = false;
            }
            else if (txtNhapLaiMK.UseSystemPasswordChar == false)
            {
                txtNhapLaiMK.UseSystemPasswordChar = true;
            }
        }

        private void txtMatKhau_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
