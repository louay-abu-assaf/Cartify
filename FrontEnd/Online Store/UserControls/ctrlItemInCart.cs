using ContractsLayer.OnlineStore.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Online_Store.UserControls
{

    public partial class ctrlItemInCart : UserControl
    {
        private clsCartItemResponse _currentProductItem;
        private string _apiBaseUrl;


        public event EventHandler<int> OnProductItemRemove;
        public event EventHandler<CartItemQuantityChangedEventArgs> OnQuantityChanged;

        private int _cartItemId;

        public ctrlItemInCart()
        {
            InitializeComponent();
        }

        public void BindProduct(clsCartItemResponse product, string apiBaseUrl = "")
        {
            if (product == null) return;


            _currentProductItem = product;
            _apiBaseUrl = apiBaseUrl;

            // تعبئة النصوص
            lblProductName.Text = product.ProductName;
            lblUnitPrice.Text = $"{product.Price:C2}";
            lblID.Text = "ID: " + product.ProductID.ToString();
            guna2NumericUpDown1.Value = product.Quantity;
            lblTotalPrice.Text = (product.Quantity * product.Price).ToString("C2");

            _cartItemId = product.ItemID;
            LoadProductImage(product.ImagePath);


        }

        private void LoadProductImage(string imagePath)
        {
            if (string.IsNullOrEmpty(imagePath)) return;

            try
            {
                if (imagePath.StartsWith("http"))
                {
                    pbProduct.LoadAsync(imagePath);
                }
                else if (imagePath.Contains("Online_Store_Images"))
                {
                    string baseUrl = _apiBaseUrl.TrimEnd('/');
                    if (!imagePath.StartsWith("/")) imagePath = "/" + imagePath;

                    pbProduct.LoadAsync(baseUrl + imagePath);
                }
                else
                {
                    pbProduct.Image = Image.FromFile(imagePath);
                }
            }
            catch { /* تجاهل الخطأ لعرض الصورة الافتراضية */ }
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            OnProductItemRemove?.Invoke(this, _currentProductItem.ItemID);
        }

        private void guna2NumericUpDown1_ValueChanged(object sender, EventArgs e)
        {
            lblTotalPrice.Text = (guna2NumericUpDown1.Value * _currentProductItem.Price).ToString("C2");

            // إطلاق الحدث وإرسال الكائن الجديد الذي يحتوي على البيانات
            OnQuantityChanged?.Invoke(this, new CartItemQuantityChangedEventArgs(_cartItemId, (int)guna2NumericUpDown1.Value));
        }
    }

    public class CartItemQuantityChangedEventArgs : EventArgs
    {
        public int CartItemId { get; }
        public int NewQuantity { get; }

        public CartItemQuantityChangedEventArgs(int cartItemId, int newQuantity)
        {
            CartItemId = cartItemId;
            NewQuantity = newQuantity;
        }
    }
}
