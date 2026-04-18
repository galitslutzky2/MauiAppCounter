using MauiAppCounter.Models;
using SQLite;

namespace MauiAppCounter.Services
{
    public sealed class DatabaseService
    {
        private const int CounterRowId = 1;
        private readonly string _dbPath;
        private SQLiteAsyncConnection? _db;

        public DatabaseService()
        {
            _dbPath = Path.Combine(FileSystem.AppDataDirectory, "app.db3");
        }

        private async Task<SQLiteAsyncConnection> GetDbAsync()
        {
            if (_db is not null)
                return _db;

            _db = new SQLiteAsyncConnection(_dbPath, SQLiteOpenFlags.ReadWrite | SQLiteOpenFlags.Create | SQLiteOpenFlags.SharedCache);
            await _db.CreateTableAsync<CounterItem>();
            await _db.CreateTableAsync<CounterEvent>();
            return _db;
        }

        public async Task<int> GetCountAsync()
        {
            var db = await GetDbAsync();
            var row = await db.Table<CounterItem>().Where(x => x.Id == CounterRowId).FirstOrDefaultAsync();
            if (row is not null)
                return row.Count;

            // If we only have events (or a partial DB), derive count from the event log.
            var deltas = await db.ExecuteScalarAsync<int>("SELECT IFNULL(SUM(Delta), 0) FROM CounterEvent;");
            return Math.Max(0, deltas);
        }

        public async Task RecordClickAsync(int delta)
        {
            if (delta == 0)
                return;

            var db = await GetDbAsync();

            var current = await GetCountAsync();
            var next = current + delta;
            if (next < 0)
                next = 0;

            await db.InsertAsync(new CounterEvent
            {
                Delta = delta,
                ClickedAt = DateTimeOffset.UtcNow
            });

            await db.InsertOrReplaceAsync(new CounterItem
            {
                Id = CounterRowId,
                Count = next,
                UpdatedAt = DateTimeOffset.UtcNow
            });
        }

        public async Task<IReadOnlyList<CounterEvent>> GetClickEventsDescendingAsync()
        {
            var db = await GetDbAsync();
            return await db.Table<CounterEvent>()
                .OrderByDescending(x => x.Id)
                .ToListAsync();
        }

        public async Task ResetCounterAndHistoryAsync()
        {
            var db = await GetDbAsync();

            await db.DeleteAllAsync<CounterEvent>();
            await db.InsertOrReplaceAsync(new CounterItem
            {
                Id = CounterRowId,
                Count = 0,
                UpdatedAt = DateTimeOffset.UtcNow
            });
        }
    }
}
