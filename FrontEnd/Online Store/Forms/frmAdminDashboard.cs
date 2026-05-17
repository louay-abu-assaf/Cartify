using ContractsLayer.OnlineStore.Shared.DTOs;
using Microsoft.Extensions.Configuration;
using Online_Store.Interfaces;
using Online_Store.Properties;
using ContractsLayer.OnlineStore.Shared.DTOs;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Online_Store.Interfaces;
using Online_Store.Properties; 
using OnlineStore.WinForms;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using System;
using System.Drawing;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Runtime.InteropServices;

namespace Online_Store.Forms
{
    public partial class frmAdminDashboard : Form
    {
        private readonly IProductApiService _productService;
        private readonly ICartApiService _cartService;
        private readonly IConfiguration _config;
        private readonly IUserApiService _userService;
        private readonly IOrderApiService _orderService;
        private readonly IOrderItemApiService _orderItemService;

        private string _apiBaseUrl;
        private string _ImagePath; // مسار الصورة في حال اختيار صورة جديدة

        private int _currentPage = 1;
        private int _currentUserPage = 1;
        private const int _pageSize = 20; // يمكنك تغيير حجم الصفحة حسب رغبتك

        // 🌟 المتغير الأهم لمعرفة حالة الواجهة (إضافة أم تعديل)
        private int? _currentProductId = null;


        public frmAdminDashboard(IProductApiService productService, ICartApiService cartService, IUserApiService userService, IOrderApiService orderService, IOrderItemApiService orderItemService, IConfiguration config)
        {
            InitializeComponent();
            _productService = productService;
            _cartService = cartService;
            _userService = userService;
            _orderService = orderService;
            _orderItemService = orderItemService;
            _config = config;

            // قراءة الرابط الأساسي من الإعدادات
            _apiBaseUrl = _config["ApiSettings:BaseUrl"];
        }

        private void siticoneCloseButton1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private async void frmAdminDashboard_Load(object sender, EventArgs e)
        {
            StyleTabControl();
            SetuproductDataGridView();
            SetupOrdersDataGridView();
            SetupUsersDataGridView();
            LoadAllProductsAsync();
            await LoadStatisticsAsync();
            await LoadOrderDataAsync();
            await LoadUserDataAsync();
        }

        private void StyleTabControl()
        {
            // ── خلفية الـ Sidebar الأساسية ───────────────────────────
            guna2TabControl1.TabMenuBackColor = Color.FromArgb(26, 35, 54);

            // ── حجم الـ Tab ──────────────────────────────────────────
            guna2TabControl1.TabButtonSize = new Size(200, 65);

            // ── Tab العادي (غير نشط) ─────────────────────────────────
            guna2TabControl1.TabButtonIdleState.FillColor = Color.Transparent;
            guna2TabControl1.TabButtonIdleState.ForeColor = Color.LightGray;
            guna2TabControl1.TabButtonIdleState.Font = new Font("Segoe UI", 10f, FontStyle.Regular);
            guna2TabControl1.TabButtonIdleState.BorderColor = Color.Empty;
            guna2TabControl1.TabButtonIdleState.InnerColor = Color.Transparent;

            // ── Tab عند المرور (Hover) ───────────────────────────────
            guna2TabControl1.TabButtonHoverState.FillColor = Color.FromArgb(38, 50, 74);
            guna2TabControl1.TabButtonHoverState.ForeColor = Color.White;
            guna2TabControl1.TabButtonHoverState.Font = new Font("Segoe UI", 10f, FontStyle.Regular);
            guna2TabControl1.TabButtonHoverState.InnerColor = Color.Transparent;

            // ── Tab النشط (Selected) ─────────────────────────────────
            guna2TabControl1.TabButtonSelectedState.FillColor = Color.FromArgb(38, 50, 74);
            guna2TabControl1.TabButtonSelectedState.ForeColor = Color.White;
            guna2TabControl1.TabButtonSelectedState.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
            guna2TabControl1.TabButtonSelectedState.BorderColor = Color.Empty;
            guna2TabControl1.TabButtonSelectedState.InnerColor = Color.FromArgb(242, 113, 20);


        }

