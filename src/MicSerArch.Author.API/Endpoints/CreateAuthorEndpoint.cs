using FastEndpoints;
using MicSerArch.Author.API.Domain.Request;
using MicSerArch.Author.API.Domain.Response;

namespace MicSerArch.Author.API.Endpoints
{
    public class CreateAuthorEndpoint : Endpoint<CreateAuthorRequest, BaseResponse>
    {
        public override void Configure()
        {
            Post("/api/author/create");
            AllowAnonymous();
        }

        public override async Task HandleAsync(CreateAuthorRequest req, CancellationToken ct)
        {
            var response = new BaseResponse
            {
                Success = true,
                Message = $"Author '{req.Name}' created successfully"
            };

            await SendAsync(response, cancellation: ct);
        }
    }
}