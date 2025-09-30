using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace WindowsFormsApp222
{
    public partial class Form19 : Form
    {
        private string connectionString = "Server=DESKTOP-GA8U1F2\\SQLEXPRESS;Database=лодки;Trusted_Connection=True;";
        public Form19()
        {
            InitializeComponent();
        }
        

        private void вернутьсяНаГлавнуюСтраницуToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.ShowDialog();
            this.Hide();
        }

       

        private void вернутьсяВКаталогToolStripMenuItem_Click_1(object sender, EventArgs e)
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
                string query = "SELECT id_заказа, название_товара, дерево, цвет, тип_заказа FROM яхты"; // Запрос для выборки данных

                using (SqlCommand command = new SqlCommand(query, connection))
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        // Создаем строку для отображения в ListBox
                        string item = $"{reader["id_заказа"]}, {reader["название_товара"]}, {reader["дерево"]}, {reader["цвет"]},{reader["тип_заказа"]},";
                        listBox1.Items.Add(item); // Добавляем строку в ListBox
                    }
                }
            }
        }
    }
}
