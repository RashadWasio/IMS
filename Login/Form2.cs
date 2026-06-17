using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Login
{
    public partial class Form2 : Form
    {
        private bool _updatingMobile = false;
        private byte[] _userImageBytes = null;
        private const string ConnectionString = "Server=DEAD-X\\MSSQLEX2022;Database=IMS;Integrated Security=True;";

        public Form2()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }

        private void lblTitle_Click(object sender, EventArgs e)
        {

        }

        private void txtUsername_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblUsername_Click(object sender, EventArgs e)
        {

        }

        private void lblPassword_Click(object sender, EventArgs e)
        {

        }

        private void txtPassword_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblMobile_Click(object sender, EventArgs e)
        {

        }

        private void txtMobile_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar))
            {
                return;
            }

            if (!char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtMobile_TextChanged(object sender, EventArgs e)
        {
            if (_updatingMobile)
            {
                return;
            }

            var text = txtMobile.Text ?? string.Empty;

            var digitsOnly = new string(text.Where(char.IsDigit).ToArray());
            if (!string.Equals(text, digitsOnly, StringComparison.Ordinal))
            {
                _updatingMobile = true;
                txtMobile.Text = digitsOnly;
                txtMobile.SelectionStart = txtMobile.TextLength;
                _updatingMobile = false;
                return;
            }

            if (digitsOnly.Length > 11)
            {
                MessageBox.Show("Mobile number should be 11 digit.");

                _updatingMobile = true;
                txtMobile.Text = digitsOnly.Substring(0, 11);
                txtMobile.SelectionStart = txtMobile.TextLength;
                _updatingMobile = false;
            }
        }

        private void lblAddress_Click(object sender, EventArgs e)
        {

        }

        private void txtAddress_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            var username = (txtUsername.Text ?? string.Empty).Trim();
            var password = txtPassword.Text ?? string.Empty;
            var mobile = (txtMobile.Text ?? string.Empty).Trim();
            var emailAddress = (txtAddress.Text ?? string.Empty).Trim();

            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(password) ||
                string.IsNullOrWhiteSpace(mobile) ||
                string.IsNullOrWhiteSpace(emailAddress))
            {
                MessageBox.Show("Please fill all fields.");
                return;
            }

            if (mobile.Length != 11 || !mobile.All(char.IsDigit))
            {
                MessageBox.Show("Mobile number should be 11 digit.");
                txtMobile.Focus();
                return;
            }

            try
            {
                using (var con = new SqlConnection(ConnectionString))
                {
                    con.Open();

                    
                    using (var checkCmd = con.CreateCommand())
                    {
                        checkCmd.CommandText = "SELECT COUNT(*) FROM Users WHERE Username = @Username";
                        checkCmd.Parameters.AddWithValue("@Username", username);

                        var count = (int)checkCmd.ExecuteScalar();
                        if (count > 0)
                        {
                            MessageBox.Show("Username already taken. Please choose another.");
                            txtUsername.Focus();
                            return;
                        }
                    }

                    using (var cmd = con.CreateCommand())
                    {
                        cmd.CommandText = @"
                        INSERT INTO Users (Username, Password, Mobile, EmailAddress, UserImage)
                        VALUES (@Username, @Password, @Mobile, @EmailAddress, @UserImage);";

                        cmd.Parameters.AddWithValue("@Username", username);
                        cmd.Parameters.AddWithValue("@Password", password);
                        cmd.Parameters.AddWithValue("@Mobile", mobile);
                        cmd.Parameters.AddWithValue("@EmailAddress", emailAddress);

                        var imageParam = cmd.Parameters.Add("@UserImage", System.Data.SqlDbType.VarBinary, -1);
                        imageParam.Value = (object)_userImageBytes ?? DBNull.Value;

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Registration successful. Please login now.");

                var login = new Form1();
                login.FormClosed += (s, args) => Close();
                Hide();
                login.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Registration failed.\r\n" + ex.Message);
            }
        }

        private void btnBackToLogin_Click(object sender, EventArgs e)
        {
            var login = new Form1();
            login.FormClosed += (s, args) => Close();
            Hide();
            login.Show();
        }

        private void pictureUser_Click(object sender, EventArgs e)
        {
            btnBrowseImage_Click(sender, e);
        }

        private void lblImage_Click(object sender, EventArgs e)
        {

        }

        private void btnBrowseImage_Click(object sender, EventArgs e)
        {
            using (var ofd = new OpenFileDialog())
            {
                ofd.Title = "Select user image";
                ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";

                if (ofd.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }

                try
                {
                    using (var img = Image.FromFile(ofd.FileName))
                    {
                        pictureUser.Image = (Image)img.Clone();
                    }

                    _userImageBytes = File.ReadAllBytes(ofd.FileName);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Could not load image.\r\n" + ex.Message);
                }
            }
        }
    }
}