        private void SetuproductDataGridView()
        {
            dgvProductData.Columns.Clear();
            dgvProductData.AllowUserToAddRows = false;
            dgvProductData.RowTemplate.Height = 80;
            dgvProductData.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(0, 0, 0);

            // عمود الصورة
            DataGridViewImageColumn imgCol = new DataGridViewImageColumn();
            imgCol.Name = "colImage";
            imgCol.HeaderText = "Image";
            imgCol.ImageLayout = DataGridViewImageCellLayout.Zoom;
            dgvProductData.Columns.Add(imgCol);

            // أعمدة النصوص
            dgvProductData.Columns.Add("colName", "Product Name");
            dgvProductData.Columns.Add("colQty", "Quantity");
            dgvProductData.Columns.Add("colPrice", "Price");
            dgvProductData.Columns.Add("colTotal", "Total");

            // عمود زر التعديل
            DataGridViewButtonColumn editCol = new DataGridViewButtonColumn();
            editCol.Name = "colEdit";
            editCol.HeaderText = "Edit";
            editCol.Text = "✏️ Edit";
            editCol.UseColumnTextForButtonValue = true;
            editCol.FlatStyle = FlatStyle.Flat;
            dgvProductData.Columns.Add(editCol);

            // عمود زر الحذف
            DataGridViewButtonColumn deleteCol = new DataGridViewButtonColumn();
            deleteCol.Name = "colDelete";
            deleteCol.HeaderText = "Delete";
            deleteCol.Text = "🗑️ Delete";
            deleteCol.UseColumnTextForButtonValue = true;
            deleteCol.FlatStyle = FlatStyle.Flat;
            dgvProductData.Columns.Add(deleteCol);

            // الاشتراك في حدث الضغط على الخلية (للأزرار)
            dgvProductData.CellContentClick -= DgvProductData_CellContentClick;
            dgvProductData.CellContentClick += DgvProductData_CellContentClick;
        }

        private void SetupOrdersDataGridView()
        {
            // 1. تنظيف وإعدادات أساسية
            dgvOrdersData.Columns.Clear();
            dgvOrdersData.AllowUserToAddRows = false;

            // 2. ضبط الارتفاعات (قيم متوازنة تشبه جدول المنتجات)
            dgvOrdersData.RowTemplate.Height = 65;
            dgvOrdersData.ColumnHeadersHeight = 55;

            // 3. ضبط الخط والألوان (Segoe UI 10px Regular - لضمان عدم وجود ميلان)
            dgvOrdersData.DefaultCellStyle.Font = new Font("Segoe UI", 10f, FontStyle.Regular);
            dgvOrdersData.DefaultCellStyle.ForeColor = Color.FromArgb(64, 64, 64);
            dgvOrdersData.DefaultCellStyle.SelectionBackColor = Color.FromArgb(231, 229, 255);
            dgvOrdersData.DefaultCellStyle.SelectionForeColor = Color.FromArgb(64, 64, 64);

            // ضبط خط العناوين (Headers)
            dgvOrdersData.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11f, FontStyle.Bold);
            dgvOrdersData.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
            dgvOrdersData.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;

            // 4. إضافة كافة الأعمدة (الأساسية والثانوية)
            dgvOrdersData.Columns.Add("colOrderID", "Order ID");      // مرئي
            dgvOrdersData.Columns.Add("colUserID", "User ID");        // سيتم إخفاؤه
            dgvOrdersData.Columns.Add("colFullName", "Full Name");    // مرئي (Fill)
            dgvOrdersData.Columns.Add("colEmail", "Email");           // سيتم إخفاؤه
            dgvOrdersData.Columns.Add("colDestination", "Address");    // سيتم إخفاؤه
            dgvOrdersData.Columns.Add("colTotal", "Total Price");     // مرئي
            dgvOrdersData.Columns.Add("colCreatedDate", "Date");      // مرئي
            dgvOrdersData.Columns.Add("colShippedDate", "Shipped");    // سيتم إخفاؤه
            dgvOrdersData.Columns.Add("colOrderPriority", "Priority"); // سيتم إخفاؤه
            dgvOrdersData.Columns.Add("colStatus", "Status");         // مرئي

            // 5. إضافة زر "عرض التفاصيل" (بتنسيق يشبه أزرار Edit/Delete)
            DataGridViewButtonColumn detailsCol = new DataGridViewButtonColumn();
            detailsCol.Name = "colShowDetails";
            detailsCol.HeaderText = "Action";
            detailsCol.Text = "👁️ Details";
            detailsCol.UseColumnTextForButtonValue = true;
            detailsCol.FlatStyle = FlatStyle.Flat;
            detailsCol.DefaultCellStyle.BackColor = Color.White;
            detailsCol.DefaultCellStyle.SelectionBackColor = Color.White;
            dgvOrdersData.Columns.Add(detailsCol);

            // 6. التحكم في الظهور (Magic Step 🪄)
            // نخفي الأعمدة التي تجعل الجدول مزدحماً، وسنعرضها لاحقاً في الـ Panel الجانبي
            dgvOrdersData.Columns["colUserID"].Visible = false;
            dgvOrdersData.Columns["colDestination"].Visible = false;
            dgvOrdersData.Columns["colShippedDate"].Visible = false;
            dgvOrdersData.Columns["colOrderPriority"].Visible = false;

