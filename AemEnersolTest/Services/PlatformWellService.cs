using AemEnersolTest.Interfaces;
using AemEnersolTest.Models.Contexts;
using AemEnersolTest.Models.Dtos;
using AemEnersolTest.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Storage;

namespace AemEnersolTest.Services
{
    public class PlatformWellService : IPlatformWellService
    {
        private readonly AppDbContext _appDbContext;
        private readonly IAemApiClient _aemApiClient;
        private readonly IPlatformWellParser _platformWellParser;
        private readonly ILogger<PlatformWellService> _logger;

        public PlatformWellService(
            AppDbContext appDbContext,
            IAemApiClient aemApiClient,
            IPlatformWellParser platformWellParser,
            ILogger<PlatformWellService> logger
            )
        {
            _appDbContext = appDbContext ?? throw new ArgumentNullException(nameof(appDbContext));
            _aemApiClient = aemApiClient ?? throw new ArgumentNullException(nameof(aemApiClient));
            _platformWellParser = platformWellParser ?? throw new ArgumentNullException(nameof(platformWellParser));
            _logger = logger;
        }

        public virtual async Task<DTOSyncResult> SyncPlatformWell(PlatformWellSource source)
        {
            string token = await _aemApiClient.Login();
            string json = await _aemApiClient.GetPlatformWell(token, source);
            List<DTOPlatform> platforms = _platformWellParser.Parse(json);

            _logger.LogInformation("{Source}: received {Platforms} platforms and {Wells} wells.", source, platforms.Count, platforms.Sum(p => p.Wells.Count));

            DTOSyncResult result = await UpsertPlatformWell(source, platforms);

            _logger.LogInformation(
                "{Source}: platforms inserted {PI}, updated {PU}, unchanged {PN}, skipped {PS}; wells inserted {WI}, updated {WU}, unchanged {WN}, skipped {WS}.",
                source,
                result.Platforms.Inserted, result.Platforms.Updated, result.Platforms.Unchanged, result.Platforms.Skipped,
                result.Wells.Inserted, result.Wells.Updated, result.Wells.Unchanged, result.Wells.Skipped);

            return result;
        }

        public virtual async Task<DTOSyncResult> UpsertPlatformWell(PlatformWellSource source, List<DTOPlatform> data)
        {
            await using IDbContextTransaction? transaction = _appDbContext.Database.IsRelational()
                ? await _appDbContext.Database.BeginTransactionAsync()
                : null;

            Dictionary<int, Platform> curPlatforms = await _appDbContext.Platforms.ToDictionaryAsync(p => p.Id);
            Dictionary<int, Well> curWells = await _appDbContext.Wells.ToDictionaryAsync(w => w.Id);

            HashSet<int> platformIds = new HashSet<int>();
            HashSet<int> wellIds = new HashSet<int>();
            int skippedPlatforms = 0;
            int skippedWells = 0;

            foreach (DTOPlatform item in data)
            {
                if (item.Id == null)
                {
                    _logger.LogWarning("Skipping platform {UniqueName}: it has no id.", item.UniqueName ?? "(no name)");
                    skippedPlatforms++;
                    continue;
                }

                int id = item.Id.Value;

                if (!curPlatforms.TryGetValue(id, out Platform? platform))
                {
                    platform = new Platform() { Id = id };
                    await _appDbContext.Platforms.AddAsync(platform);
                    curPlatforms[id] = platform;
                }

                MapPlatform(item, platform);
                platformIds.Add(id);
            }

            foreach (DTOPlatform item in data)
            {
                foreach (DTOWell wellItem in item.Wells)
                {
                    if (wellItem.Id == null)
                    {
                        _logger.LogWarning("Skipping well {UniqueName}: it has no id.", wellItem.UniqueName ?? "(no name)");
                        skippedWells++;
                        continue;
                    }

                    int id = wellItem.Id.Value;

                    int? platformId = wellItem.PlatformId ?? item.Id;

                    if (platformId == null || !curPlatforms.ContainsKey(platformId.Value))
                    {
                        _logger.LogWarning("Skipping well {WellId}: platform {PlatformId} is not known.", id, platformId?.ToString() ?? "(none)");
                        skippedWells++;
                        continue;
                    }

                    if (!curWells.TryGetValue(id, out Well? well))
                    {
                        well = new Well() { Id = id };
                        await _appDbContext.Wells.AddAsync(well);
                        curWells[id] = well;
                    }

                    well.PlatformId = platformId.Value;
                    MapWell(wellItem, well);
                    wellIds.Add(id);
                }
            }

            _appDbContext.ChangeTracker.DetectChanges();

            DTOSyncResult result = new DTOSyncResult()
            {
                Source = source,
                Platforms = GetSyncCount<Platform>(platformIds.Count, skippedPlatforms),
                Wells = GetSyncCount<Well>(wellIds.Count, skippedWells)
            };

            await _appDbContext.SaveChangesAsync();

            if (transaction != null)
            {
                await transaction.CommitAsync();
            }

            return result;
        }

        public async Task<IEnumerable<DTOPlatformList>> GetPlatformWellList()
        {
            List<DTOPlatformList> result = await _appDbContext.Platforms
                .AsNoTracking()
                .OrderBy(p => p.Id)
                .Select(p => new DTOPlatformList()
                {
                    Id = p.Id,
                    UniqueName = p.UniqueName,
                    Latitude = p.Latitude,
                    Longitude = p.Longitude,
                    CreatedAt = p.CreatedAt,
                    UpdatedAt = p.UpdatedAt,
                    Wells = p.Wells
                        .OrderBy(w => w.Id)
                        .Select(w => new DTOWellList()
                        {
                            Id = w.Id,
                            PlatformId = w.PlatformId,
                            UniqueName = w.UniqueName,
                            Latitude = w.Latitude,
                            Longitude = w.Longitude,
                            CreatedAt = w.CreatedAt,
                            UpdatedAt = w.UpdatedAt
                        }).ToList()
                }).ToListAsync();

            return result;
        }

        private static void MapPlatform(DTOPlatform data, Platform platform)
        {
            if (data.UniqueName != null) platform.UniqueName = data.UniqueName;
            if (data.Latitude != null) platform.Latitude = data.Latitude;
            if (data.Longitude != null) platform.Longitude = data.Longitude;
            if (data.CreatedAt != null) platform.CreatedAt = data.CreatedAt;
            if (data.UpdatedAt != null) platform.UpdatedAt = data.UpdatedAt;
        }

        private static void MapWell(DTOWell data, Well well)
        {
            if (data.UniqueName != null) well.UniqueName = data.UniqueName;
            if (data.Latitude != null) well.Latitude = data.Latitude;
            if (data.Longitude != null) well.Longitude = data.Longitude;
            if (data.CreatedAt != null) well.CreatedAt = data.CreatedAt;
            if (data.UpdatedAt != null) well.UpdatedAt = data.UpdatedAt;
        }

        private DTOSyncCount GetSyncCount<TEntity>(int receivedTotal, int skipped) where TEntity : class
        {
            List<EntityEntry<TEntity>> entries = _appDbContext.ChangeTracker.Entries<TEntity>().ToList();

            int inserted = entries.Count(e => e.State == EntityState.Added);
            int updated = entries.Count(e => e.State == EntityState.Modified);

            return new DTOSyncCount()
            {
                Inserted = inserted,
                Updated = updated,
                Unchanged = receivedTotal - inserted - updated,
                Skipped = skipped
            };
        }
    }
}
