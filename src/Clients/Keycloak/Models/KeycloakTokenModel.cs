namespace WalletPlatform.Clients.Keycloak.Models
{
    public class KeycloakTokenModel
    {
        public string AccessToken { get; set; } = "";
        public string? RefreshToken { get; set; }
        public int ExpiresIn { get; set; }
    }
}
