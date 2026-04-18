using SQLite;

namespace MauiAppCounter.Models
{
    public sealed class CounterEvent
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        /// <summary>
        /// +1 for plus clicks, -1 for minus clicks.
        /// </summary>
        public int Delta { get; set; }

        public DateTimeOffset ClickedAt { get; set; }
    }
}
