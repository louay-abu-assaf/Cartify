using ContractsLayer.OnlineStore.Shared.DTOs;
using Online_Store.Interfaces;
using OnlineStore.WinForms;
using OnlineStore.WinForms.Services;
using System;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;

namespace Online_Store.Forms
{
    public partial class frmSignUpScreen : Form
    {
        private readonly IAuthApiService _authService;
        private readonly IUserApiService _userApiService;

        public frmSignUpScreen(IAuthApiService authService, IUserApiService userApiService)
        {
            InitializeComponent();
            _authService = authService;
            _userApiService = userApiService;
        }

        private void siticoneCloseButton1_Click(object sender, EventArgs e)
        {
            // نغلق الشاشة ونعود للوجن (DialogResult.Cancel يخبر اللوجن أن تظهر مجدداً)
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private async void guna2Button1_Click(object sender, EventArgs e)
        {
            // 1. التحقق الأولي
            string email = tbEmail.Text.Trim();
            string password = tbPassword.Text;
            string fullName = tbFullName.Text.Trim();

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password) || string.IsNullOrEmpty(fullName))
            {
                MessageBox.Show("Please fill in all fields.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            guna2Button1.Enabled = false;
            guna2Button1.Text = "Signing up...";

            try
            {
                // 2. محاولة إنشاء الحساب
                var registerRequest = new clsUserRegisterRequest(fullName, email, password);
                int newUserId = await _userApiService.RegisterCustomerAsync(registerRequest);

                if (newUserId > 0)
                {
                    // 3. محاولة تسجيل الدخول التلقائي لضبط الـ AppSession (مثل التوكن والـ Role)
                    bool autoLoginSuccess = await _authService.LoginAsync(email, password);

                    if (autoLoginSuccess)
                    {
                        MessageBox.Show("Account created and logged in successfully!", "Welcome", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // ✅ الحركة الاحترافية: 
                        // نضبط النتيجة OK ونغلق الشاشة. 
                        // شاشة اللوجن ستستلم هذه النتيجة وتفتح الـ MainScreen فوراً.
                        this.DialogResult = DialogResult.OK;
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Account created! Please log in manually.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.DialogResult = DialogResult.Cancel;
                        this.Close();
                    }
                }
                else
                {
                    MessageBox.Show("Failed to create account. This email might be taken.", "Sign Up Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Connection error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                guna2Button1.Enabled = true;
                guna2Button1.Text = "Sign Up";
            }
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            // العودة للوجن ببساطة
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}