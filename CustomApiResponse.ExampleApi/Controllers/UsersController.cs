using CustomApiResponse.AspNetCore.Extensions;
using CustomApiResponse.Enums;
using CustomApiResponse.Helpers;
using CustomApiResponse.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Drawing;
namespace CustomApiResponse.ExampleApi.Controllers
{
    [ApiController]
    [Route("api/users")]
    public class UsersController : ControllerBase
    {
        [HttpGet("{id}")]
        public IActionResult GetUser(int id)
        {
            if (id <= 0)
            {
                return this.ToActionResult(
                    ResponseFactory.Build<object>(
                        HttpStatus.BadRequest,
                        "Invalid user id"
                    )
                );
            }

            var user = new
            {
                Id = id,
                Name = "Raihan",
                Email = "raihan@example.com"
            };
            var meta = new ApiResponseMetadata
            {
                TotalRecords = 110,
                PageNumber = 1,
                PageSize = 10
            };
            var problem = new ProblemDetailsModel
            {
                Title = "Validation Failed",
                Status = 422,
                Detail = "One or more validation errors occurred",
                Errors = new
                {
                    Email = "Email is required",
                    Password = "Password must be at least 8 characters"
                }
            };
            //return this.ToActionResult(
            //    ResponseFactory.Build(
            //        HttpStatus.OK,
            //        "User retrieved successfully",
            //        user
            //    )
            //);
            //return this.ToActionResult(
            //    ResponseFactory.Build(
            //        HttpStatus.OK,
            //        "User retrieved successfully",
            //        user,
            //        meta
            //    )
            //);
            //return this.ToActionResult(
            //    ResponseFactory.Build(
            //        HttpStatus.OK,
            //        "User retrieved successfully",
            //        user, null,
            //        problem
            //    )
            //);
            return this.ToActionResult(
                ResponseFactory.Build(
                    HttpStatus.OK,
                    "User retrieved successfully",
                    user,
                    meta, problem
                )
            );
        }
    }
}
