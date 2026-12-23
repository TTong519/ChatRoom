namespace SharedLib.Models
{
    public class Room
    {
        public string RoomName { get; set; }
        public string Description { get; set; }
        public Guid RoomGUID { get; set; }
        public List<User> Users { get; set; }
        public List<Message> Messages { get; set; }
    }
}
