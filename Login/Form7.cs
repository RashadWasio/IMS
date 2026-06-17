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
    public partial class Form7 : Form
    {
        private const string ConnectionString = "Server=DEAD-X\\MSSQLEX2022;Database=IMS;Integrated Security=True;";

        public Form7()
        {
            InitializeComponent();
        }

        private void Form7_Load(object sender, EventArgs e)
        {
            this.productTableAdapter.Fill(this.iMSDataSet4.Product);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox3.Text) ||
                string.IsNullOrWhiteSpace(textBox4.Text))
            {
                MessageBox.Show("Please fill all fields!");
                return;
            }

            int quantityToRemove;

            if (!int.TryParse(textBox4.Text, out quantityToRemove) || quantityToRemove <= 0)
            {
                MessageBox.Show("Please enter a valid quantity to remove!");
                return;
            }

            using (SqlConnection con = new SqlConnection(ConnectionString))
            {
                try
                {
                    con.Open();

                    string checkQuery = "SELECT Quantity FROM Product WHERE ProductName = @ProductName";
                    SqlCommand checkCmd = new SqlCommand(checkQuery, con);
                    checkCmd.Parameters.AddWithValue("@ProductName", textBox3.Text.Trim());

                    object result = checkCmd.ExecuteScalar();

                    if (result == null)
                    {
                        MessageBox.Show("Product not found!");
                        return;
                    }

                    int currentQuantity = Convert.ToInt32(result);

                    if (quantityToRemove > currentQuantity)
                    {
                        MessageBox.Show($"Cannot remove {quantityToRemove} units. Current stock is only {currentQuantity} units!");
                        return;
                    }

                    if (quantityToRemove == currentQuantity)
                    {
                        string deleteQuery = "DELETE FROM Product WHERE ProductName = @ProductName";
                        SqlCommand deleteCmd = new SqlCommand(deleteQuery, con);
                        deleteCmd.Parameters.AddWithValue("@ProductName", textBox3.Text.Trim());
                        deleteCmd.ExecuteNonQuery();

                        MessageBox.Show("Product fully removed from inventory!");
                    }
                    else
                    {
                        string updateQuery = "UPDATE Product SET Quantity = Quantity - @QuantityToRemove WHERE ProductName = @ProductName";
                        SqlCommand updateCmd = new SqlCommand(updateQuery, con);
                        updateCmd.Parameters.AddWithValue("@QuantityToRemove", quantityToRemove);
                        updateCmd.Parameters.AddWithValue("@ProductName", textBox3.Text.Trim());
                        updateCmd.ExecuteNonQuery();

                        MessageBox.Show($"Successfully removed {quantityToRemove} units. Remaining stock: {currentQuantity - quantityToRemove}");
                    }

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
            textBox3.Clear();
            textBox4.Clear();
            textBox3.Focus();
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}