namespace Hospital_Managment.Domain.Entities
{
    public class RefreshToken
    {
        public Guid Id { get; set; }=Guid.NewGuid();
        public string TokenAt { get; set; } = null!;
        public DateTime ExpiresAt { get; set; }
        public bool IsRevoked { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public Guid UseId { get; set; }

        public User? User { get; set; } = null!;

    }
}