using EPROGRAM.Shared.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EPROGRAM.Shared.Helpers
{
    public static class ExceptionHelper
    {
        public static FailureResponse ToFailureResponse(Exception ex, string? friendlyMessage = null, bool includeDetails = false)
        {
            var errors = new List<string>();

            if (includeDetails)
            {
                errors.Add(ex.Message);
                if (ex.InnerException != null)
                {
                    errors.Add(ex.InnerException.Message);
                }
            }

            return Response.Fail(
                friendlyMessage ?? "An unexpected error occurred.",
                errors.Count > 0 ? errors : null
            );
        }
    }
}
