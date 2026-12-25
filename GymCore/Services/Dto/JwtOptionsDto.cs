namespace GymCore.Services.Dto
{
    public class JwtOptionsDto
    {
        public string Secretkey { get; set; } = string.Empty;
        public string Issuer {  get; set; } = string.Empty;
        public string Audience {  get; set; } = string.Empty;
        public int AccessTokenLifetimeMinutes { get; set; }
        public int RefreshTokenlifetimedays { get; set; }
    }
}
