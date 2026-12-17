using System.ComponentModel.DataAnnotations;

namespace BUS.Validation
{
    /// <summary>
    /// Kiểm tra tính hợp lệ của Entity dựa trên DataAnnotations và các điều kiện đầu vào
    /// </summary>
    public static class EntityValidator
    {
        public static void Validate(object entity)
        {
            ArgumentNullException.ThrowIfNull(entity);

            var context = new ValidationContext(entity);
            var results = new List<ValidationResult>();

            if (!Validator.TryValidateObject(entity, context, results, validateAllProperties: true))
            {
                var messages = results
                    .Select(r => r.ErrorMessage)
                    .Where(m => !string.IsNullOrWhiteSpace(m));
                throw new ValidationException(string.Join(Environment.NewLine, messages));
            }
        }

        public static string RequireNonEmpty(string? value, string fieldName)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException($"{fieldName} không được để trống.", fieldName);

            return value.Trim();
        }
    }
}
