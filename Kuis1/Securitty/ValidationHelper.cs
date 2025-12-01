using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Kuis1.Security
{
	public static class ValidationHelper
	{
		public static List<string> Validate(object model)
		{
			var ctx = new ValidationContext(model);
			var results = new List<ValidationResult>();
			var errors = new List<string>();

			bool isValid = Validator.TryValidateObject(
				model, ctx, results, validateAllProperties: true);

			if (!isValid)
			{
				foreach (var r in results)
				{
					errors.Add(r.ErrorMessage ?? "Invalid value");
				}
			}

			return errors;
		}
	}
}