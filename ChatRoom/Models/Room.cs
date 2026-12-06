namespace ChatRoom.Models
{
    public class Room
    {
        public string Roomname { get; set; }
        public string Description { get; set; }
        public Guid RoomGUID { get; set; }
        public List<User> Users { get; set; }
    }
}
