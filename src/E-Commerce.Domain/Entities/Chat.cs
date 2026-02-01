namespace E_Commerce.Domain.Entities
{
    public class Chat
    {
        public string Sender { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public DateTime Time { get; set; } = DateTime.Now;
    }
}
