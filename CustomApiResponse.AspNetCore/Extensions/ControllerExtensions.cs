using CustomApiResponse.Models;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomApiResponse.AspNetCore.Extensions
{
    public static class ControllerExtensions
    {
        public static IActionResult ToActionResult<T>(
            this ControllerBase controller,
            ApiResponse<T> response)
        {
            return controller.StatusCode(response.StatusCode, response);
        }
    }
}