            // 7. توزيع عرض الأعمدة (توزيع ذكي)
            dgvOrdersData.Columns["colOrderID"].Width = 80;
            dgvOrdersData.Columns["colFullName"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill; // يأخذ المساحة المتبقية
            dgvOrdersData.Columns["colTotal"].Width = 100;
            dgvOrdersData.Columns["colCreatedDate"].Width = 120;
            dgvOrdersData.Columns["colStatus"].Width = 100;
            dgvOrdersData.Columns["colShowDetails"].Width = 100;

            // محاذاة النص للوسط جهة اليسار ليعطي شكل مرتب
            foreach (DataGridViewColumn col in dgvOrdersData.Columns)
            {
                col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            }

            // 8. الاشتراك في الأحداث
            dgvOrdersData.CellContentClick -= DgvOrdersData_CellContentClick;
            dgvOrdersData.CellContentClick += DgvOrdersData_CellContentClick;
        }


        private void SetupUsersDataGridView()
        {
            // 1. تنظيف وإعدادات أساسية
            dgvUserData.Columns.Clear();
            dgvUserData.AllowUserToAddRows = false;

            // 2. ضبط الارتفاعات (نفس قيم جدول الطلبات لتوحيد الشكل)
            dgvUserData.RowTemplate.Height = 65;
            dgvUserData.ColumnHeadersHeight = 55;

            // 3. ضبط الخط والألوان (نفس الـ Theme)
            dgvUserData.DefaultCellStyle.Font = new Font("Segoe UI", 10f, FontStyle.Regular);
            dgvUserData.DefaultCellStyle.ForeColor = Color.FromArgb(64, 64, 64);
            dgvUserData.DefaultCellStyle.SelectionBackColor = Color.FromArgb(231, 229, 255);
            dgvUserData.DefaultCellStyle.SelectionForeColor = Color.FromArgb(64, 64, 64);

            // ضبط خط العناوين
            dgvUserData.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11f, FontStyle.Bold);
            dgvUserData.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
            dgvUserData.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;

            // 4. إضافة أعمدة المستخدمين (بناءً على الـ DTO الخاص بك)
            dgvUserData.Columns.Add("colUserID", "User ID");       // سيتم إخفاؤه
            dgvUserData.Columns.Add("colFullName", "Full Name");   // مرئي (Fill)
            dgvUserData.Columns.Add("colEmail", "Email");          // مرئي
            dgvUserData.Columns.Add("colRole", "Role");            // مرئي
            dgvUserData.Columns.Add("colCreatedDate", "Joined Date"); // مرئي

            // 5. إضافة زر "تعديل" (بنفس ستايل زر الـ Details)
            DataGridViewButtonColumn editCol = new DataGridViewButtonColumn();
            editCol.Name = "colEditUser";
            editCol.HeaderText = "Action";
            editCol.Text = "✏️ Edit";
            editCol.UseColumnTextForButtonValue = true;
            editCol.FlatStyle = FlatStyle.Flat;
            editCol.DefaultCellStyle.BackColor = Color.White;
            editCol.DefaultCellStyle.SelectionBackColor = Color.White;
            // لمسة إضافية: جعل نص الزر أزرق ليشبه الروابط
            editCol.DefaultCellStyle.ForeColor = Color.Blue;
            dgvUserData.Columns.Add(editCol);

            // 6. التحكم في الظهور
            dgvUserData.Columns["colUserID"].Visible = false; // نخفي الـ ID لأنه غالباً ما بيلزم المستخدم العادي

            // 7. توزيع عرض الأعمدة (توزيع ذكي)
            dgvUserData.Columns["colFullName"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgvUserData.Columns["colEmail"].Width = 200;
            dgvUserData.Columns["colRole"].Width = 100;
            dgvUserData.Columns["colCreatedDate"].Width = 130;
            dgvUserData.Columns["colEditUser"].Width = 100;

            // محاذاة النص
            foreach (DataGridViewColumn col in dgvUserData.Columns)
            {
                col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            }

            // 8. الاشتراك في الأحداث (تأكد من تسمية الميثود صح)
            dgvUserData.CellContentClick -= DgvUsersData_CellContentClick;
            dgvUserData.CellContentClick += DgvUsersData_CellContentClick;
        }



