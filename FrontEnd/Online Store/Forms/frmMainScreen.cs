using ContractsLayer.OnlineStore.Shared.DTOs;
using Guna.UI2.WinForms;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Online_Store.Classes;
using Online_Store.Forms;
using Online_Store.Interfaces;
using Online_Store.UserControls;
using OnlineStore.WinForms;
using OnlineStore.WinForms.Services;
using System.ComponentModel;
using static TheArtOfDevHtmlRenderer.Adapters.RGraphicsPath;

namespace Online_Store
{
    public partial class frmMainScreen : Form
    {
        // ══════════════════════════════════════════════════════════
        //  Fields
        // ══════════════════════════════════════════════════════════
        private readonly IProductApiService _productService;
        private readonly ICartApiService _cartService;
        private readonly IConfiguration _config;
        private readonly IUserApiService _userService;
        private readonly IOrderApiService _orderService;
        private readonly IOrderItemApiService _orderItemService;

        private Guna2WinProgressIndicator _loader = null!;
        private PictureBox _cartEmptyImage = null!;

        private int _currentPage = 1;
        private const int _pageSize = 20; // يمكنك تغيير حجم الصفحة حسب رغبتك

        // ══════════════════════════════════════════════════════════
        //  Constructor
        // ══════════════════════════════════════════════════════════
        public frmMainScreen(IProductApiService productService, ICartApiService cartService, IUserApiService userService, IOrderApiService orderService, IOrderItemApiService orderItemService, IConfiguration config)
        {
            InitializeComponent();

            _productService = productService;
            _cartService = cartService;
            _userService = userService;
            _orderService = orderService;
            _orderItemService = orderItemService;
            _config = config;

            guna2TabControl1.ItemSize = new Size(200, 90);

            SetupFlowLayouts();
            InitLoader();
            InitCartEmptyImage();
            StyleTabControl();


        }

        // ══════════════════════════════════════════════════════════
        //  Setup
        // ══════════════════════════════════════════════════════════
        private void SetupFlowLayouts()
        {
            flpProducts.AutoScroll = true;
            flpProducts.WrapContents = true;
            flpCart.AutoScroll = true;
            flpCart.WrapContents = true;
        }


        // ══════════════════════════════════════════════════════════
        //  TabControl Styling
        // ══════════════════════════════════════════════════════════

        // ضع هالكود بالـ constructor بعد InitializeComponent()
        private void StyleTabControl()
        {
            // ── خلفية الـ Sidebar الأساسية ───────────────────────────
            // استخدام اللون الكحلي الداكن ليتطابق مع صورتك
            guna2TabControl1.TabMenuBackColor = Color.FromArgb(26, 35, 54);

            // ── حجم الـ Tab ──────────────────────────────────────────
            guna2TabControl1.TabButtonSize = new Size(200, 65);

            // ── Tab العادي (غير نشط) ─────────────────────────────────
            guna2TabControl1.TabButtonIdleState.FillColor = Color.Transparent;
            // النص يجب أن يكون رمادي فاتح ليظهر بوضوح على الخلفية الغامقة
            guna2TabControl1.TabButtonIdleState.ForeColor = Color.LightGray;
            guna2TabControl1.TabButtonIdleState.Font = new Font("Segoe UI", 10f, FontStyle.Regular);
            guna2TabControl1.TabButtonIdleState.BorderColor = Color.Empty;
            guna2TabControl1.TabButtonIdleState.InnerColor = Color.Transparent;

            // ── Tab عند المرور (Hover) ───────────────────────────────
            // لون كحلي أفتح قليلاً (الذي اخترته أنت) لإعطاء تأثير التفاعل
            guna2TabControl1.TabButtonHoverState.FillColor = Color.FromArgb(38, 50, 74);
            // النص يصبح أبيض ناصع عند تمرير الماوس
            guna2TabControl1.TabButtonHoverState.ForeColor = Color.White;
            guna2TabControl1.TabButtonHoverState.Font = new Font("Segoe UI", 10f, FontStyle.Regular);
            guna2TabControl1.TabButtonHoverState.InnerColor = Color.Transparent;

            // ── Tab النشط (Selected) ─────────────────────────────────
            // إعطاء التاب المفتوح نفس لون الـ Hover لتمييزه عن الخلفية
            guna2TabControl1.TabButtonSelectedState.FillColor = Color.FromArgb(38, 50, 74);
            // النص أبيض ليكون بارزاً، مع جعل الخط Bold
            guna2TabControl1.TabButtonSelectedState.ForeColor = Color.White;
            guna2TabControl1.TabButtonSelectedState.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
            guna2TabControl1.TabButtonSelectedState.BorderColor = Color.Empty;
            // الخط الجانبي البرتقالي المميز (نفس لون البانر)
            guna2TabControl1.TabButtonSelectedState.InnerColor = Color.FromArgb(242, 113, 20);

            pbPlant.Location = new System.Drawing.Point(3, 750);
            pbPlant.Parent = this;
            pbPlant.BringToFront();
        }


