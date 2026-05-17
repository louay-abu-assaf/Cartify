using ContractsLayer.OnlineStore.Shared.DTOs;
using Online_Store.Properties;
using System;
using System.Drawing;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Online_Store.UserControls
{
    public partial class ctrOrderCard : UserControl
    {
        // ══════════════════════════════════════════════════════════
        //  Fields
        // ══════════════════════════════════════════════════════════
        private bool isExpanded = false;
        private System.Windows.Forms.Timer t = new System.Windows.Forms.Timer();

        private int collapsedHeight = 120;
        private int expandedHeight;
        private int animationStep = 15;

        // 🌟 تعريف الخطوط مرة واحدة لمنع تسريب الذاكرة (Memory Leak)
        private readonly Font _productNameFont = new Font("Segoe UI", 10, FontStyle.Bold);
        private readonly Font _productIdFont = new Font("Segoe UI", 8);

        private string _apiBaseUrl;
        public event EventHandler<int> OnOrderExpand;
        int CurrentOrderID;

        // ══════════════════════════════════════════════════════════
        //  Constructor
        // ══════════════════════════════════════════════════════════
        public ctrOrderCard()
        {
            InitializeComponent();

            SetupGrid();
        }

        // 🔹 كلاس لتخزين بيانات المنتج داخل Tag
        private class ItemData
        {
            public Image Image { get; set; }
            public string Name { get; set; }
            public int ProductID { get; set; }
        }

        // ══════════════════════════════════════════════════════════
        //  Public Methods (Data Binding)
        // ══════════════════════════════════════════════════════════
        public void BindOrder(clsOrderResponse order, string apiBaseUrl = "")
        {
            _apiBaseUrl = apiBaseUrl;
            CurrentOrderID = order.OrderID;
            lblOrderID.Text = $"#ORDER-{order.OrderID}";
            lblOrderDate.Text = order.CreatedDate.ToString("dd MMM yyyy");
            lblTotal.Text = order.TotalPrice.ToString("C2");
            lblSubPrice.Text = "Subtotal : " + order.TotalPrice.ToString("C2");
            lblAddress.Text = order.Destination;
            lblCount.Text = $"Items: {order.Items?.Count ?? 0}";


            string status;
            if (order.ShippedDate == null)
                status = "Pending";
            else
                status = "Delivered";

            SetStatus(status);


            dgvOrdersData.Rows.Clear();

            if (order.Items == null) return;

            foreach (var item in order.Items)
            {
                int rowIndex = dgvOrdersData.Rows.Add();
                var row = dgvOrdersData.Rows[rowIndex];

                // نحط بيانات المنتج داخل Tag
                row.Cells["Product"].Tag = new ItemData
                {
                    Image = LoadProductImage(item.ImagePath),
                    Name = item.ProductName,
                    ProductID = item.ProductID


                };
                row.Cells["Qty"].Value = item.Quantity;
                row.Cells["Price"].Value = item.Price.ToString("C2");
                row.Cells["Total"].Value = (item.Quantity * item.Price).ToString("C2");

            }


            // نحسب الارتفاع الحقيقي:
            // 1. ارتفاع الهيدر (pnlHeader.Height)
            // 2. ارتفاع الداتا جريد بناءً على عدد الصفوف وحجم السطر (80 بكسل لكل سطر كما عرّفته بالأسفل)
            // 3. مسافة إضافية في الأسفل ليظهر الـ Label الخاص بـ TotalPrice
            int rowsHeight = (dgvOrdersData.Rows.Count * 80);

            // الهيدر + 6 بكسل المسافة بين الهيدر والبانل + ارتفاع الـ pnlDetails
            pnlDetails.Height = rowsHeight + 70; // 70 مساحة كافية بالأسفل للنص lblTotal
            dgvOrdersData.Height = rowsHeight + 30; // +30 للرأس (Header)
            panel1.Height = dgvOrdersData.Height; // 👈 تحديث ارتفاع الحاوية التي تحمل الـ Grid

            // نحدث ارتفاع الكرت بالكامل ليكون الهيدر + البانل الداخلي
            expandedHeight = pnlHeader.Height + pnlDetails.Height + 10;

            // ನحدث مكان Label السعر ليكون بالأسفل دائماً
            // إذا كان مكان label1 هو X=861، نتأكد أن lblTotal بجانبه مباشرة (مثلاً X=990)
            label1.Top = dgvOrdersData.Bottom + 10; // 👈 نضعه مباشرة تحت الـ Grid وليس اللوحة لضمان ظهوره
            lblTotal.Top = dgvOrdersData.Bottom + 10;
            lblTotal.Left = label1.Right + 10;

            lblTotal.BringToFront();
            label1.BringToFront();
        }

        // ══════════════════════════════════════════════════════════
        //  Private Helper Methods
        // ══════════════════════════════════════════════════════════
        private void SetupGrid()
        {
            dgvOrdersData.Columns.Clear();

            dgvOrdersData.BorderStyle = BorderStyle.None;
            dgvOrdersData.BackgroundColor = Color.White;
            dgvOrdersData.RowHeadersVisible = false;

            dgvOrdersData.EnableHeadersVisualStyles = false;
            dgvOrdersData.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;

            dgvOrdersData.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvOrdersData.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(0, 0, 0); 

            dgvOrdersData.DefaultCellStyle.SelectionBackColor = Color.FromArgb(254, 248, 245);
            dgvOrdersData.DefaultCellStyle.SelectionForeColor = Color.Black;

            dgvOrdersData.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvOrdersData.RowTemplate.Height = 80;

            dgvOrdersData.AllowUserToAddRows = false;
            dgvOrdersData.AllowUserToResizeRows = false;

            dgvOrdersData.Columns.Add("Product", "Product");
            dgvOrdersData.Columns.Add("Qty", "Quantity");
            dgvOrdersData.Columns.Add("Price", "Price");
            dgvOrdersData.Columns.Add("Total", "Total");

            dgvOrdersData.Columns["Product"].Width = 300;
            dgvOrdersData.Columns["Qty"].Width = 80;
            dgvOrdersData.Columns["Price"].Width = 100;
            dgvOrdersData.Columns["Total"].Width = 100;
        }

        void SetStatus(string status)
        {
            lblStatus.Text = "● " + status;

            switch (status)
            {
                case "Delivered":
                    pnlStatus.BackColor = Color.FromArgb(220, 245, 220);
                    pnlStatus.BorderColor = Color.FromArgb(220, 245, 220);
                    lblStatus.ForeColor = Color.Green;
                    break;

                case "Pending":
                    pnlStatus.BackColor = Color.FromArgb(255, 245, 200);
                    pnlStatus.BorderColor = Color.FromArgb(255, 245, 200);
                    lblStatus.ForeColor = Color.DarkOrange;
                    break;

            }
        }

        private Image LoadProductImage(string imagePath)
        {
            try
            {
                if (string.IsNullOrEmpty(imagePath))
                    return Resources.Edit_Profile;

                // 1. إذا كان المسار عبارة عن ملف محلي موجود مسبقاً
                if (System.IO.File.Exists(imagePath))
                    return Image.FromFile(imagePath);

                string fullUrl = imagePath;

                // 2. إذا كان المسار قادماً من الداتابيز (مثال: /Online_Store_Images/name.jpg)
                if (!imagePath.StartsWith("http"))
                {
                    if (string.IsNullOrEmpty(_apiBaseUrl))
                        return Resources.Edit_Profile; // لحماية الكود في حال نسينا تمرير الـ API Base Url

                    string baseUrl = _apiBaseUrl.TrimEnd('/');
                    if (!imagePath.StartsWith("/"))
                        imagePath = "/" + imagePath;

                    fullUrl = baseUrl + imagePath;
                }

                // 3. تخطي فحص شهادة الأمان (مهم جداً عند العمل مع https://localhost)
                System.Net.ServicePointManager.ServerCertificateValidationCallback =
                    (sender, certificate, chain, sslPolicyErrors) => true;

                // 4. تحميل الصورة
                using (var wc = new System.Net.WebClient())
                {
                    byte[] data = wc.DownloadData(fullUrl);
                    using (var ms = new System.IO.MemoryStream(data))
                    {
                        return new Bitmap(Image.FromStream(ms));
                    }
                }
            }
            catch (Exception ex)
            {
                // إذا فشل التحميل لأي سبب يعود للصورة الافتراضية
                // Console.WriteLine(ex.Message); // يمكنك تفعيلها لمعرفة الخطأ بالتحديد في الـ Output
                return Resources.Edit_Profile;
            }
        }
        // ══════════════════════════════════════════════════════════
        //  Events
        // ══════════════════════════════════════════════════════════
        private void ctrOrderCard_Load(object sender, EventArgs e)
        {
            t.Interval = 15;
            t.Tick += Animate;

            dgvOrdersData.CellPainting += dgvOrdersData_CellPainting;

            pnlDetails.Visible = false;
            this.Height = collapsedHeight;
        }

        private void btnExpand_Click(object sender, EventArgs e)
        {
            OnOrderExpand?.Invoke(this, CurrentOrderID);

            if (t.Enabled) return;

            isExpanded = !isExpanded;

            if (isExpanded)
            {
                pnlDetails.Visible = true;
            }
            else
            {
                // لا تخفي اللوحة هنا مباشرة لكي يستمر التأثير الحركي للساقط (Height يعود تدريجياً)
                // سنقوم بإخفائها داخل دالة Animate عندما يصل الارتفاع إلى collapsedHeight
            }

            t.Start();
        }

        private void Animate(object sender, EventArgs e)
        {
            if (isExpanded)
            {
                this.Height += animationStep;

                if (this.Height >= expandedHeight)
                {
                    this.Height = expandedHeight;
                    t.Stop();
                    btnExpand.Image = Resources.icons8_collapse_arrow_500;
                }
            }
            else
            {
                this.Height -= animationStep;

                if (this.Height <= collapsedHeight)
                {
                    this.Height = collapsedHeight;
                    t.Stop();
                    pnlDetails.Visible = false;
                    btnExpand.Image = Resources.icons8_expand_500;
                }
            }
        }

        private void dgvOrdersData_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            // رسم مخصص لعمود المنتج فقط
            if (e.ColumnIndex == dgvOrdersData.Columns["Product"].Index && e.RowIndex >= 0)
            {
                e.PaintBackground(e.ClipBounds, true);

                var data = dgvOrdersData.Rows[e.RowIndex].Cells["Product"].Tag as ItemData;

                if (data.Image != null)
                {
                    // تكبير حجم الصورة لـ 60x60 وتوسيطها عمودياً (الارتفاع الجديد للسطر 80)
                    // الإحداثي Y = 10 عشان تكون بالنص (80 - 60 = 20 / 2 = 10)
                    e.Graphics.DrawImage(data.Image,
                        new Rectangle(e.CellBounds.X + 5, e.CellBounds.Y + 10, 60, 60));
                }

                // تعديل مكان النص ليبدأ بعد الصورة (بعد 70 بكسل من بداية الخلية)
                e.Graphics.DrawString(data.Name,
                    _productNameFont,
                    Brushes.Black,
                    e.CellBounds.X + 70, e.CellBounds.Y + 15); // حركناه لـ 70 بدل 50

                e.Graphics.DrawString("ID: " + data.ProductID,
                    _productIdFont,
                    Brushes.Gray,
                    e.CellBounds.X + 70, e.CellBounds.Y + 40); // حركناه لـ 70 بدل 50

                e.Handled = true;
            }
        }

        private void pnlDetails_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}