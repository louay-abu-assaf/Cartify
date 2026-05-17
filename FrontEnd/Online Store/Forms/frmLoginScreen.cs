using Microsoft.Extensions.DependencyInjection;
using Online_Store.Classes;
using Online_Store.Forms;
using Online_Store.Interfaces;
using OnlineStore.WinForms;
using OnlineStore.WinForms.Helpers;
using OnlineStore.WinForms.Services; // مسار الـ IAuthApiService
using System;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace Online_Store
{
    public partial class frmLoginScreen : Form
    {
        // 1. تعريف خدمة تسجيل الدخول
        private readonly IAuthApiService _authService;

        // 2. حقن الخدمة عبر الـ Constructor
        public frmLoginScreen(IAuthApiService authService)
        {
            InitializeComponent();
            _authService = authService;
        }

        // زر إغلاق الشاشة (X)
        private void siticoneCloseButton1_Click(object sender, EventArgs e)
        {
            // إذا أغلق المستخدم الشاشة، نرسل إشارة Cancel ليتم إغلاق البرنامج بالكامل

        }


        private void LoadRemamberMe()
        {
            var credentials = RegistryHelper.GetCredentials();

            // تعبئة البيانات وتفعيل الـ CheckBox بناءً على ما خزنّاه
            if (credentials.IsRemembered)
            {
                tbEmail.Text = credentials.Email;
                tbPassword.Text = credentials.Password;
                chkRememberMe.Checked = true; // تفعيل الزر لأنه كان مفعلاً آخر مرة
            }
            else
            {
                // إذا لم يكن هناك تذكرني، نتأكد أن الحقول فارغة
                tbEmail.Text = "";
                tbPassword.Text = "";
                chkRememberMe.Checked = false;
            }
        }

        private void RemamberMe(string email, string password)
        {
            if (chkRememberMe.Checked)
            {
                RegistryHelper.SaveCredentials(email, password, true);
            }
            else
            {
                // إذا أزال الصح، نمسح كل شيء من الـ Registry
                RegistryHelper.ClearCredentials();
            }
        }

        // زر تسجيل الدخول (guna2Button1)
        private async void guna2Button1_Click(object sender, EventArgs e)
        {
            // افتراض أن لديك مربعات نص باسم txtEmail و txtPassword
            string email = tbEmail.Text.Trim();
            string password = tbPassword.Text;

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("please enter email and password", "warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            guna2Button1.Enabled = false;
            guna2Button1.Text = "logging in...";

            try
            {
                // 1. استدعاء الـ API للتحقق من البيانات
                bool isSuccess = await _authService.LoginAsync(email, password);

                if (isSuccess)
                {
                    AppSession.Email = email;
                    RemamberMe(email, password);

                    this.Hide(); // إخفاء اللوجن

                    try
                    {
                        Form nextForm = null;

                        // 1. تحديد الواجهة المطلوبة
                        if (AppSession.CurrentUserRole == "Admin")
                        {
                            nextForm = Program.ServiceProvider.GetRequiredService<frmAdminDashboard>();
                        }
                        else
                        {
                            nextForm = Program.ServiceProvider.GetRequiredService<frmMainScreen>();
                        }

                        // 2. عرض الواجهة الجديدة وانتظار إغلاقها
                        if (nextForm != null)
                        {
                            nextForm.FormClosed += (s, args) => this.Close();
                            nextForm.Show();
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Critical error while launching the dashboard: {ex.Message}\n\nStack Trace: {ex.StackTrace}",
                                        "Launch Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                        this.Show();
                        return;
                    }
                }
                else
                {
                    // ✅ هذا هو الجزء الناقص!
                    // إظهار رسالة للمستخدم في حال كان الإيميل أو الباسورد خطأ
                    MessageBox.Show("Invalid Email or Password. Please try again.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    // حركة إضافية لـ UI/UX احترافي: تفريغ حقل كلمة المرور والتركيز عليه
                    tbPassword.Text = "";
                    tbPassword.Focus();
                }
            }
            finally
            {
                guna2Button1.Enabled = true;
                guna2Button1.Text = "Login";
            }
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            var frmSignUp = Microsoft.Extensions.DependencyInjection.ServiceProviderServiceExtensions.GetRequiredService<frmSignUpScreen>(Program.ServiceProvider);

            // 2. نخفي شاشة اللوجن مؤقتاً
            this.Hide();

            // 3. نفتح شاشة التسجيل وننتظر نتيجتها
            var result = frmSignUp.ShowDialog();

            if (result == DialogResult.OK)
            {
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                this.Show();
            }
        }

        private void siticoneCloseButton1_Click_1(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void frmLoginScreen_Load(object sender, EventArgs e)
        {
            LoadRemamberMe();

        }
    }
}