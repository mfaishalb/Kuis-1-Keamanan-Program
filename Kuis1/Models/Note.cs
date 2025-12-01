using System;

namespace Kuis1.Models
{
	public class Note
	{
		public int Id { get; set; }
		public int UserId { get; set; }

		public string Title { get; set; } = string.Empty;
		public string Category { get; set; } = string.Empty;

		// encrypted fields
		public string CiphertextBase64 { get; set; } = string.Empty;
		public string NonceBase64 { get; set; } = string.Empty;
		public string TagBase64 { get; set; } = string.Empty;

		public DateTime CreatedAt { get; set; }
		public DateTime UpdatedAt { get; set; }
	}
}