        // ══════════════════════════════════════════════════════════
        //  Toast Notification
        // ══════════════════════════════════════════════════════════
        private async void ShowToast(string message)
        {
            lblToast.Text = message; // الـ Label الموجود داخل الـ Panel

            // 1. تحديد مكان الإشعار (مثلاً أسفل اليمين فوق الـ FlowLayoutPanel)
            pnlToast.Location = new Point(
                this.ClientSize.Width - pnlToast.Width - 20,
                this.ClientSize.Height - pnlToast.Height - 20
            );

            pnlToast.Parent = this;

            // 2. إظهار الإشعار مع BringToFront ليكون فوق كل العناصر
            pnlToast.Visible = true;
            pnlToast.BringToFront();

            // 3. انتظر 3 ثوانٍ (الوقت الذي سيراه المستخدم)
            await Task.Delay(3000);

            // 4. إخفاء الإشعار
            pnlToast.Visible = false;
        }

        // ══════════════════════════════════════════════════════════
        //  Loader (Progress Indicator)
        // ══════════════════════════════════════════════════════════
        private void InitLoader()
        {
            _loader = new Guna2WinProgressIndicator
            {
                Size = new Size(80, 80),
                Visible = false,
                ProgressColor = Color.FromArgb(240, 120, 15),
            };

            flpProducts.Parent.Controls.Add(_loader);
            CenterControl(_loader);

            this.Resize += (s, e) => CenterControl(_loader);
        }

        private void ShowLoading()
        {
            flpProducts.Visible = false;
            flpCart.Visible = false;
            _loader.Visible = true;
            _loader.BringToFront();
        }

        private void HideLoading()
        {
            _loader.Visible = false;
            flpProducts.Visible = true;
            flpCart.Visible = true;
        }

        // ══════════════════════════════════════════════════════════
        //  Cart Empty Image
        // ══════════════════════════════════════════════════════════
        private void InitCartEmptyImage()
        {
            _cartEmptyImage = new PictureBox
            {
                SizeMode = PictureBoxSizeMode.Zoom,
                Image = Properties.Resources.error_404_looking_for_a_page_not_found_through_spyglass,
                Size = new Size(400, 400),
                Visible = false,
            };

            // يضاف على نفس الـ Parent تبع flpCart
            flpCart.Parent.Controls.Add(_cartEmptyImage);
            CenterControl(_cartEmptyImage);

            this.Resize += (s, e) => CenterControl(_cartEmptyImage);
        }

        private void ShowCartEmpty()
        {
            flpCart.Visible = false;
            _cartEmptyImage.Visible = true;
            _cartEmptyImage.BringToFront();
        }

        private void HideCartEmpty()
        {
            _cartEmptyImage.Visible = false;
            flpCart.Visible = true;
        }

        // ══════════════════════════════════════════════════════════
        //  Helper — مركز أي control على الـ Parent تبعه
        // ══════════════════════════════════════════════════════════
        private static void CenterControl(Control control)
        {
            if (control?.Parent == null) return;

            var parent = control.Parent;
            control.Left = (parent.ClientSize.Width - control.Width) / 2;
            control.Top = (parent.ClientSize.Height - control.Height) / 2;
            control.BringToFront();
        }

        // ══════════════════════════════════════════════════════════
        //  Load
        // ══════════════════════════════════════════════════════════
        private async void MainScreen_Load(object sender, EventArgs e)
        {
            await LoadAllInfoAsync();
        }

