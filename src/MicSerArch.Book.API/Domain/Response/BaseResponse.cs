namespace MicSerArch.Book.API.Domain.Response
{
    public class BaseResponse
    {
        public bool Status { get; set; }
        public string? Message { get; set; }
        public object? Data { get; set; }
    }
}