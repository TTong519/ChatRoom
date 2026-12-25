namespace SharedLib.Models
{
    public class Message
    {
        public string Content { get; set; }
        public DateTime Timestamp { get; set; }
        public Guid UserGUID { get; set; }
        public Guid RoomGUID { get; set; }
        public Guid MessageGUID { get; set; }
    }
}
