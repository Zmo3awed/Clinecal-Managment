using FluentValidation.Results;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace Clinecal_Managment.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]







    public class BaseAPIController : ControllerBase
    {
    
        [NonAction]
        protected ModelStateDictionary GetModelState(ValidationResult result)
        {
            var modelState = new ModelStateDictionary();

            foreach( var error in result.Errors) 
            {
                modelState.AddModelError(error.PropertyName, error.ErrorMessage);
            }
          
            return modelState;
        }

    }
}
