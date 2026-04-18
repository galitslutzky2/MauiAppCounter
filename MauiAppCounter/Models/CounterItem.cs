using SQLite;

namespace MauiAppCounter.Models
{
    public class CounterItem
    {
        [PrimaryKey]
        public int Id { get; set; }

        public int Count { get; set; }

        public DateTimeOffset UpdatedAt { get; set; }
    }
}
