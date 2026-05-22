using FastEndpoints;
using MicSerArch.Book.API.Domain.Request;
using MicSerArch.Book.API.Domain.Response;

namespace MicSerArch.Book.API.Endpoints
{
    public class DeleteBookEndpoint : Endpoint<DeleteBookRequest, BaseResponse>
    {
        public override void Configure()
        {
            Delete("/api/book/delete/{id}");
            AllowAnonymous();
        }

        public override async Task HandleAsync(DeleteBookRequest req, CancellationToken ct)
        {
            var response = new BaseResponse
            {
                Status = true,
                Message = "Book deleted successfully",
                Data = req
            };

            await SendAsync(response, cancellation: ct);
        }
    }
}