namespace Shared.Model
{
    public class UserToken
    {
        public string UserId { get; set; } = default!;
        public string LoginProvider { get; set; } = default!;
        public string Name { get; set; } = default!;
        public string? Value { get; set; }
        public DateTime ExpiresAt { get; set; }
    }
}
