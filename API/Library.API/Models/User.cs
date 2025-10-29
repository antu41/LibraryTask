namespace Library.API.Models
{
    public class User
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public required string Name { get; set; }
        public int Age { get; set; }
        public required string Email { get; set; }
        public DateTime TimeStamp { get; set; } = DateTime.UtcNow;
    }
}