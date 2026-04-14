namespace Domain.Models
{
    public class UserSession
    {
        public Guid Id { get; set; }

        public Guid UserId { get; set; }

        public string RefreshTokenHash { get; set; }

        public string? IpAddress { get; set; }

        public string? UserAgent { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime ExpiresAt { get; set; }

        public bool IsRevoked { get; set; }

        public string? ReplacedByToken { get; set; }
    }
}
