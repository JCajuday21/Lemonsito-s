namespace Shared.Model
{
    public class UserInfo
    {
        public string? UserID { get; set; }
        public string? LastName { get; set; }
        public string? FirstName { get; set; }
        public string? MiddleName { get; set; }
        public string? RoleID { get; set; }
        public string? UserLevel { get; set; }
        public bool? IsActive { get; set; }
        public DateTime? RecDateCreated { get; set; }
        public DateTime? LastLoginDate { get; set; }
        public int? CountChangePassword { get; set; } = 0;
        public bool? IsResetPassword { get; set; } = false;
    }
}
