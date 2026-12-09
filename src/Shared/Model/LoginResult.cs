namespace Shared.Model
{
	public class LoginResult 
	{
		public int? UserID { get; set; }
		public string? LastName { get; set; }
		public string? FirstName { get; set; }
		public string? MiddleName { get; set; }
		public string? UserName { get; set; }
		public string? Email { get; set; }
		public string? Token { get; set; }
		public string? RefreshToken { get; set; }
		public string? Message { get; set; }
		public bool? IsSuccess { get; set; }
	}
}
