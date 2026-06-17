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
    public partial class Form4 : Form
    {
        private string connStr = "Server=DEAD-X\\MSSQLEX2022;Database=IMS;Integrated Security=True;";

        public Form4()
        {
            InitializeComponent();
        }

        private void Form4_Load(object sender, EventArgs e)
        {
            this.usersTableAdapter1.Fill(this.iMSDataSet1.Users);
            this.usersTableAdapter.Fill(this.iMSDataSet.Users);
            LoadLoggedInUser();
        }

        private void LoadLoggedInUser()
        {
            int userId = Form1.LoggedInUserId;

            using (SqlConnection con = new SqlConnection(connStr))
            {
                string query = "SELECT Username, Role, UserImage FROM dbo.Users WHERE Id = @id";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@id", userId);

                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    label3.Text = reader["Username"].ToString();
                    label4.Text = reader["Role"].ToString();

                    if (reader["UserImage"] != DBNull.Value)
                    {
                        byte[] imageData = (byte[])reader["UserImage"];
                        using (MemoryStream ms = new MemoryStream(imageData))
                        {
                            pictureBox3.Image = Image.FromStream(ms); // ← fixed
                            pictureBox3.SizeMode = PictureBoxSizeMode.Zoom;
                        }
                    }
                    else
                    {
                        pictureBox3.Image = null;
                    }
                }
            }
        }

        private void fillByToolStripButton_Click(object sender, EventArgs e)
        {
            try
            {
                this.usersTableAdapter.FillBy(this.iMSDataSet.Users);
            }
            catch (System.Exception ex)
            {
                System.Windows.Forms.MessageBox.Show(ex.Message);
            }
        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            DataGridView dgv = FindDataGridView();
            if (dgv == null || dgv.CurrentRow == null)
            {
                MessageBox.Show("Please select a user row first.");
                return;
            }

            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                byte[] imageData = File.ReadAllBytes(ofd.FileName);
                int userId = Convert.ToInt32(dgv.CurrentRow.Cells["Id"].Value);

                using (SqlConnection con = new SqlConnection(connStr))
                {
                    string query = "UPDATE dbo.Users SET UserImage = @img WHERE Id = @id";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@img", imageData);
                    cmd.Parameters.AddWithValue("@id", userId);
                    con.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Image uploaded successfully!");
                }

                this.usersTableAdapter.Fill(this.iMSDataSet.Users);

                using (MemoryStream ms = new MemoryStream(imageData))
                {
                    pictureBox3.Image = Image.FromStream(ms);
                    pictureBox3.SizeMode = PictureBoxSizeMode.Zoom;
                }
            }
        }

        private DataGridView FindDataGridView()
        {
            foreach (Control ctrl in this.Controls)
            {
                if (ctrl is DataGridView dgv) return dgv;

                foreach (Control child in ctrl.Controls)
                    if (child is DataGridView dgv2) return dgv2;
            }
            return null;
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridView dgv = sender as DataGridView;
            if (dgv == null) return;

            try
            {
                int userId = Convert.ToInt32(dgv.Rows[e.RowIndex].Cells["Id"].Value);

                using (SqlConnection con = new SqlConnection(connStr))
                {
                    string query = "SELECT UserImage FROM dbo.Users WHERE Id = @id";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@id", userId);

                    con.Open();
                    object result = cmd.ExecuteScalar();

                    if (result != null && result != DBNull.Value)
                    {
                        byte[] imageData = (byte[])result;
                        using (MemoryStream ms = new MemoryStream(imageData))
                        {
                            pictureBox3.Image = Image.FromStream(ms); // ← fixed
                            pictureBox3.SizeMode = PictureBoxSizeMode.Zoom;
                        }
                    }
                    else
                    {
                        pictureBox3.Image = null;
                        MessageBox.Show("No image found for this user.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading image: " + ex.Message);
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e) { }

        private void dataGridView1_CellContentClick_1(object sender, DataGridViewCellEventArgs e) { }

        private void fillToolStripButton_Click(object sender, EventArgs e)
        {
            try
            {
                this.usersTableAdapter.Fill(this.iMSDataSet.Users);
            }
            catch (System.Exception ex)
            {
                System.Windows.Forms.MessageBox.Show(ex.Message);
            }
        }

        private void dataGridView1_CellContentClick_2(object sender, DataGridViewCellEventArgs e) { }

        private void label3_Click(object sender, EventArgs e) { }

        private void label4_Click(object sender, EventArgs e) { }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            DataGridView dgv = FindDataGridView();
            if (dgv == null || dgv.CurrentRow == null)
            {
                MessageBox.Show("Please select a user from the table first.");
                return;
            }

            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                byte[] imageData = File.ReadAllBytes(ofd.FileName);
                int userId = Convert.ToInt32(dgv.CurrentRow.Cells["Id"].Value);

                using (SqlConnection con = new SqlConnection(connStr))
                {
                    string query = "UPDATE dbo.Users SET UserImage = @img WHERE Id = @id";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@img", imageData);
                    cmd.Parameters.AddWithValue("@id", userId);
                    con.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Image saved successfully!");
                }

                using (MemoryStream ms = new MemoryStream(imageData))
                {
                    pictureBox3.Image = Image.FromStream(ms);
                    pictureBox3.SizeMode = PictureBoxSizeMode.Zoom;
                }

                this.usersTableAdapter.Fill(this.iMSDataSet.Users);
            }
        }

        private void dataGridView1_CellContentClick_3(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}