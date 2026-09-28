using Microsoft.AspNetCore.Mvc;

namespace ProjectMusicLibraryController.Controllers.Base;

[ApiController]
[Route("/api/[controller]")]
public abstract class ApiControllerBase : ControllerBase
{
    protected ObjectResult NotFoundProblem(string detail)
    {
        return NotFound(new ProblemDetails
        {
            Title =  "Resource Not Found",
            Detail = detail,
            Status = StatusCodes.Status404NotFound
        });
    }

    protected ObjectResult ConflictProblem(string detail)
    {
        return Conflict(new ProblemDetails
        {
            Title =  "Conflict Problem",
            Detail = detail,
            Status = StatusCodes.Status409Conflict
        });
    }

    protected ObjectResult UnauthorizedProblem(string detail)
    {
        return Unauthorized(new ProblemDetails
        {
            Title = "Unauthorized Problem",
            Detail = detail,
            Status = StatusCodes.Status401Unauthorized
        });
    }

    protected ObjectResult BadRequestProblem(string detail)
    {
        return BadRequest(new ProblemDetails
        {
            Title = "Bad Request",
            Detail = detail,
            Status = StatusCodes.Status400BadRequest
        });
    }
}