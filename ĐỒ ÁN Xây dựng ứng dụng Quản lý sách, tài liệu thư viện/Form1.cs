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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form2 frm2 = new Form2();
            frm2.ShowDialog();
            frm2 = null;
            this.Close();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Đăng Nhập Thành Công!!!", 
                "Thông báo", 
                MessageBoxButtons.OK,
                MessageBoxIcon.Asterisk);
            this.Hide();
            From3 frm3 = new From3();
            frm3.ShowDialog();  
            frm3 = null;
            this.Close();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            DialogResult Yuuki = MessageBox.Show("Ban có  muốn thoát không !!!"
                ,"Thông báo ",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);
            if (Yuuki == DialogResult.Yes)
                this.Close();
          
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
             
            
        }

        private void Form1_Click(object sender, EventArgs e)
        {
           Application.Exit();

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            if(this.WindowState != FormWindowState.Maximized)
            {
                this.WindowState = FormWindowState.Maximized;
            }
            else
            {
                this.WindowState = FormWindowState.Normal;
            }
        }

        private void Form1_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            if(textMk.UseSystemPasswordChar == true)
            {
                textMk.UseSystemPasswordChar = false;
            }
            else if(textMk.UseSystemPasswordChar == false)
            {
                textMk.UseSystemPasswordChar = true;
            }

        }

        private void label2_MouseDoubleClick(object sender, MouseEventArgs e)
        {

        }

        private void textMk_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            if (textMk.UseSystemPasswordChar == true)
            {
                textMk.UseSystemPasswordChar = false;
            }
            else if (textMk.UseSystemPasswordChar == false)
            {
                textMk.UseSystemPasswordChar = true;
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void textMk_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
