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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnOpenLogin_Click(object sender, EventArgs e)
        {
            LoginForm login = new LoginForm();
            login.ShowDialog(); // mở kiểu popup
        }

        private void button2_Click(object sender, EventArgs e)
        {
            dangky login = new dangky();
            login.ShowDialog(); // mở kiểu popup
            this.Close(); // quay lại form đăng nhập
        }
    }
}
