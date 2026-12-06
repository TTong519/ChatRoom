namespace ChatRoom.Models
{
    public class Message
    {
        public string Content { get; set; }
        public DateTime Timestamp { get; set; }
        public User Sender { get; set; }
        public Room Room { get; set; }
    }
}
