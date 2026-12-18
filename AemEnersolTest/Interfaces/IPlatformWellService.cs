using AemEnersolTest.Models.Dtos;

namespace AemEnersolTest.Interfaces
{
    public interface IPlatformWellService
    {
        Task<DTOSyncResult> SyncPlatformWell(PlatformWellSource source);
        Task<DTOSyncResult> UpsertPlatformWell(PlatformWellSource source, List<DTOPlatform> platforms);
        Task<IEnumerable<DTOPlatformList>> GetPlatformWellList();
    }
}
