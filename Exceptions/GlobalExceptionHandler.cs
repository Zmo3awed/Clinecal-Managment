using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.WebUtilities;

namespace Clinecal_Managment.Exceptions
{
    public class GlobalExceptionHandler : IExceptionHandler
    {
        // Make Asp.Net Know Where is the place that can handling the exceptions
        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            // prebare the response Message 
            IResult result;
            if (exception is AppException ex)
            {
                result = Results.Problem
                    (
                    statusCode: ex.StatusCode,
                    detail: ex.Message,
                    instance: httpContext.Request.Path,
                    title: ReasonPhrases.GetReasonPhrase(ex.StatusCode)
                    );
            }
            else
            {
                result = Results.Problem
                    (
                    statusCode : StatusCodes.Status500InternalServerError,
                    detail: "Some Thing Went Wrong",
                    instance: httpContext.Request.Path,
                    title: ReasonPhrases.GetReasonPhrase(500)

                    );
            }
            // Write the Responce Code use ExecuteAsync(httpContext)
            /* 1] Helping you to write the responce code (for header --> Http Code) 
             * 2] Set Responce Type Because It Dose not make auto (Deafult [app/json] For Her)
             * 3] Serlization From Problim object to Json 
             * 4] Write the json to http responce 
             */
            await result.ExecuteAsync(httpContext);
            return true;
        }
    }
}
