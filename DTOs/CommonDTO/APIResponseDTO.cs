using System.Net;

namespace MIS_API.DTOs.APIResponseDTO
{
    public class APIResponse<T>
    {
        public APIResponse()
        {
            errorMessages = new List<string>();
        }
        public HttpStatusCode statusCode { get; set; }
        public bool isSuccess { get; set; } = true;
        public string? message { get; set; }
        public List<string> errorMessages { get; set; }
        public T? result { get; set; }
    }
}