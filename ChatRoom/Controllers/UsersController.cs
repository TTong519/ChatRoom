using Microsoft.AspNetCore.Mvc;
using SharedLib.Models;
using SharedLib.DTClasses;
using Microsoft.Data.SqlClient;
using System.Text;
using System.Security.Cryptography;
using static ChatRoom.Shared;

namespace ChatRoom.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class UsersController : ControllerBase
    {
        
        [HttpPost("SendMessage")]
        public ActionResult SendMessage([FromBody] MessageDat messageData)
        {
            SqlConnection Connection = new SqlConnection(ConnectionString);
            SqlCommand command = new SqlCommand("INSERT INTO Messages (Content, UserGUID, RoomGUID, Timestamp, MessageGUID) VALUES (@messagetext, @userguid, @roomguid, @timestamp, @messageguid)", Connection);
            command.Parameters.AddWithValue("@messagetext", messageData.Content);
            command.Parameters.AddWithValue("@userguid", messageData.User.UserGUID);
            command.Parameters.AddWithValue("@roomguid", messageData.Room.RoomGUID);
            command.Parameters.AddWithValue("@timestamp", DateTime.UtcNow);
            command.Parameters.AddWithValue("@messageguid", Guid.NewGuid());
            if(!isLogin(messageData.User))
            {
                return BadRequest("User is not logged in.");
            }
            if (messageData.User.Rooms == null || !messageData.User.Rooms.Any(r => r.RoomGUID == messageData.Room.RoomGUID))
            {
                return BadRequest("User is not in the specified room.");
            }
            Connection.Open();
            command.ExecuteNonQuery();
            Connection.Close();
            return Ok();
        }
        [HttpGet("GetUser")]
        public ActionResult<User> GetUser([FromBody] string Username)
        {
            SqlConnection Connection = new SqlConnection(ConnectionString);
            SqlCommand command = new SqlCommand("SELECT * FROM Users WHERE Username = @username", Connection);
            command.Parameters.AddWithValue("@username", Username);
            Connection.Open();
            SqlDataReader reader = command.ExecuteReader();
            if (reader.Read())
            {
                User user = new User
                {
                    Username = (string)reader["Username"],
                    UserGUID = (Guid)reader["UserGUID"],
                    Password = default,
                    Salt = default,
                    Rooms = new()
                };
                reader.Close();
                Connection.Close();
                return user;
            }
            else
            {
                reader.Close();
                Connection.Close();
                return NotFound();
            }
        }
        [HttpGet("GetRooms")]
        public ActionResult<User> GetRooms([FromBody] User user)
        {
            SqlConnection Connection = new SqlConnection(ConnectionString);
            SqlCommand command = new SqlCommand("SELECT * FROM UserRooms WHERE UserGUID = @userguid", Connection);
            command.Parameters.AddWithValue("@userguid", user.UserGUID);
            Connection.Open();
            SqlDataReader reader = command.ExecuteReader();
            List<Guid> roomGuids = new List<Guid>();
            while (reader.Read())
            {
                roomGuids.Add((Guid)reader["RoomGUID"]);
            }
            Connection.Close();
            SqlCommand getCommand = new SqlCommand("SELECT * FROM Rooms WHERE RoomGUID = @roomguid", Connection);
            List<Room> rooms = new List<Room>();
            foreach (Guid roomGuid in roomGuids)
            {
                getCommand.Parameters.Clear();
                getCommand.Parameters.AddWithValue("@roomguid", roomGuid);
                Connection.Open();
                SqlDataReader getReader = getCommand.ExecuteReader();
                if (getReader.Read())
                {
                    Room room = new Room
                    {
                        Name = (string)getReader["Name"],
                        Description = (string)getReader["Description"],
                        RoomGUID = (Guid)getReader["RoomGUID"],
                        Users = new(),
                        Messages = new()
                    };
                    if (user.Rooms == null) user.Rooms = new List<Room>();
                    rooms.Add(room);
                }
                Connection.Close();
            }
            user.Rooms = rooms;
            return user;
        }
        [HttpGet("Login")]
        public ActionResult<User> Login([FromBody] UserDat userData)
        {
            SqlConnection Connection = new SqlConnection(ConnectionString);
            SqlCommand command = new SqlCommand("SELECT * FROM Users WHERE Username = @username", Connection);
            command.Parameters.AddWithValue("@username", userData.Username);
            Connection.Open();
            SqlDataReader reader = command.ExecuteReader();
            reader.Read();
            byte[] salt = (byte[])reader["Salt"];
            if (CryptographicOperations.FixedTimeEquals(Rfc2898DeriveBytes.Pbkdf2(Encoding.UTF8.GetBytes(userData.Password), salt, 600_000, HashAlgorithmName.SHA3_512, 512), (byte[])reader["Password"]))
            {
                User user = new User
                {
                    Username = (string)reader["Username"],
                    Password = (byte[])reader["Password"],
                    Salt = (byte[])reader["Salt"],
                    UserGUID = (Guid)reader["UserGUID"],
                    Rooms = new()
                };
                reader.Close();
                Connection.Close();
                return user;
            }
            else
            {
                reader.Close();
                Connection.Close();
                return BadRequest();
            }
        }
        [HttpPost("Register")]
        public ActionResult<User> Register([FromBody] UserDat userData)
        {
            SqlConnection Connection = new SqlConnection(ConnectionString);
            SqlCommand command = new SqlCommand("INSERT INTO Users (Username, Password, Salt, UserGUID) VALUES (@username, @password, @salt, @userguid)", Connection);
            command.Parameters.AddWithValue("@username", userData.Username);
            List<byte> salt = new List<byte>();
            int saltLength = Random.Shared.Next(256, 512);
            for(int i = 0; i < saltLength; i++)
            {
                salt.Add((byte)Random.Shared.Next(0, 512));
            }
            command.Parameters.AddWithValue("@password", Rfc2898DeriveBytes.Pbkdf2(Encoding.UTF8.GetBytes(userData.Password), salt.ToArray(), 600_000, HashAlgorithmName.SHA3_512, 512));
            command.Parameters.AddWithValue("@salt", salt.ToArray());
            command.Parameters.AddWithValue("@userguid", Guid.NewGuid());
            Connection.Open();
            command.ExecuteNonQuery();
            Connection.Close();
            return Ok();
        }
    }
}
