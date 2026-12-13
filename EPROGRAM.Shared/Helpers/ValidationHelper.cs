using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace EPROGRAM.Shared.Helpers
{
    public static class ValidationHelper
    {
        public static List<string> GetErrors(ModelStateDictionary modelState)
        {
            return modelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage)
                .ToList();
        }
    }
}
