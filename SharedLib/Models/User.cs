namespace SharedLib.Models
{
    public class User
    {
        public string Username { get; set; }
        public byte[] Password { get; set; }
        public byte[] Salt { get; set; }
        public Guid UserGUID { get; set; }
        public List<Room> Rooms { get; set; }
    }
}
