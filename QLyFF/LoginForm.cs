using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QLyFF
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            khachhang login = new khachhang();
            login.ShowDialog(); // mở kiểu popup
        }

        private void button1_Click(object sender, EventArgs e)
        {
            quanly login = new quanly();
            login.ShowDialog(); // mở kiểu popup
        }

        private void button2_Click(object sender, EventArgs e)
        {
            nhanvien login = new nhanvien();
            login.ShowDialog(); // mở kiểu popup
        }
    }
}
