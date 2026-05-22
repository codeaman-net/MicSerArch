namespace MicSerArch.Author.API.Domain.Request
{
    public class CreateAuthorRequest
    {
        public string Name { get; set; } = string.Empty;
        public string Surname { get; set; } = string.Empty;
        public string? ProfilePicture { get; set; }
    }
}