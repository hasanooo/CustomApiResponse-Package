# CustomApiResponse

CustomApiResponse is a lightweight .NET class library that helps you return **consistent, predictable API responses** across your applications.

It focuses on **response structure**, not framework magic — so you stay in control.

---

##  Features

- Standard API response format
- Strongly typed generic responses
- Centralized status handling
- Optional metadata support (pagination, correlation id, etc.)
- Standardized error details (ProblemDetails-like)
- No ASP.NET Core dependency (framework-agnostic)

---

##  Installation

```bash
dotnet add package CustomApiResponse

## example:

using Microsoft.AspNetCore.Mvc;
using CustomApiResponse.Enums;
using CustomApiResponse.Helpers;

[ApiController]
[Route("api/users")]
public class UsersController : ControllerBase
{
    [HttpGet("{id}")]
    public IActionResult GetUser(int id)
    {
        if (id <= 0)
        {
            var response = ResponseFactory.Build<object>(
                HttpStatus.BadRequest,
                "Invalid user id"
            );

            return StatusCode(response.StatusCode, response);
        }

        var user = new { Id = id, Name = "Raihan" };

        var successResponse = ResponseFactory.Build(
            HttpStatus.OK,
            "User retrieved successfully",
            user
        );

        return StatusCode(successResponse.StatusCode, successResponse);
    }
}
