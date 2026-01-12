// ValidationDtoHelper.cs

using System.ComponentModel.DataAnnotations;

namespace Mams.Core.Helpers;

public static class ValidationDtoHelper
{

    // Validation helper
    public static bool ValidateDto<T>(T dto, out List<ValidationResult> results)
    {
        var context = new ValidationContext(dto!);
        results = [];
        return Validator.TryValidateObject(dto!, context, results, true);
    }
}