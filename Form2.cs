using System;
using System.Linq;
using System.Windows.Forms;

namespace GroceryApp
{
    public partial class Form2 : Form
    {
        private int selectedId = 0;

        public Form2()
        {
            InitializeComponent();
        }

        // FORM LOAD
        private void Form2_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        // LOAD DATA
        private void LoadData()
        {
            using (var db = new AppDbContext())
            {
                dataGridView1.AutoGenerateColumns = true;

                dataGridView1.Columns.Clear();

                dataGridView1.DataSource =
                    db.GroceryItems
                    .Select(x => new
                    {
                        x.ProductId,
                        x.ProdName,
                        x.Price
                    })
                    .ToList();
            }
        }

        // ADD
        private void btnAdd_Click(object sender, EventArgs e)
        {
            decimal price;

            if (!decimal.TryParse(txtPrice.Text, out price))
            {
                MessageBox.Show("Invalid Price");
                return;
            }

            using (var db = new AppDbContext())
            {
                GroceryItem item = new GroceryItem();

                item.ProdName = txtName.Text;

                item.Price = price;

                db.GroceryItems.Add(item);

                db.SaveChanges();

                MessageBox.Show("Item Added!");

                LoadData();

                ClearFields();
            }
        }

        // UPDATE
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            using (var db = new AppDbContext())
            {
                var item = db.GroceryItems.Find(selectedId);

                if (item != null)
                {
                    item.ProdName = txtName.Text;

                    item.Price =
                        decimal.Parse(txtPrice.Text);

                    db.SaveChanges();

                    MessageBox.Show("Item Updated!");

                    LoadData();

                    ClearFields();
                }
            }
        }

        // DELETE
        private void btnDelete_Click(object sender, EventArgs e)
        {
            using (var db = new AppDbContext())
            {
                var item = db.GroceryItems.Find(selectedId);

                if (item != null)
                {
                    db.GroceryItems.Remove(item);

                    db.SaveChanges();

                    MessageBox.Show("Item Deleted!");

                    LoadData();

                    ClearFields();
                }
            }
        }

        // DATAGRIDVIEW CLICK
        private void dataGridView1_CellContentClick_1(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                selectedId = Convert.ToInt32(
                    dataGridView1.Rows[e.RowIndex]
                    .Cells["ProductId"].Value);

                txtName.Text =
                    dataGridView1.Rows[e.RowIndex]
                    .Cells["ProdName"].Value.ToString();

                txtPrice.Text =
                    dataGridView1.Rows[e.RowIndex]
                    .Cells["Price"].Value.ToString();
            }
        }

        // CLEAR
        private void ClearFields()
        {
            txtName.Clear();

            txtPrice.Clear();
        }
    }
}