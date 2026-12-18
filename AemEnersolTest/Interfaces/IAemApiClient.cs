using AemEnersolTest.Models.Dtos;

namespace AemEnersolTest.Interfaces
{
    public interface IAemApiClient
    {
        Task<string> Login();
        Task<string> GetPlatformWell(string token, PlatformWellSource source);
    }
}
