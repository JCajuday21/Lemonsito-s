namespace Shared.Model.DTO
{
	public class SignupDTO
	{
		public string Email { get; set; }
		public string Username { get; set; }
		public string Firstname { get; set; }
		public string Lastname { get; set; }
		public string Middlename { get; set; }
		public string? PhoneNumber { get; set; }
		public string Password { get; set; }
	}
}
