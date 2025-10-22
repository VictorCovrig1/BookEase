using System.ComponentModel.DataAnnotations;

namespace BookEase.Client.Helpers
{
    public class RestrictAgeValidator : ValidationAttribute
    {
        public override bool IsValid(object? value)
            => value is DateTime && (DateTime)value <= DateTime.Now.AddYears(-18);
    }
}
