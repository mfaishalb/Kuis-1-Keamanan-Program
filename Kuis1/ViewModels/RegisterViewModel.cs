using System.ComponentModel.DataAnnotations;

namespace Kuis1.ViewModels
{
	public class RegisterViewModel
	{
		[Required]
		[StringLength(50, MinimumLength = 3)]
		public string Username { get; set; } = string.Empty;

		[Required]
		[MinLength(8)]
		[RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).+$",
			ErrorMessage = "Password must contain upper, lower, and digit.")]
		public string Password { get; set; } = string.Empty;
	}
}