using Microsoft.Extensions.Caching.Memory;

namespace eTeren.Services.Reference;

/// <summary>
/// Keeps pages of reference data in memory, because every form reads them and they rarely change. All reference tables
/// share one version number that is part of every key: a change in any table makes all cached pages unreachable, so a
/// renamed country also disappears from the cached cities. A page read before a change is stored under the old version
/// and is never returned afterwards.
/// </summary>
public sealed class ReferenceCache(IMemoryCache cache)
{
    /// <summary>Limit for the whole memory cache; every page counts as one entry.</summary>
    public const int MaxEntries = 1000;

    private static readonly TimeSpan Lifetime = TimeSpan.FromMinutes(10);

    private int _version;

    public async Task<TPage> GetOrLoadAsync<TPage>(Type table, object search, Func<Task<TPage>> loadAsync)
        where TPage : class
    {
        var key = (Version: Volatile.Read(ref _version), Table: table, Search: search);
        if (cache.TryGetValue(key, out TPage? cached) && cached is not null)
        {
            return cached;
        }

        var page = await loadAsync();
        cache.Set(key, page, new MemoryCacheEntryOptions { AbsoluteExpirationRelativeToNow = Lifetime, Size = 1 });
        return page;
    }

    public void Invalidate() => Interlocked.Increment(ref _version);
}