        private async Task LoadAllProductsAsync(int pageNumber = 1)
        {
            // 1. مسح البيانات القديمة
            dgvProductData.Rows.Clear();

            // 2. طلب الصفحة المحددة من السيرفر (مثلاً حجم الصفحة 10)
            var pagedResult = await _productService.GetAllProductsAsync(pageNumber, 10);

            // 3. التحقق من وجود بيانات داخل Items
            if (pagedResult?.Items != null)
            {
                foreach (var item in pagedResult.Items)
                {
                    int rowIndex = dgvProductData.Rows.Add();
                    var row = dgvProductData.Rows[rowIndex];

                    // تخزين الكائن بالكامل في الـ Tag للرجوع إليه لاحقاً
                    row.Tag = item;

                    // تعبئة النصوص
                    row.Cells["colName"].Value = item.ProductName.Trim();
                    row.Cells["colQty"].Value = item.Quantity;
                    row.Cells["colPrice"].Value = item.Price.ToString("C2");

                    // حساب المجموع الكلي للسطر (السعر * الكمية)
                    row.Cells["colTotal"].Value = (item.Quantity * item.Price).ToString("C2");

                    // تعيين صورة افتراضية حتى يتم تحميل الصورة الحقيقية
                    row.Cells["colImage"].Value = Resources.icons8_product_480;


                    LoadImageToCellAsync(item.ImagePath, (DataGridViewImageCell)row.Cells["colImage"]);

                    lblPageNumber.Text = $"{_currentPage}";

                    label7.Text = $"{_currentPage}";
                }
            }
        }

