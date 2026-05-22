using FastEndpoints;
using MicSerArch.Author.API.Domain.Request;
using MicSerArch.Author.API.Domain.Response;

namespace MicSerArch.Author.API.Endpoints
{
    public class DeleteAuthorEndpoint : Endpoint<DeleteAuthorRequest, BaseResponse>
    {
        public override void Configure()
        {
            Delete("/api/author/delete/{AuthorId}");
            AllowAnonymous();
        }

        public override async Task HandleAsync(DeleteAuthorRequest req, CancellationToken ct)
        {
            var response = new BaseResponse
            {
                Success = true,
                Message = $"Author with ID {req.AuthorId} deleted successfully"
            };

            await SendAsync(response, cancellation: ct);
        }
    }
}