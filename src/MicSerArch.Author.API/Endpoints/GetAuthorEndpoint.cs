using FastEndpoints;
using MicSerArch.Author.API.Domain.Request;
using MicSerArch.Author.API.Domain.Response;

namespace MicSerArch.Author.API.Endpoints
{
    public class GetAuthorEndpoint : Endpoint<GetAuthorRequest, BaseResponse>
    {
        public override void Configure()
        {
            Get("/api/author/get/{AuthorId}");
            AllowAnonymous();
        }

        public override async Task HandleAsync(GetAuthorRequest req, CancellationToken ct)
        {
            var response = new BaseResponse
            {
                Success = true,
                Message = $"Author with ID {req.AuthorId} fetched successfully"
            };

            await SendAsync(response, cancellation: ct);
        }
    }
}