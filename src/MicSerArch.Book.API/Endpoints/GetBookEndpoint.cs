using FastEndpoints;
using MicSerArch.Book.API.Domain.Request;
using MicSerArch.Book.API.Domain.Response;

namespace MicSerArch.Book.API.Endpoints
{
    public class GetBookEndpoint : Endpoint<GetBookRequest, BaseResponse>
    {
        public override void Configure()
        {
            Get("/api/book/get/{id}");
            AllowAnonymous();
        }

        public override async Task HandleAsync(GetBookRequest req, CancellationToken ct)
        {
            var response = new BaseResponse
            {
                Status = true,
                Message = "Book retrieved successfully",
                Data = req
            };

            await SendAsync(response, cancellation: ct);
        }
    }
}