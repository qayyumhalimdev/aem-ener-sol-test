namespace AemEnersolTest.Models.Entities
{
    public class AemApiConfig
    {
        #region Field Definition

        public string BaseUrl { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public int TimeoutSeconds { get; set; } = 30;

        #endregion
    }
}
