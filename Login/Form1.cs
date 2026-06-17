using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Login
{
    public partial class Form1 : Form
    {
        public static int LoggedInUserId;

        private Rectangle originalFormSize;
        private Dictionary<Control, Rectangle> originalRectangles = new Dictionary<Control, Rectangle>();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Resize1(object sender, EventArgs e)
        {
           
        }

        private void pictureBox1_Click(object sender, EventArgs e) { }

        private void label1_Click(object sender, EventArgs e) { }

        private void label2_Click(object sender, EventArgs e) { }

        private void textBox1_TextChanged(object sender, EventArgs e) { }

        private void label1_Click_1(object sender, EventArgs e) { }

        private void button1_Click(object sender, EventArgs e)
        {
            string email = textBox1.Text.Trim();
            string password = textBox2.Text.Trim();

            string query = "SELECT Id, Role FROM Users WHERE EmailAddress=@Email AND Password=@Password";

            using (SqlConnection conn = new SqlConnection("Server=DEAD-X\\MSSQLEX2022;Database=IMS;Integrated Security=True;"))
            {
                conn.Open();

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Email", email);
                cmd.Parameters.AddWithValue("@Password", password);

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    LoggedInUserId = Convert.ToInt32(reader["Id"]);
                    string role = reader["Role"].ToString();

                    reader.Close();

                    if (role == "Manager")
                    {
                        Form8 ManagerForm = new Form8();
                        ManagerForm.Show();
                    }
                    else
                    {
                        Form5 StuffForm = new Form5();
                        StuffForm.Show();
                    }

                    this.Hide();
                }
                else
                {
                    reader.Close();
                    MessageBox.Show("Invalid Email or Password");
                }
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            var register = new Form2();
            register.FormClosed += (s, args) => Show();
            Hide();
            register.Show();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            originalFormSize = new Rectangle(this.Location.X, this.Location.Y, this.Width, this.Height);

            foreach (Control c in this.Controls)
            {
                originalRectangles[c] = new Rectangle(c.Location.X, c.Location.Y, c.Width, c.Height);
            }
        }

        private void pictureBox2_Click(object sender, EventArgs e) { }

        private void textBox2_TextChanged(object sender, EventArgs e) { }

        private void button2_Click(object sender, EventArgs e)
        {
            var button2 = new Form3();
            button2.FormClosed += (s, args) => Show();
            Hide();
            button2.Show();
        }

        private void resizeControl(Rectangle r, Control c, float xRatio, float yRatio)
        {
            int newX = (int)(r.X * xRatio);
            int newY = (int)(r.Y * yRatio);
            int newWidth = (int)(r.Width * xRatio);
            int newHeight = (int)(r.Height * yRatio);

            c.Location = new Point(newX, newY);
            c.Size = new Size(newWidth, newHeight);
        }

        private void Form1_Resize(object sender, EventArgs e)
        {
            if (originalFormSize.Width == 0 || originalFormSize.Height == 0) return;

            float xRatio = (float)this.Width / originalFormSize.Width;
            float yRatio = (float)this.Height / originalFormSize.Height;

            foreach (Control c in this.Controls)
            {
                if (originalRectangles.ContainsKey(c))
                {
                    resizeControl(originalRectangles[c], c, xRatio, yRatio);
                }
            }
        }

        private void label3_Click(object sender, EventArgs e) { }

        private void pictureBox10_Click(object sender, EventArgs e) { }

        private void pictureBox4_Click(object sender, EventArgs e) { }

        private void pictureBox7_Click(object sender, EventArgs e)
        {

        }
    }
}