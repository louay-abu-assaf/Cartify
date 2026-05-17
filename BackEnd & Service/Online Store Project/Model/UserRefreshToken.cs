namespace Online_Store_Project.Model
{
    public sealed class UserRefreshToken
    {
        public int RefreshTokenID { get; init; }
        public int UserID { get; init; }
        public string FullName { get; init; } = string.Empty;
        public string Email { get; init; } = string.Empty;
        public string Role { get; init; } = string.Empty;
        public string Token { get; init; } = string.Empty;
        public DateTime Expires { get; init; }
        public DateTime Created { get; init; }
        public DateTime? Revoked { get; init; }
        public bool IsActive { get; init; }
    }
}