        private async Task LoadOrderDataAsync(int pageNumber = 1)
        {
            try
            {
                dgvOrdersData.Rows.Clear();
                var pagedResult = await _orderService.GetAllOrdersAsync(pageNumber, _pageSize);

                if (pagedResult != null)
                {
                    foreach (var order in pagedResult)
                    {
                        int rowIndex = dgvOrdersData.Rows.Add();
                        var row = dgvOrdersData.Rows[rowIndex];

                        row.Tag = order;

                        row.Cells["colOrderID"].Value = order.OrderID;
                        row.Cells["colUserID"].Value = order.UserID;
                        row.Cells["colFullName"].Value = order.FullName;
                        row.Cells["colEmail"].Value = order.Email;
                        row.Cells["colDestination"].Value = order.Destination;
                        row.Cells["colTotal"].Value = order.TotalPrice.ToString("C2");
                        row.Cells["colCreatedDate"].Value = order.CreatedDate.ToString("yyyy-MM-dd HH:mm");

                        row.Cells["colShippedDate"].Value = order.ShippedDate.HasValue
                            ? order.ShippedDate.Value.ToString("yyyy-MM-dd HH:mm")
                            : "N/A";

                        row.Cells["colOrderPriority"].Value = order.OrderPriority;

                        string status = order.ShippedDate.HasValue ? "Shipped 🚚" : "Pending ⏳";
                        row.Cells["colStatus"].Value = status;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading orders: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            lblPageNumber.Text = $"{_currentPage}";
        }

        private async Task LoadUserDataAsync(int pageNumber = 1)
        {
            try
            {
                dgvUserData.Rows.Clear();
                var users = await _userService.GetAllUsersAsync(pageNumber, _pageSize);

                if (users != null)
                {
                    foreach (var user in users)
                    {
                        int rowIndex = dgvUserData.Rows.Add();
                        var row = dgvUserData.Rows[rowIndex];

                        row.Tag = user; // تخزين الكائن بالكامل

                        row.Cells["colUserID"].Value = user.UserID;
                        row.Cells["colFullName"].Value = user.FullName;
                        row.Cells["colEmail"].Value = user.Email;
                        row.Cells["colRole"].Value = user.Role;
                        row.Cells["colCreatedDate"].Value = user.CreatedDate.ToString("yyyy-MM-dd");

                    }
                }

                lblUserPageNumber.Text = $"{_currentUserPage}";
            }

            catch (Exception ex)
            {
                MessageBox.Show("Error loading user data: " + ex.Message);
            }
        }

        private async Task LoadStatisticsAsync()
        {
            try
            {
                // 1. جلب البيانات (الآن ترجع List مباشرة حسب تعديلك الأخير)
                var productsResult = await _productService.GetAllProductsAsync(1, int.MaxValue);
                var ordersList = await _orderService.GetAllOrdersAsync(1, int.MaxValue);
                var usersList = await _userService.GetAllUsersAsync(1, int.MaxValue);

                // 2. إحصائيات المنتجات (بفرض أن المنتجات لسه بترجع PagedResult)
                if (productsResult?.Items != null)
                {
                    var products = productsResult.Items;
                    lblTotalProducts.Text = productsResult.TotalCount.ToString();
                    lblInStock.Text = products.Count(p => p.Quantity > 5).ToString();
                    lblLowStock.Text = products.Count(p => p.Quantity > 0 && p.Quantity <= 5).ToString();
                    lblOutStock.Text = products.Count(p => p.Quantity == 0).ToString();
                }

                // 3. إحصائيات الطلبات (تعديل الـ List)
                if (ordersList != null)
                {
                    // هنا نستخدم ordersList مباشرة لأنه هو الـ List
                    int shippedCount = ordersList.Count(o => o.ShippedDate.HasValue);
                    int pendingCount = ordersList.Count(o => !o.ShippedDate.HasValue);

                    lblShippedOrder.Text = shippedCount.ToString();
                    lblPandingOrder.Text = pendingCount.ToString();
                }

                // 4. إحصائيات المستخدمين (تعديل الـ List)
                if (usersList != null)
                {
                    // هنا نستخدم usersList مباشرة
                    int totalUsers = usersList.Count;
                    int adminCount = usersList.Count(u => u.Role.Equals("Admin", StringComparison.OrdinalIgnoreCase));
                    int customerCount = usersList.Count(u => u.Role.Equals("User", StringComparison.OrdinalIgnoreCase)
                                                      || u.Role.Equals("Customer", StringComparison.OrdinalIgnoreCase));

                    lblTotalUsers.Text = totalUsers.ToString();
                    lblNumberOfAdmin.Text = adminCount.ToString();
                    lblNumberOfCustomer.Text = customerCount.ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading statistics: " + ex.Message);
            }
        }
        private async void LoadImageToCellAsync(string imagePath, DataGridViewImageCell cell)
        {
            if (string.IsNullOrEmpty(imagePath)) return;

            string fullUrl = imagePath;
            if (!imagePath.StartsWith("http"))
            {
                string baseUrl = _apiBaseUrl?.TrimEnd('/') ?? "";
                if (!imagePath.StartsWith("/")) imagePath = "/" + imagePath;
                fullUrl = baseUrl + imagePath;
            }

            try
            {
                using (HttpClient client = new HttpClient())
                {
                    var imageBytes = await client.GetByteArrayAsync(fullUrl);
                    using (var ms = new System.IO.MemoryStream(imageBytes))
                    {
                        Image img = Image.FromStream(ms);
                        cell.Value = new Bitmap(img);
                    }
                }
            }
            catch
            {

            }
        }

        private void DgvProductData_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                string columnName = dgvProductData.Columns[e.ColumnIndex].Name;
                var product = (clsProductResponse)dgvProductData.Rows[e.RowIndex].Tag;

                if (columnName == "colEdit")
                {
                    _currentProductId = product.ProductID;

                    tbName.Text = product.ProductName.Trim();
                    tbPrice.Text = product.Price.ToString();
                    NumericQuantity.Value = product.Quantity;


                    if (dgvProductData.Rows[e.RowIndex].Cells["colImage"].Value is Bitmap img)
                    {
                        pbProductImage.Image = new Bitmap(img);
                    }
                    else
                    {
                        pbProductImage.Image = Resources.icons8_product_480;
                    }

                    _ImagePath = null;
                    guna2Button2.Text = "Update Product";

                }

                else if (columnName == "colDelete")
                {
                    var result = MessageBox.Show($"Are you sure you want to delete {product.ProductName}?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                    if (result == DialogResult.Yes)
                    {

                        dgvProductData.Rows.RemoveAt(e.RowIndex);
                        MessageBox.Show("Product deleted.");
                    }
                }
            }
        }

        private clsOrderResponse _currentSelectedOrder = null;

        private void DgvOrdersData_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

            pnlStatus.Visible = true;
            if (e.RowIndex >= 0 && dgvOrdersData.Columns[e.ColumnIndex].Name == "colShowDetails")
            {
                var order = (clsOrderResponse)dgvOrdersData.Rows[e.RowIndex].Tag;
                _currentSelectedOrder = order;

                pnlOrderDetails.Visible = true;

                lblDetailOrderID.Text = $"Order ID : {order.OrderID}";
                lblOrderFullName.Text = $"{order.FullName}";
                lblOrderEmail.Text = $"{order.Email}";
                lblOrderDestination.Text = $"{order.Destination}";
                lblOrderTotalPrice.Text = $"{order.TotalPrice.ToString("C2")}";
                lblOrderCreatedDate.Text = $"{order.CreatedDate.ToString("yyyy-MM-dd")}";
                string status;
                if (order.ShippedDate == null)
                    status = "Pending";
                else
                    status = "Delivered";


                SetStatus(status);

                lblOrderShippedStatus.Text = status;
                lblOrderShippedDate.Text = order.ShippedDate.HasValue
                    ? $"{order.ShippedDate.Value.ToString("yyyy-MM-dd")}"
                    : "Not Shipped Yet";

                lblOrderPriority.Text = $"{order.OrderPriority}";

                if (order.ShippedDate.HasValue)
                {
                    btnShipOrder.Enabled = false;
                    btnShipOrder.Text = "Order Already Shipped";
                    btnShipOrder.FillColor = System.Drawing.Color.Gray;
                }
                else
                {
                    btnShipOrder.Enabled = true;
                    btnShipOrder.Text = "Mark as Shipped 🚚";
                    btnShipOrder.FillColor = System.Drawing.Color.FromArgb(242, 113, 20);
                }
            }
        }

        private void DgvUsersData_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // التأكد أن الضغط تم على صف حقيقي وعلى عمود الـ Edit
            if (e.RowIndex >= 0 && dgvUserData.Columns[e.ColumnIndex].Name == "colEditUser")
            {
                // 1. استخراج كائن المستخدم من الـ Tag
                var user = (clsUserResponse)dgvUserData.Rows[e.RowIndex].Tag;

                // يمكنك هنا تخزين المستخدم الحالي في متغير على مستوى الكلاس إذا احتجت للتحديث لاحقاً
                // _currentSelectedUser = user;

                // 2. إظهار بانل التعديل (افترضت أن اسم البانل pnlEditUser)
                pnlUserRole.Visible = true;
                cbEditRole.Visible = true;

                // 3. تعبئة البيانات في الأدوات (Labels/TextBoxes) بناءً على الـ DTO
                lblUserID.Text = $"{user.UserID}";
                lblFullName.Text = user.FullName;
                lblUserFullName.Text = user.FullName;
                lblUserEmail.Text = user.Email;
                lblUserRole.Text = user.Role;
                lblRole.Text = user.Role;
                // إذا كان لديك ComboBox للصلاحيات
                cbEditRole.SelectedItem = user.Role;

                // عرض تاريخ الانضمام
                lblUserCreatedDate.Text = $"Joined on: {user.CreatedDate.ToString("yyyy-MM-dd")}";

            }
        }
        void SetStatus(string status)
        {
            lblOrderShippedStatus.Text = "● " + status;

            switch (status)
            {
                case "Delivered":
                    pnlStatus.BackColor = Color.FromArgb(220, 245, 220);
                    pnlStatus.BorderColor = Color.FromArgb(220, 245, 220);
                    lblOrderShippedStatus.ForeColor = Color.Green;
                    break;

                case "Pending":
                    pnlStatus.BackColor = Color.FromArgb(255, 245, 200);
                    pnlStatus.BorderColor = Color.FromArgb(255, 245, 200);
                    lblOrderShippedStatus.ForeColor = Color.DarkOrange;
                    break;

            }
        }

        private void SearchProduct()
        {
            string searchValue = guna2TextBox2.Text?.Trim() ?? string.Empty;

            dgvProductData.SuspendLayout();

            foreach (DataGridViewRow row in dgvProductData.Rows)
            {
                if (row.IsNewRow) continue;

                string cellValue = Convert.ToString(row.Cells["colName"].Value) ?? string.Empty;

                bool match = string.IsNullOrEmpty(searchValue)
                    ? true
                    : cellValue.IndexOf(searchValue, StringComparison.OrdinalIgnoreCase) >= 0;

                row.Visible = match;
            }

            dgvProductData.ResumeLayout();

            if (dgvProductData.CurrentCell == null || !dgvProductData.CurrentCell.OwningRow.Visible)
                dgvProductData.ClearSelection();
        }


        private void SearchOrder()
        {
            string searchValue = tbOrderSearch.Text?.Trim() ?? string.Empty;

            dgvOrdersData.SuspendLayout();

            foreach (DataGridViewRow row in dgvOrdersData.Rows)
            {
                if (row.IsNewRow) continue;

                string cellValue = Convert.ToString(row.Cells["colEmail"].Value) ?? string.Empty;

                bool match = string.IsNullOrEmpty(searchValue)
                    ? true
                    : cellValue.IndexOf(searchValue, StringComparison.OrdinalIgnoreCase) >= 0;

                row.Visible = match;
            }

            dgvOrdersData.ResumeLayout();

            if (dgvOrdersData.CurrentCell == null || !dgvOrdersData.CurrentCell.OwningRow.Visible)
                dgvOrdersData.ClearSelection();
        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {
            SearchProduct();
        }

        private void guna2TextBox2_TextChanged(object sender, EventArgs e)
        {
            SearchProduct();
        }

        private async Task SaveProductAsync()
        {
            if (!decimal.TryParse(tbPrice.Text, out decimal price))
            {
                MessageBox.Show("Please enter a valid numeric price (e.g., 1200.50).", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(tbName.Text))
            {
                MessageBox.Show("Please enter a product name.");
                return;
            }

            bool isSuccess = false;

            if (_currentProductId.HasValue)
            {
                var updateRequest = new clsProductUpdateRequest(
                    ProductID: _currentProductId.Value,
                    ProductName: tbName.Text.Trim(),
                    Price: price,
                    Quantity: (int)NumericQuantity.Value,
                    ImagePath: _ImagePath
                );

                isSuccess = await _productService.UpdateProductAsync(updateRequest);
            }
            else
            {
                var newProduct = new clsProductCreateRequest(
                    ProductName: tbName.Text.Trim(),
                    Price: price,
                    Quantity: (int)NumericQuantity.Value,
                    ImagePath: _ImagePath
                );

                isSuccess = await _productService.CreateProductAsync(newProduct);
            }

            if (isSuccess)
            {
                string message = _currentProductId.HasValue ? "Product updated successfully!" : "Product added successfully!";
                MessageBox.Show(message, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                ClearFields();
                LoadAllProductsAsync();
            }
            else
            {
                MessageBox.Show("Failed to save product. Please check the server connection.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearFields()
        {
            tbName.Text = string.Empty;
            tbPrice.Text = string.Empty;
            NumericQuantity.Value = 0;
            pbProductImage.Image = Resources.icons8_product_480;

            _ImagePath = null;
            _currentProductId = null;
            guna2Button2.Text = "Add Product";
        }

        private async void guna2Button2_Click(object sender, EventArgs e)
        {
            guna2Button2.Enabled = false;

            await SaveProductAsync();

            guna2Button2.Enabled = true;
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    _ImagePath = openFileDialog.FileName;

                    // طريقة ذكية لتحميل الصورة دون قفل الملف
                    using (var tempImg = Image.FromFile(_ImagePath))
                    {
                        pbProductImage.Image = new Bitmap(tempImg);
                    }
                }
            }
        }

        private void panel6_Paint(object sender, PaintEventArgs e)
        {
        }

        private void guna2Button4_Click(object sender, EventArgs e)
        {
            LoadAllProductsAsync(1);
            _currentPage = 1;
        }

        private void guna2Button3_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void guna2Button6_Click(object sender, EventArgs e)
        {
            try
            {
                if (Program.ServiceProvider == null)
                {
                    MessageBox.Show("Service Provider is not initialized!");
                    return;
                }

                var mainScreen = Program.ServiceProvider.GetRequiredService<frmMainScreen>();

                if (mainScreen != null)
                {
                    // استخدم Hide بحذر
                    this.Hide();

                    mainScreen.FormClosed += (s, args) =>
                    {
                        this.Show();
                        this.BringToFront();
                    };

                    mainScreen.Show();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("CRITICAL ERROR: " + ex.ToString());
                MessageBox.Show($"حدث خطأ داخلي في واجهة الزبون: {ex.Message}");
                this.Show();
            }
        }

        private async void guna2Button8_Click(object sender, EventArgs e)
        {
            await LoadOrderDataAsync();
            await LoadStatisticsAsync();
        }

        private void pictureBox12_Click(object sender, EventArgs e)
        {
            SearchOrder();
        }

        private void tbOrderSearch_TextChanged(object sender, EventArgs e)
        {
            SearchOrder();

        }

        private void pnlOrderDetails_Paint(object sender, PaintEventArgs e)
        {

        }

        private void GenerateOrderPdf(string filePath)
        {
            Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(1, QuestPDF.Infrastructure.Unit.Centimetre);
                    page.PageColor(Colors.White);
                    page.DefaultTextStyle(x => x.FontSize(11).FontFamily("Segoe UI"));

                    page.Header().Row(row =>
                    {
                        row.RelativeItem().Column(col =>
                        {
                            col.Item().Text("CARTIFY INVOICE").FontSize(24).SemiBold().FontColor(Colors.Orange.Medium);
                            col.Item().Text($"Order ID: #{_currentSelectedOrder.OrderID}");
                            col.Item().Text($"Date: {_currentSelectedOrder.CreatedDate:yyyy-MM-dd}");
                        });

                        row.RelativeItem().AlignRight().Column(col =>
                        {
                            col.Item().Text("Store Admin Panel").SemiBold();
                            col.Item().Text("Louay Abu Assaf").FontSize(10); //
                        });
                    });

                    page.Content().PaddingVertical(20).Column(col =>
                    {
                        col.Item().PaddingBottom(10).Text("Customer Details").SemiBold().Underline();
                        col.Item().Text($"Name: {_currentSelectedOrder.FullName}");
                        col.Item().Text($"Email: {_currentSelectedOrder.Email}");
                        col.Item().Text($"Destination: {_currentSelectedOrder.Destination}");
                        col.Item().Text($"Priority: {_currentSelectedOrder.OrderPriority}");

                        col.Item().PaddingVertical(10).LineHorizontal(1).LineColor(Colors.Grey.Lighten2);

                        col.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.ConstantColumn(150);
                                columns.RelativeColumn();
                                columns.RelativeColumn();
                                columns.RelativeColumn();
                            });


                            table.Header(header =>
                            {
                                header.Cell().Text("Item Name").SemiBold();
                                header.Cell().Text("Price").SemiBold();
                                header.Cell().Text("Quantity").SemiBold();
                                header.Cell().Text("Total").SemiBold();
                            });

                            // إضافة صفوف المنتجات
                            foreach (var item in _currentSelectedOrder.Items)
                            {
                                table.Cell().Text(item.ProductName);
                                table.Cell().Text($"{item.Price:C}");
                                table.Cell().Text($"{item.Quantity}");
                                decimal totalRowPrice = item.Price * item.Quantity;
                                table.Cell().Text($"{totalRowPrice:C}");
                            }
                        });


                        col.Item().AlignRight().PaddingTop(20).Text($"Total Amount: {_currentSelectedOrder.TotalPrice:C}")
                           .FontSize(16).SemiBold().FontColor(Colors.Orange.Darken2);
                    });

                    page.Footer().AlignCenter().Text(x =>
                    {
                        x.Span("Generated by Cartify Store - ");
                        x.CurrentPageNumber();
                    });
                });
            }).GeneratePdf(filePath);
        }

        private void btnExportPDF_Click(object sender, EventArgs e)
        {
            if (_currentSelectedOrder == null)
            {
                MessageBox.Show("Please Select An Order First !", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "PDF Files|*.pdf";
            saveFileDialog.Title = "Save Order Invoice";
            saveFileDialog.FileName = $"Order_{_currentSelectedOrder.OrderID}.pdf";

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    GenerateOrderPdf(saveFileDialog.FileName);

                    MessageBox.Show("Invoice exported successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"An error occurred while exporting: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private async void btnShipOrder_Click(object sender, EventArgs e)
        {
            var result = await _orderService.MarkOrderAsShippedAsync(_currentSelectedOrder.OrderID);
            if (result)
            {
                MessageBox.Show("Order marked as shipped!");
                await LoadOrderDataAsync();
            }
            else
            {
                MessageBox.Show("Failed to update order status. Please try again.");
            }
        }

        private async void pbNext_Click(object sender, EventArgs e)
        {
            _currentPage++;
            await LoadOrderDataAsync(_currentPage);
        }

        private async void pbPrev_Click(object sender, EventArgs e)
        {
            if (_currentPage > 0)
            {
                --_currentPage;
                await LoadOrderDataAsync(_currentPage);
            }
        }

        private async void pictureBox15_Click(object sender, EventArgs e)
        {
            _currentPage++;
            await LoadAllProductsAsync(_currentPage);
        }

        private async void pictureBox38_Click(object sender, EventArgs e)
        {
            if (_currentPage > 0)
            {
                --_currentPage;
                await LoadAllProductsAsync(_currentPage);
            }
        }
        private async void btnDeleteUser_Click(object sender, EventArgs e)
        {
            // 1. التأكد أن هناك صفاً محدداً في الجدول
            if (dgvUserData.CurrentRow == null)
            {
                MessageBox.Show("Please select a user first.");
                return;
            }

            // 2. استخراج الـ ID من الـ Tag
            var user = (clsUserResponse)dgvUserData.CurrentRow.Tag;
            int userId = user.UserID;

            // 3. رسالة تأكيد (ضرورية جداً في الحذف)
            var confirmResult = MessageBox.Show($"Are you sure you want to delete {user.FullName}?",
                                             "Confirm Delete",
                                             MessageBoxButtons.YesNo,
                                             MessageBoxIcon.Warning);

            if (confirmResult == DialogResult.Yes)
            {
                try
                {
                    // 4. استدعاء السيرفس وتمرير الـ ID
                    var result = await _userService.DeleteUserAsync(userId);

                    if (result) // افترضت أن الدالة ترجع true عند النجاح
                    {
                        MessageBox.Show("User deleted successfully.");
                        // 5. تحديث الجدول بعد الحذف
                        await LoadUserDataAsync(_currentUserPage);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error deleting user: " + ex.Message);
                }
            }
        }

        private async void guna2Button11_Click(object sender, EventArgs e)
        {
            var user = (clsUserResponse)dgvUserData.CurrentRow.Tag;
            int userId = user.UserID;
            var request = new clsAdminUserUpdateRequest(userId, user.FullName, user.Email, cbEditRole.Text);

            var result = await _userService.UpdateUserByAdminAsync(userId, request);

            if (result)
            {
                MessageBox.Show("User Updated Successfully.", "update", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Failed to Update User info.", "update", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }

        private async void guna2Button9_Click(object sender, EventArgs e)
        {
            await LoadUserDataAsync(1);
        }

        private async void pictureBox39_Click(object sender, EventArgs e)
        {


               _currentUserPage++;
                await LoadUserDataAsync(_currentUserPage);
            
        }

        private async void pictureBox40_Click(object sender, EventArgs e)
        {
            if (_currentPage > 0)
            {
                --_currentUserPage;
                await LoadUserDataAsync(_currentUserPage);
            }
        }
    }
}