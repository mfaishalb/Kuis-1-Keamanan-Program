using System.ComponentModel.DataAnnotations;

namespace Kuis1.ViewModels
{
	public class NoteViewModel
	{
		public int Id { get; set; }

		[Required]
		[StringLength(100)]
		public string Title { get; set; } = string.Empty;

		[StringLength(50)]
		public string Category { get; set; } = string.Empty;

		[Required]
		public string Content { get; set; } = string.Empty;
	}
}