        private async Task LoadAllInfoAsync()
        {
            try
            {
                ShowLoading();

                await Task.WhenAll(
                    LoadProductsAsync(1),
                    LoadCartItemAsync(),
                    LoadOrderPage(),
                    LoadEditUserPage()
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error while loading data.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                HideLoading();
            }
        }

        // ══════════════════════════════════════════════════════════
        //  Load Products
        // ══════════════════════════════════════════════════════════
        public async Task LoadProductsAsync(int pageNumber)
        {
            var apiBase = _config["ApiSettings:BaseUrl"];

            // طلب الصفحة المحددة
            var pagedResult = await _productService.GetAllProductsAsync(pageNumber, _pageSize);

            // التأكد من وجود بيانات
            if (pagedResult?.Items == null || !pagedResult.Items.Any())
            {
                // إذا كنت في صفحة أكبر من 1 ولم تجد بيانات، ارجع للخلف
                if (_currentPage > 1) _currentPage--;
                return;
            }

            flpProducts.Controls.Clear();

            foreach (var product in pagedResult.Items)
            {
                var ctrl = new ctrlProductControl();
                ctrl.BindProduct(product, apiBase);

                // ربط الأحداث (Add to Cart / Buy Now)
                ctrl.OnAddToCartClicked += Ctrl_OnAddToCartClicked;
                ctrl.OnBuyNowClicked += Ctrl_OnBuyNowClicked;

                flpProducts.Controls.Add(ctrl);
            }

            lblPageNumber.Text = $"{_currentPage}";
        }

        // ══════════════════════════════════════════════════════════
        //  Load Cart
        // ══════════════════════════════════════════════════════════
        private async Task LoadCartItemAsync()
        {
            if (_cartService == null) 
                return;

            try
            {
                var items = await _cartService.GetMyCartAsync(AppSession.CurrentUserId);

                flpCart.Controls.Clear();

                // 1. تحديث الملخص دائماً (سواء السلة فيها منتجات أو فارغة)
                UpdateOrderSummary(items);

                // 2. معالجة حالة السلة الفارغة
                if (items == null || items.Count == 0)
                {
                    ShowCartEmpty();
                    return;
                }

                HideCartEmpty();
                string apiBase = _config["ApiSettings:BaseUrl"];

                // 3. رسم الكنترولات فقط (بدون أي عمليات حسابية هنا)
                foreach (var item in items)
                {
                    var ctrl = new ctrlItemInCart();
                    ctrl.BindProduct(item, apiBase);
                    ctrl.OnProductItemRemove += Ctrl_OnCartItemRemoved;
                    ctrl.OnQuantityChanged += Ctrl_OnQuantityChanged;

                    flpCart.Controls.Add(ctrl);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading cart: {ex.Message}");
            }
        }

        private async Task LoadEditUserPage()
        {

            var UserInfo = await _userService.GetUserByEmailAsync(AppSession.Email);

            if (UserInfo != null)
            {
                tbFullName.Text = UserInfo.FullName;
                guna2TextBox1.Text = UserInfo.Email;
                tbDateOfBirth.Text = UserInfo.CreatedDate.ToString("yyyy-MM-dd");
            }
            else
            {
                MessageBox.Show("Failed to load user information.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateOrderSummary(List<clsCartItemResponse>? items)
        {
            int totalItems = 0;
            decimal subTotal = 0m;
            decimal discount = 0m;     // مجهزة للمستقبل إذا كان هناك كوبونات
            decimal shippingCost = 0m; // مجهزة للمستقبل إذا كان هناك شحن

            // إذا كان هناك عناصر، قم بالحساب باستخدام LINQ (طريقة نظيفة وسريعة)
            if (items != null && items.Any())
            {
                totalItems = items.Sum(x => x.Quantity);
                subTotal = items.Sum(x => x.TotalPrice); // تأكد أن الخاصية اسمها TotalPrice أو (Price * Quantity)
            }

            decimal total = (subTotal - discount) + shippingCost;

            // تحديث كل الـ Labels في الواجهة
            lblItemsCount.Text = totalItems.ToString();
            lblSubTotal.Text = subTotal.ToString("C2");
            lblDiscount.Text = discount.ToString("C2");
            lblShippingCost.Text = shippingCost.ToString("C2");
            lblTotal.Text = total.ToString("C2");

            // تحديث أيقونة الإشعارات (الرقم الأحمر فوق السلة)
            guna2NotificationPaint1.Text = totalItems == 0 ? "0" : totalItems.ToString();
        }
        private async Task LoadCheckoutInfoAsync()
        {
            var userInfo = await _userService.GetUserByIdAsync(AppSession.CurrentUserId);

            tbName.Text = userInfo.FullName;
            tbEmail.Text = userInfo.Email;

            lblDeliverdDate.Text = DateTime.Now.AddDays(7).ToString("MMMM dd, yyyy");
        }

        // ══════════════════════════════════════════════════════════
        //  Events
        // ══════════════════════════════════════════════════════════
        private async void Ctrl_OnAddToCartClicked(object? sender, clsProductResponse product)
        {
            try
            {
                var cartItem = new clsCartItemRequest(AppSession.CurrentUserId, product.ProductID, 1);
                bool success = await _cartService.AddToCartAsync(cartItem);

                if (success)
                {
                    int current = int.Parse(
                        string.IsNullOrEmpty(guna2NotificationPaint1.Text)
                        ? "0"
                        : guna2NotificationPaint1.Text);

                    guna2NotificationPaint1.Text = (current + 1).ToString();
                    pbCart.Refresh();
                    ShowToast($"{product.ProductName.Trim()} Added To Cart!");

                    await LoadCartItemAsync();
                }
                else
                {
                    MessageBox.Show("Sorry, the product is not available.",
                        "Quantity Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch
            {
                MessageBox.Show("Internal server error.");
            }
        }


        private async void Ctrl_OnQuantityChanged(object? sender, CartItemQuantityChangedEventArgs e)
        {
            try
            {
                // استخراج البيانات من الكائن e الذي أرسله الـ UserControl
                int cartItemId = e.CartItemId;
                int newQty = e.NewQuantity;


                bool success = await _cartService.UpdateCartItemQuantityAsync(cartItemId, newQty);

                if (success)
                {

                    await LoadCartItemAsync();

                    // اختياري: إظهار إشعار سريع نجاح
                    // ShowToast("Quantity Updated");
                }
                else
                {
                    MessageBox.Show("Failed to update quantity. Please check stock availability.",
                                    "Update Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                    // في حال الفشل، يفضل إعادة تحميل السلة لإعادة الـ NumericUpDown لقيمته الأصلية
                    await LoadCartItemAsync();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}");
            }
        }

        private void Ctrl_OnBuyNowClicked(object? sender, clsProductResponse product)
        {
            MessageBox.Show(
                $"Redirecting to checkout for [{product.ProductName.Trim()}].",
                "Quick Purchase", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
        }

        private async void Ctrl_OnCartItemRemoved(object? sender, int ItemID)
        {
            var result = await _cartService.RemoveFromCartAsync(ItemID);
            if (result)
            {
                ShowToast($"Item Removed From Cart!");
                await LoadCartItemAsync();
            }
            else
            {
                MessageBox.Show("Failed to remove item from cart.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void LoadOrderDetailsInfo(object? sender, int OrderID)
        {
            piccc.SendToBack();
            piccc.Visible = false;

            var OrderInfo = await _orderService.GetOrderByIdAsync(OrderID);
            if (OrderInfo != null)
            {
                string status;
                if (OrderInfo.ShippedDate == null)
                    status = "Pending";
                else
                    status = "Delivered";


                lblOrderID.Text = "Order ID : " + OrderInfo.OrderID.ToString();
                lblOrderDate.Text = OrderInfo.CreatedDate.ToString("MMMM dd, yyyy");
                lblOrderPriority.Text = OrderInfo.OrderPriority;
                lblOrderDestination.Text = OrderInfo.Destination;
                lblOrderShippedStatus.Text = status;
                lblOrderPaymentMethod.Text = "Credit Card / PayPal";

                lblOrderTotalPrice.Text = OrderInfo.TotalPrice.ToString("C2");
                lblOrderItems.Text = OrderInfo.Items.Count.ToString();
                lblOrderDiscount.Text = "0.00$";
                lblOrderShippedCost.Text = "0.00$";

            }
        }


        private async void CheckOut()
        {
            try
            {

                if (string.IsNullOrWhiteSpace(tbAddress.Text) ||
                            string.IsNullOrWhiteSpace(tbCity.Text) ||
                            string.IsNullOrWhiteSpace(tbPostalCode.Text) ||
                            string.IsNullOrWhiteSpace(tbCardHolderName.Text) ||
                            string.IsNullOrWhiteSpace(tbCardNumber.Text) ||
                            string.IsNullOrWhiteSpace(tbCCV.Text))
                {
                    MessageBox.Show("Please Fill All Fields To Complete Your Order !", "Miss Data", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }



                string Destination = tbAddress.Text + ", " + tbCity.Text + " - " + tbPostalCode.Text;

                var cartItems = await _cartService.GetMyCartAsync(AppSession.CurrentUserId);

                if (cartItems == null || !cartItems.Any())
                {
                    MessageBox.Show("Your cart is empty. Please add some products before checking out.", "Empty Cart", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }


                var orderItems = cartItems.Select(item => new clsOrderItemRequest(
                            ProductID: item.ProductID,
                            Quantity: item.Quantity,
                            Price: item.Price // السعر وقت الإضافة للسلة
                        )).ToList();


                var orderRequest = new clsOrderCreateRequest(Destination, "normal", orderItems);

                int newOrderId = await _orderService.AddOrderAsync(orderRequest);

                if (newOrderId > 0)
                {
                    MessageBox.Show($"Send Your Request Successfully With ID {newOrderId}", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                await _cartService.EmptyCart(AppSession.CurrentUserId);
                ResetData();
            }
            catch (Exception e)
            {
                MessageBox.Show("error" + e.Message);
            }


        }

        private void ResetData()
        {
            tbAddress.Text = "";
            tbCity.Text = "";
            tbPostalCode.Text = "";
            tbCardHolderName.Text = "";
            tbCardNumber.Text = "";
            tbCCV.Text = "";
        }

        private async void guna2TabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (guna2TabControl1.SelectedIndex == 1)
            {
                pnlOrderSummary.Parent = tpShoppingCart;
                await LoadCartItemAsync();
                pnlSecurityInfo.Hide();
            }
            // إذا فتح تاب الدفع
            else if (guna2TabControl1.SelectedIndex == 2)
            {
                pnlOrderSummary.Parent = tpCheckout;
                pnlSecurityInfo.Show();
            }

        }

        private void pbCart_Click(object sender, EventArgs e)
            => guna2TabControl1.SelectedIndex = 1;

        private void siticoneCloseButton1_Click_1(object sender, EventArgs e)
            => this.Close();

        private void pictureBox6_Click(object sender, EventArgs e)
        {
            guna2TabControl1.SelectedIndex = 4;
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private async void guna2Button2_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("Are you sure you want to empty the cart?", "Empty Cart", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result == DialogResult.Yes)
            {
                var success = await _cartService.EmptyCart(AppSession.CurrentUserId);
                if (success)
                {
                    MessageBox.Show("Cart emptied successfully.", "Empty Cart", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadCartItemAsync();
                }
                else
                {
                    MessageBox.Show("Failed to empty the cart.", "Empty Cart", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private async void guna2Button1_Click(object sender, EventArgs e)
        {
            if (flpCart.Controls.Count == 0)
            {
                MessageBox.Show("Your cart is empty, add some products first.", "Empty Cart", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            else
            {
                if (pnlOrderSummary.Parent == tpShoppingCart)
                {
                    guna2TabControl1.SelectedIndex = 2;

                    await LoadCheckoutInfoAsync();
                }
                else if (pnlOrderSummary.Parent == tpCheckout)
                {
                    CheckOut();
                    await LoadCheckoutInfoAsync();
                    await LoadOrderPage();
                    guna2TabControl1.SelectedIndex = 3;

                }
            }
        }

        private void guna2Separator6_Click(object sender, EventArgs e)
        {

        }

        private async Task LoadOrderPage()
        {
            try
            {
                piccc.BringToFront();
                // 1. جلب قائمة كل الطلبات الخاصة بالمستخدم
                var orders = await _orderService.GetOrdersByUserIdAsync(AppSession.CurrentUserId);

                // تفريغ اللوحة قبل إضافة كروت جديدة
                flpOrder.Controls.Clear();

                if (orders != null && orders.Count > 0)
                {
                    string apiBase = _config["ApiSettings:BaseUrl"];

                    // 2. عمل حلقة تكرار على كل طلب في القائمة
                    foreach (var order in orders)
                    {
                        // تجهيز الكرت للطلب الحالي
                        ctrOrderCard ctr = new ctrOrderCard();


                        // 3. ربط البيانات لطلب واحد فقط في كل مرة
                        ctr.BindOrder(order, apiBase);
                        ctr.OnOrderExpand += LoadOrderDetailsInfo;
                        // 4. إضافة الكرت للـ Panel
                        flpOrder.Controls.Add(ctr);
                    }
                }
                else
                {

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error : {ex.Message}");
            }

        }

        private async void pictureBox3_Click(object sender, EventArgs e)
        {


        }

        private void pnlOrderSummary_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label45_Click(object sender, EventArgs e)
        {

        }

        private void guna2Button5_Click(object sender, EventArgs e)
        {
            var contactUs = Microsoft.Extensions.DependencyInjection.ServiceProviderServiceExtensions.GetRequiredService<frmContactUs>(Program.ServiceProvider);
            this.Hide(); // إخفاء الواجهة الرئيسية

            contactUs.ShowDialog(); // فتح الواجهة الجديدة والانتظار حتى تُغلق

            this.Show(); // هذا السطر لن يعمل إلا بعد إغلاق واجهة Contact Us
            contactUs.TopMost = true; // تأكد أن واجهة Contact Us تظهر فوق كل النوا
        }

        private async void guna2Button7_Click(object sender, EventArgs e)
        {
            var updatedUser = new clsUserProfileUpdateRequest(
             Convert.ToInt32(AppSession.CurrentUserId),
             tbFullName.Text,
             tbEmail.Text
         );

            var Inforesult = await _userService.UpdateUserProfileAsync(AppSession.CurrentUserId, updatedUser);

            if (tbPassword.Text.Length > 0)
            {
                if (tbNewPassword.Text.Length > 0)
                {

                    var passwordResult = await _userService.UpdateUserPasswordAsync(AppSession.CurrentUserId, tbNewPassword.Text);
                    if (!passwordResult)
                    {
                        MessageBox.Show("Failed to update password. Please check your current password and try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }
                else
                {
                    MessageBox.Show("Please enter a new password.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }


            if (Inforesult)
            {
                MessageBox.Show("User information updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            else
            {
                MessageBox.Show("Failed to update user information.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void guna2CheckBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (!guna2CheckBox1.Checked)
            {
                tbPassword.ReadOnly = true;
                tbNewPassword.ReadOnly = true;

                tbFullName.ReadOnly = true;
                tbEmail.ReadOnly = true;
            }
            else
            {
                tbPassword.ReadOnly = false;
                tbNewPassword.ReadOnly = false;

                tbFullName.ReadOnly = false;
                tbEmail.ReadOnly = false;

            }
        }

        private void guna2CheckBox1_CheckStateChanged(object sender, EventArgs e)
        {
            if (!guna2CheckBox1.Checked)
            {
                tbPassword.ReadOnly = true;
                tbNewPassword.ReadOnly = true;

                tbFullName.ReadOnly = true;
                tbEmail.ReadOnly = true;
            }
            else
            {
                tbPassword.ReadOnly = false;
                tbNewPassword.ReadOnly = false;

                tbFullName.ReadOnly = false;
                tbEmail.ReadOnly = false;

            }
        }

        private void handlePaymentMethodChange()
        {
            if (btnCreditCard.Checked)
            {
                btnCreditCard.FillColor = Color.FromKnownColor(KnownColor.DimGray);
                btnPaypal.FillColor = Color.FromArgb(253, 247, 243);
            }
            else if (btnPaypal.Checked)
            {
                btnPaypal.FillColor = Color.FromKnownColor(KnownColor.DimGray);
                btnCreditCard.FillColor = Color.FromArgb(253, 247, 243);
            }

        }

        private void guna2Button3_Click(object sender, EventArgs e)
        {
            handlePaymentMethodChange();
        }

        private void guna2Button4_Click(object sender, EventArgs e)
        {
            handlePaymentMethodChange();
        }

        private async void pictureBox5_Click(object sender, EventArgs e)
        {

            flpProducts.Controls.Clear();

            if (string.IsNullOrWhiteSpace(tbSearch.Text))
            {
                await LoadProductsAsync(1);
                return;
            }

            try
            {
                var request = new clsProductSearchRequest(tbSearch.Text, InStockOnly: true);
                var resultsList = await _productService.SearchProductsAsync(request);

                if (resultsList != null && resultsList.Count > 0)
                {
                    string apiBase = _config["ApiSettings:BaseUrl"];

                    foreach (var product in resultsList)
                    {
                        var ctrl = new ctrlProductControl();
                        ctrl.BindProduct(product, apiBase);


                        ctrl.OnAddToCartClicked += Ctrl_OnAddToCartClicked;
                        ctrl.OnBuyNowClicked += Ctrl_OnBuyNowClicked;

                        flpProducts.Controls.Add(ctrl);
                    }
                }
                else
                {
                    MessageBox.Show("No product found with that name.", "Search Result",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                    // اختياري: إعادة تحميل المنتجات الأصلية إذا لم يجد شيئاً
                    // await LoadProductsAsync(); 
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Search failed: {ex.Message}");
            }
        }

        private async void pbNext_Click(object sender, EventArgs e)
        {
            _currentPage++;
            await LoadProductsAsync(_currentPage);
        }

        private async void pbPrev_Click(object sender, EventArgs e)
        {

            if(_currentPage > 1)
            {
                _currentPage--;
                await LoadProductsAsync(_currentPage);
            }

        }
    }
}