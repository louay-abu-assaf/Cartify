using Microsoft.Win32;
using System;
using System.Security.Cryptography;
using System.Text;

namespace OnlineStore.WinForms.Helpers
{
    public static class RegistryHelper
    {
        private const string RegistryPath = @"SOFTWARE\OnlineStoreApp\Login";

        // حفظ البيانات مع حالة التذكر
        public static void SaveCredentials(string email, string password, bool isRemembered)
        {
            using (RegistryKey key = Registry.CurrentUser.CreateSubKey(RegistryPath))
            {
                key.SetValue("Email", email);

                // تخزين حالة CheckBox كـ String ("True" أو "False")
                key.SetValue("IsRemembered", isRemembered.ToString());

                // تشفير الباسوورد
                byte[] plainBytes = Encoding.UTF8.GetBytes(password);
                byte[] encryptedBytes = ProtectedData.Protect(plainBytes, null, DataProtectionScope.CurrentUser);
                string encryptedPassword = Convert.ToBase64String(encryptedBytes);

                key.SetValue("Password", encryptedPassword);
            }
        }

        // مسح البيانات تماماً
        public static void ClearCredentials()
        {
            using (RegistryKey key = Registry.CurrentUser.OpenSubKey(@"SOFTWARE\OnlineStoreApp", true))
            {
                if (key != null)
                {
                    key.DeleteSubKeyTree("Login", false);
                }
            }
        }

        // جلب البيانات مع حالة التذكر
        public static (string Email, string Password, bool IsRemembered) GetCredentials()
        {
            using (RegistryKey key = Registry.CurrentUser.OpenSubKey(RegistryPath))
            {
                if (key != null)
                {
                    string email = key.GetValue("Email")?.ToString() ?? "";
                    string encryptedPassword = key.GetValue("Password")?.ToString() ?? "";

                    // قراءة حالة CheckBox، وإذا لم تكن موجودة نعتبرها false
                    bool isRemembered = false;
                    string isRememberedStr = key.GetValue("IsRemembered")?.ToString();
                    if (!string.IsNullOrEmpty(isRememberedStr))
                    {
                        bool.TryParse(isRememberedStr, out isRemembered);
                    }

                    if (!string.IsNullOrEmpty(encryptedPassword))
                    {
                        try
                        {
                            byte[] encryptedBytes = Convert.FromBase64String(encryptedPassword);
                            byte[] plainBytes = ProtectedData.Unprotect(encryptedBytes, null, DataProtectionScope.CurrentUser);
                            string password = Encoding.UTF8.GetString(plainBytes);

                            return (email, password, isRemembered);
                        }
                        catch
                        {
                            return ("", "", false);
                        }
                    }
                }
            }
            return ("", "", false);
        }
    }
}