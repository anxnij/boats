using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace WindowsFormsApp222
{
    public partial class Form6 : Form
    {
        private string connectionString = "Server=DESKTOP-GA8U1F2\\SQLEXPRESS;Database=лодки;Trusted_Connection=True;";
        public Form6()
        {
            InitializeComponent();
        }

        private void вернутьсяНаГлавнуюСтраницуToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.ShowDialog();
            this.Hide();
        }

        private void вернутьсяВКаталогToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form4 form4 = new Form4();
            form4.ShowDialog();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string query = "INSERT INTO яхты (id_заказа, название_товара, дерево, цвет, тип_заказа) VALUES (@id_заказа, @название_товара, @дерево, @цвет, @тип_заказа)";
                using (SqlCommand command = new SqlCommand(query, connection))
                {

                    command.Parameters.AddWithValue("@id_заказа", label7.Text);
                    command.Parameters.AddWithValue("@название_товара", label6.Text);
                    command.Parameters.AddWithValue("@дерево", comboBox2.SelectedItem.ToString());
                    command.Parameters.AddWithValue("@цвет", comboBox1.SelectedItem.ToString());
                    command.Parameters.AddWithValue("@тип_заказа", "в обработке");

                    int result = command.ExecuteNonQuery();

                    if (result > 0)
                    {
                        MessageBox.Show("Data saved successfully!");
                    }
                    else
                    {
                        MessageBox.Show("Error saving data.");
                    }
                }
            }
        }
    }
}
