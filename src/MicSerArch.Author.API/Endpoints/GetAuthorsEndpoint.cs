using FastEndpoints;
using MicSerArch.Author.API.Domain.Response;

namespace MicSerArch.Author.API.Endpoints
{
    public class GetAuthorsEndpoint : EndpointWithoutRequest<BaseResponse>
    {
        public override void Configure()
        {
            Get("/api/author/get-all");
            AllowAnonymous();
        }

        public override async Task<BaseResponse> ExecuteAsync(CancellationToken ct)
        {
            return new BaseResponse
            {
                Success = true,
                Message = "Authors fetched successfully"
            };
        }
    }
}