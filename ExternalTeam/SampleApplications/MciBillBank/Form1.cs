using System;
using System.Text;
using System.Windows.Forms;
using System.Security.Cryptography;

namespace MciBillBank
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btn_create_Click(object sender, EventArgs e)
        {
            txt_result.Text = string.Empty;
            var tohash = $"{txt_username.Text.Trim().ToUpper()}|{txt_password.Text.Trim()}|{txt_token.Text.Trim()}";
            var enc = Encoding.ASCII.GetEncoder();
            var data = new byte[tohash.Length];
            enc.GetBytes(tohash.ToCharArray(), 0, tohash.Length, data, 0, true);
            var md5 = new MD5CryptoServiceProvider();
            var result = md5.ComputeHash(data);
            txt_result.Text = BitConverter.ToString(result).Replace("-", "").ToLower();
        }
    }
}
