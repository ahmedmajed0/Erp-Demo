using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common.Validation
{
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = false)]
    public class EnumRequiredAttribute : ValidationAttribute
    {
        private readonly Type _enumType;

        public EnumRequiredAttribute(Type enumType)
        {
            if (!enumType.IsEnum)
                throw new ArgumentException("Type must be an enum");

            _enumType = enumType;
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            // لو Nullable enum ومش مطلوب
            if (value == null)
                return ValidationResult.Success;

            if (!Enum.IsDefined(_enumType, value))
                return new ValidationResult(ErrorMessage);

            return ValidationResult.Success;
        }
    }
}
