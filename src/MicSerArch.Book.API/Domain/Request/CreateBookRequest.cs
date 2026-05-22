namespace MicSerArch.Book.API.Domain.Request
{
    public class CreateBookRequest
    {
        public string Name { get; set; } = string.Empty;
        public DateTime PublishedDate { get; set; }
        public int AuthorId { get; set; }
    }
}