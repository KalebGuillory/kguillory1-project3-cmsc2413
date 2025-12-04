using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Menu
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Create a dataset object
            var db = new MenuDataContext();

            // Read through the database
            foreach (var item in db.Menus)
            {
                listBxMenu.Items.Add(item.Food);
                listBxPrice.Items.Add(item.Price);
            }
        }

        private void btnMorethan3_Click(object sender, EventArgs e)
        {
            // Create a dataset object
            MenuDataContext db = new MenuDataContext();

            // Clear the list boxes
            listBxMenu.Items.Clear();
            listBxPrice.Items.Clear();

            // Read through the database
            var resultsFood = from item in db.Menus where item.Price > 3 select item.Food;
            var resultsPrice = from item in db.Menus where item.Price > 3 select item.Price;

            // Populate the list boxes
            foreach (var food in resultsFood)
            {
                listBxMenu.Items.Add(food);
            }
            foreach (var price in resultsPrice)
            {
                listBxPrice.Items.Add(price);
            }
        }

        private void btnLessThan3_Click(object sender, EventArgs e)
        {
            // Create a dataset object
            MenuDataContext db = new MenuDataContext();

            // Clear the list boxes
            listBxMenu.Items.Clear();
            listBxPrice.Items.Clear();

            // Read through the database
            var resultsFood = from item in db.Menus where item.Price < 3 select item.Food;
            var resultsPrice = from item in db.Menus where item.Price < 3 select item.Price;

            // Populate the list boxes
            foreach (var food in resultsFood)
            {
                listBxMenu.Items.Add(food);
            }
            foreach (var price in resultsPrice)
            {
                listBxPrice.Items.Add(price);
            }
        }

        private void btnAll_Click(object sender, EventArgs e)
        {
            // Create a dataset object
            MenuDataContext db = new MenuDataContext();

            // Clear the list boxes
            listBxMenu.Items.Clear();
            listBxPrice.Items.Clear();

            // Read through the database
            var resultsFood = from item in db.Menus select item.Food;
            var resultsPrice = from item in db.Menus select item.Price;

            // Populate the list boxes
            foreach (var food in resultsFood)
            {
                listBxMenu.Items.Add(food);
            }
            foreach (var price in resultsPrice)
            {
                listBxPrice.Items.Add(price);
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            // Close the form
            this.Close();
        }
    }
}
