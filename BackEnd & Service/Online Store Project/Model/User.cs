namespace Online_Store_Project.Model
{
    public sealed class User
    {
        public int UserID { get; init; }
        public string FullName { get; init; } = string.Empty;
        public string Email { get; init; } = string.Empty;
        public string PasswordHash { get; init; } = string.Empty;
        public string Role { get; init; } = "User";
        public DateTime CreatedDate { get; init; }
    }
}
