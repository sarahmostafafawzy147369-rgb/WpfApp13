using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using WpfApp14.Data;
using WpfApp14.Models;

namespace WpfApp14
{
    /// <summary>
    /// Interaction logic for CustomerWindow.xaml
    /// </summary>
    public partial class CustomerWindow : Window
    {
        private My_User _my_User;
        public CustomerWindow(My_User my_User)
        {
            InitializeComponent();
            LoadData();
            _my_User = my_User;

        }
        public void LoadData()
        {
            using (var db = new MyDbcontext())
            {
                var products_show = db.Products.Select(t => t.Product_Name).ToList();
                cmb_product.ItemsSource = products_show;
                dataGridCart.ItemsSource = db.CartItems.Include(t => t._Product).ToList();

            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (cmb_product.SelectedItem == null || txt_quantity.Text == null)
            {
                MessageBox.Show("Please select a product and enter quantity.", "Input Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            if (!txt_quantity.Text.Trim().All(char.IsDigit))
            {
                MessageBox.Show("Please enter a valid (Number) quantity.", "Input Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            using (var db = new MyDbcontext())
            {

                var seleectedproduct = cmb_product.SelectedItem.ToString();
                var checkseleectedproduct = db.Products.FirstOrDefault(t => t.Product_Name == seleectedproduct);
                Cart newcart = new Cart
                {

                    Customer_Id = _my_User.User_ID
                };
                db.Cart.Add(newcart);
                db.SaveChanges();
                var carditem = new CartItems
                {

                    CartId = newcart.Cart_ID,
                    ProductId = checkseleectedproduct.Product_ID,
                    amount = int.Parse(txt_quantity.Text)
                };
                db.CartItems.Add(carditem);
                MessageBox.Show("Product added to cart successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                txt_quantity.Clear();
                cmb_product.SelectedItem = -1;
                db.SaveChanges();
                LoadData();
            }


        }

        private void Button_Delete_Click(object sender, RoutedEventArgs e)
        {
            if (dataGridCart.SelectedItem == null)
            {
                MessageBox.Show("Please select an item to delete.", "Input Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            using (var db = new MyDbcontext())
            {
                var selecteitem = (CartItems)dataGridCart.SelectedItem;
                var checkitem = db.CartItems.FirstOrDefault(t => t.CartId == selecteitem.CartId);
                if (checkitem != null)
                {
                    db.CartItems.Remove(checkitem);
                    db.SaveChanges();
                    MessageBox.Show("Item deleted successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                    LoadData();
                }
            }

        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            using (var db = new MyDbcontext())
            {
                var cart=db.Cart.FirstOrDefault(t=>t.Customer_Id==_my_User.User_ID);
                 if(cart!=null)
                { 
                    var cartitems = db.CartItems.Where(t => t.CartId == cart.Cart_ID)
                    .Include(t => t._Product).ToList();
                    decimal total = 0;  
                    foreach(var s in cartitems)
                    {
                        total+= s._Product.Product_Price * s.amount;

                    }
                    MessageBox.Show($"total Price = {total} 💕🤓(❁´◡`❁)");

                }
                 MessageBox.Show("No items in the cart to calculate total.", "Information", MessageBoxButton.OK, MessageBoxImage.Information);  
            }
        }
    }
}