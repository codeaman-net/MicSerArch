using FastEndpoints;
using MicSerArch.Book.API.Domain.Response;

namespace MicSerArch.Book.API.Endpoints
{
    public class GetBooksEndpoint : EndpointWithoutRequest<BaseResponse>
    {
        public override void Configure()
        {
            Get("/api/book/get-all");
            AllowAnonymous();
        }

        public override async Task<BaseResponse> ExecuteAsync(CancellationToken ct)
        {
            var response = new BaseResponse
            {
                Status = true,
                Message = "Books retrieved successfully",
                Data = new[]
                {
                    new { Id = 1, Name = "Book 1", PublishedDate = DateTime.Now.AddYears(-1) },
                    new { Id = 2, Name = "Book 2", PublishedDate = DateTime.Now.AddYears(-2) }
                }
            };

            return await Task.FromResult(response);
        }
    }
}