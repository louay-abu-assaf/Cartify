namespace Online_Store.Classes
{
    public static class AppSession
    {
        public static string JwtToken { get; set; } = string.Empty;
        public static string RefreshToken { get; set; } = string.Empty;

        public static int CurrentUserId { get; set; }

        public static string Email { get; set; } 
        public static string CurrentUserRole { get; set; } = string.Empty;

        public static bool IsLoggedIn => !string.IsNullOrEmpty(JwtToken);

        public static void Logout()
        {
            JwtToken = string.Empty;
            RefreshToken = string.Empty;
            CurrentUserId = 0;
            CurrentUserRole = string.Empty;
        }
    }
}