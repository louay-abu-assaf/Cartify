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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Online_Store
{
    public partial class ctrlProductControl : UserControl
    {
        private clsProductResponse _currentProduct;
        private string _apiBaseUrl;

        public event EventHandler<clsProductResponse> OnProductClicked;
        public event EventHandler<clsProductResponse> OnAddToCartClicked;
        public event EventHandler<clsProductResponse> OnBuyNowClicked;
        public ctrlProductControl()
        {
            InitializeComponent();

            this.Click += Control_Click;
            lblProductName.Click += Control_Click;
            lblProductPrice.Click += Control_Click;
            pbProductImage.Click += Control_Click;

        }

        public void BindProduct(clsProductResponse product, string apiBaseUrl = "")
        {
            if (product == null) return;

            _currentProduct = product;
            _apiBaseUrl = apiBaseUrl;

            // تعبئة النصوص
            lblProductName.Text = product.ProductName;
            lblProductPrice.Text = $"{product.Price:C2}"; // عرض السعر بتنسيق العملة

            // تعبئة الصورة (حسب كيف ترجع من الـ API)
            LoadProductImage(product.ImagePath);
        }

        // 4. دالة مساعدة لتحميل الصورة (في حال كانت رابط أو مسار)
        private void LoadProductImage(string imagePath)
        {
            if (string.IsNullOrEmpty(imagePath)) return;

            try
            {
                if (imagePath.StartsWith("http"))
                {
                    pbProductImage.LoadAsync(imagePath);
                }
                else if (imagePath.Contains("Online_Store_Images"))
                {
                    // 👈 نستخدم الرابط القادم من الإعدادات بدلاً من كتابته يدوياً!
                    string baseUrl = _apiBaseUrl.TrimEnd('/'); // نزيل السلاش لو كانت موجودة بالغلط
                    if (!imagePath.StartsWith("/")) imagePath = "/" + imagePath;

                    pbProductImage.LoadAsync(baseUrl + imagePath);
                }
                else
                {
                    pbProductImage.Image = Image.FromFile(imagePath);
                }
            }
            catch { /* تجاهل الخطأ لعرض الصورة الافتراضية */ }
        }

        // 5. إطلاق الحدث عند الضغط
        private void Control_Click(object sender, EventArgs e)
        {
            // نخبر الفورم الأب أن هذا المنتج تم الضغط عليه، ونمرر له الـ DTO
            OnProductClicked?.Invoke(this, _currentProduct);
        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            OnBuyNowClicked?.Invoke(this, _currentProduct);
        }

        private void bynAddToCart_Click(object sender, EventArgs e)
        {
            OnAddToCartClicked?.Invoke(this, _currentProduct);
        }
    }
}
