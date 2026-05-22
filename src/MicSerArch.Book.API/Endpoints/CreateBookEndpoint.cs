using FastEndpoints;
using MicSerArch.Book.API.Domain.Request;
using MicSerArch.Book.API.Domain.Response;

namespace MicSerArch.Book.API.Endpoints
{
    public class CreateBookEndpoint : Endpoint<CreateBookRequest, BaseResponse>
    {
        public override void Configure()
        {
            Post("/api/book/create");
            AllowAnonymous();
        }

        public override async Task HandleAsync(CreateBookRequest req, CancellationToken ct)
        {
            var response = new BaseResponse
            {
                Status = true,
                Message = "Book created successfully",
                Data = req
            };

            await SendAsync(response, cancellation: ct);
        }
    }
}