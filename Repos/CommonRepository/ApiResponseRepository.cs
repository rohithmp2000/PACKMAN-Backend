using Microsoft.AspNetCore.Mvc;
using MIS_API.DTOs.APIResponseDTO;
using System.Net;

namespace MIS_API.Repos.CommonRepository
{
    public static class ApiResponseRepository
    {
        public static ActionResult CreateResponse<T>(T? data, HttpStatusCode successCode = HttpStatusCode.OK, string? errorMessage = "Not Found", string? successMessage = null)
        {
            if (data == null)
            {
                return new NotFoundObjectResult(new APIResponse<T>
                {
                    statusCode =successCode,
                    isSuccess = false,
                    result = default,
                    errorMessages = new List<string> { errorMessage ?? "Data not found" }
                });
            }

            return new OkObjectResult(new APIResponse<T>
            {
                statusCode = successCode,
                isSuccess = true,
                message = successMessage,
                result = data
            });
        }
    }
}