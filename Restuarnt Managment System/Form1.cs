using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Restuarnt_Managment_System
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnMenu_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedIndex = 0; // Goes to the first tab (Menu)
                                           // This moves the view to the first tab page

        }

        private void btnOrders_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedIndex = 1; // Goes to the second tab (Orders)
        }

        private void menuItemsBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
          
            try
            {
                this.Validate();
                // This 'closes' the row so the database can accept your typing
                this.customersBindingSource.EndEdit();

                // This pushes the data to your SQL Server
                this.tableAdapterManager.UpdateAll(this.restaurantDBDataSet);

                MessageBox.Show("Customer saved successfully!", "Success");
            }
            catch (Exception ex)
            {
                // This will tell you if you forgot a column or used a space by accident
                MessageBox.Show("Save Error: " + ex.Message);
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'restaurantDBDataSet.Staff' table. You can move, or remove it, as needed.
            this.staffTableAdapter.Fill(this.restaurantDBDataSet.Staff);
            // TODO: This line of code loads data into the 'restaurantDBDataSet.Orders' table. You can move, or remove it, as needed.
            this.ordersTableAdapter.Fill(this.restaurantDBDataSet.Orders);
            // TODO: This line of code loads data into the 'restaurantDBDataSet.OrderDetails' table. You can move, or remove it, as needed.
            this.orderDetailsTableAdapter.Fill(this.restaurantDBDataSet.OrderDetails);
            // TODO: This line of code loads data into the 'restaurantDBDataSet.DiningTables' table. You can move, or remove it, as needed.
            this.diningTablesTableAdapter.Fill(this.restaurantDBDataSet.DiningTables);
            // TODO: This line of code loads data into the 'restaurantDBDataSet.Customers' table. You can move, or remove it, as needed.
            this.customersTableAdapter.Fill(this.restaurantDBDataSet.Customers);
            // TODO: This line of code loads data into the 'restaurantDBDataSet.Categories' table. You can move, or remove it, as needed.
            this.categoriesTableAdapter.Fill(this.restaurantDBDataSet.Categories);
            // TODO: This line of code loads data into the 'restaurantDBDataSet.MenuItems' table. You can move, or remove it, as needed.
            this.menuItemsTableAdapter.Fill(this.restaurantDBDataSet.MenuItems);
       
            // This is the command that "Reads" the data from SQL
            this.customersTableAdapter.Fill(this.restaurantDBDataSet.Customers);
        }

        
        private void bindingNavigatorMovePreviousItem_Click(object sender, EventArgs e)
        {

        }

        private void bindingNavigatorAddNewItem_Click(object sender, EventArgs e)
        {
            // This creates a new blank row in your table
            this.customersBindingSource.AddNew();

        }

        private void bindingNavigatorDeleteItem_Click(object sender, EventArgs e)
        {
          
            // Only delete if there is actually a row selected
            if (customersBindingSource.Current != null)
            {
                if (MessageBox.Show("Are you sure you want to delete this record?", "Delete", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    customersBindingSource.RemoveCurrent();
                    this.tableAdapterManager.UpdateAll(this.restaurantDBDataSet);
                    MessageBox.Show("Deleted and Saved to SQL!");
                }
            }
        }

                

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            // This is a SQL WHERE clause in C#
            this.customersBindingSource.Filter = "FullName LIKE '" + txtSearch.Text + "%'";
        }

        private void button1_Click(object sender, EventArgs e)
       {
    // This line re-runs the SQL query to pull fresh data from the database
           this.customersTableAdapter.Fill(this.restaurantDBDataSet.Customers);
        }  

        private void customersDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void fullNameLabel_Click(object sender, EventArgs e)
       {

        }     
                    
}
}

