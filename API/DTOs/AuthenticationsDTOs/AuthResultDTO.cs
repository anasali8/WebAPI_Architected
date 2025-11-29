namespace Lab1.API.DTOs.AuthenticationsDTOs
{
    public class AuthResultDTO
    {
        public string Token { get; set; }
        public DateTime ExpiresAt { get; set; }
    }
}
