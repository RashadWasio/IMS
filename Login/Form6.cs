using System;
using System.Data.SqlClient;
using System.Windows.Forms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace Login
{
    public partial class Form6 : Form
    {
        private const string ConnectionString = "Server=DEAD-X\\MSSQLEX2022;Database=IMS;Integrated Security=True;";

        public Form6()
        {
            InitializeComponent();
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            string query = "INSERT INTO Product(ProductName, Price, Quantity) VALUES (@ProductName, @Price, @Quantity)";

            using (SqlConnection con = new SqlConnection(ConnectionString))
            {
                try
                {
                    if (string.IsNullOrWhiteSpace(txtName.Text) ||
                        string.IsNullOrWhiteSpace(txtPrice.Text) ||
                        string.IsNullOrWhiteSpace(txtQuantity.Text))
                    {
                        MessageBox.Show("Please fill all fields!");
                        return;
                    }

                    con.Open();

                    SqlCommand cmd = new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue("@ProductName", txtName.Text);
                    cmd.Parameters.AddWithValue("@Price", decimal.Parse(txtPrice.Text));
                    cmd.Parameters.AddWithValue("@Quantity", int.Parse(txtQuantity.Text));

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Product Saved Successfully!");

                    ClearFields();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }

        private void ClearFields()
        {
            txtName.Clear();
            txtPrice.Clear();
            txtQuantity.Clear();
            txtName.Focus();
        }

        private void txtName_TextChanged(object sender, EventArgs e)
        {
        }

        private void txtPrice_TextChanged(object sender, EventArgs e)
        {
        }

        private void txtQuantity_TextChanged(object sender, EventArgs e)
        {
        }

        private void Form6_Load(object sender, EventArgs e)
        {
        }
    }
}
