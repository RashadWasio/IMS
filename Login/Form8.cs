using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace Login
{
    public partial class Form8 : Form
    {
        private const string ConnectionString = "Server=DEAD-X\\MSSQLEX2022;Database=IMS;Integrated Security=True;";

        public Form8()
        {
            InitializeComponent();
        }

        private void Form8_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'iMSDataSet5.Users' table. You can move, or remove it, as needed.
            this.usersTableAdapter.Fill(this.iMSDataSet5.Users);
            this.productTableAdapter.Fill(this.iMSDataSet2.Product);
            LoadUserInfo();
        }

        private void LoadUserInfo()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(ConnectionString))
                {
                    conn.Open();

                    string query = "SELECT Username, Role, UserImage FROM Users WHERE Id = @Id";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Id", Form1.LoggedInUserId);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                Name.Text = reader["Username"].ToString();
                                label2.Text = reader["Role"].ToString();

                                if (reader["UserImage"] != DBNull.Value)
                                {
                                    byte[] imgBytes = (byte[])reader["UserImage"];

                                    using (MemoryStream ms = new MemoryStream(imgBytes))
                                    {
                                        pictureBox2.Image = Image.FromStream(ms);
                                        pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
                                    }
                                }
                                else
                                {
                                    pictureBox2.Image = null;
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading user info: " + ex.Message);
            }
        }

        private void Add_Click(object sender, EventArgs e)
        {
            Form6 addForm = new Form6();
            addForm.ShowDialog();
            this.productTableAdapter.Fill(this.iMSDataSet2.Product);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form7 removeForm = new Form7();
            removeForm.ShowDialog();
            this.productTableAdapter.Fill(this.iMSDataSet2.Product);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form4 infoForm = new Form4();
            infoForm.ShowDialog();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e) { }

        private void pictureBox2_Click(object sender, EventArgs e) { }

        private void Name_Click(object sender, EventArgs e) { }

        private void label2_Click(object sender, EventArgs e) { }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}