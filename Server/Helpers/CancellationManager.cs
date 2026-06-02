namespace Server.Helpers;

public class CancellationManager : IDisposable
{
    private readonly Dictionary<string, CancellationTokenSource> _sources = new();
    private readonly SemaphoreSlim _semaphore = new(1, 1);
    private bool _disposed;

    /// <summary>
    /// Får en ny token till en nyckel och ersätter alla föregående token-källor för den nömnda nyckeln.
    /// </summary>
    public async Task<CancellationToken> GetTokenAsync(string key)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(key);

        await _semaphore.WaitAsync();
        try
        {
            ThrowIfDisposed();

            if (_sources.Remove(key, out var existingSource))
            {
                existingSource.Cancel();
                existingSource.Dispose();
            }

            var source = new CancellationTokenSource();
            _sources[key] = source;
            return source.Token;
        }
        finally
        {
            _semaphore.Release();
        }
    }

    /// <summary>
    /// Avbryter och slänger token-källan för en nyckel om den existerar
    /// </summary>
    public async Task CancelAsync(string key)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(key);

        await _semaphore.WaitAsync();
        try
        {
            if (_disposed)
                return;

            if (_sources.Remove(key, out var source))
            {
                source.Cancel();
                source.Dispose();
            }
        }
        finally
        {
            _semaphore.Release();
        }
    }

    public void Dispose()
    {
        if (_disposed)
            return;

        _semaphore.Wait();
        try
        {
            if (_disposed)
                return;

            foreach (var source in _sources.Values)
            {
                source.Cancel();
                source.Dispose();
            }

            _sources.Clear();
            _disposed = true;
        }
        finally
        {
            _semaphore.Release();
            _semaphore.Dispose();
        }
    }

    private void ThrowIfDisposed()
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
    }
}

