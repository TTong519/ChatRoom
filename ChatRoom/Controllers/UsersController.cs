using Microsoft.AspNetCore.Mvc;
using ChatRoom.Models;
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
        [HttpGet("GetUser")]
        public ActionResult<User> GetUser(string Username)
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
                    UserGUID = (Guid)reader["UserGUID"]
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
        public ActionResult<User> GetRooms(User user)
        {
            SqlConnection Connection = new SqlConnection(ConnectionString);
            SqlCommand command = new SqlCommand("SELECT * FROM UserRooms WHERE UserGUID = @userguid", Connection);
            command.Parameters.AddWithValue("@userguid", user.UserGUID);
            Connection.Open();
            SqlDataReader reader = command.ExecuteReader();
            List<Room> rooms = new List<Room>();
            while (reader.Read())
            {
                Room room = new Room
                {
                    RoomName = (string)reader["RoomName"],
                    Description = (string)reader["Description"],
                    RoomGUID = (Guid)reader["RoomGUID"]
                };
                rooms.Add(room);
            }
            Connection.Close();
            return user;
        }
        [HttpGet("Login")]
        public ActionResult<User> Login(string username, string password)
        {
            SqlConnection Connection = new SqlConnection(ConnectionString);
            SqlCommand command = new SqlCommand("SELECT * FROM Users WHERE Username = @username", Connection);
            command.Parameters.AddWithValue("@username", username);
            Connection.Open();
            SqlDataReader reader = command.ExecuteReader();
            reader.Read();
            byte[] salt = (byte[])reader["Salt"];
            if (CryptographicOperations.FixedTimeEquals(Rfc2898DeriveBytes.Pbkdf2(Encoding.UTF8.GetBytes(password), salt, 600_000, HashAlgorithmName.SHA3_512, 512), (byte[])reader["Password"]))
            {
                User user = new User
                {
                    Username = (string)reader["Username"],
                    Password = (string)reader["Password"],
                    Salt = (byte[])reader["Salt"],
                    UserGUID = (Guid)reader["UserGUID"]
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
        public ActionResult<User> Register(string username, string password)
        {
            SqlConnection Connection = new SqlConnection(ConnectionString);
            SqlCommand command = new SqlCommand("INSERT INTO Users (Username, Password, Salt, UserGUID) VALUES (@username, @password, @salt, @userguid)", Connection);
            command.Parameters.AddWithValue("@username", username);
            List<byte> salt = new List<byte>();
            int saltLength = Random.Shared.Next(256, 512);
            for(int i = 0; i < saltLength; i++)
            {
                salt.Add((byte)Random.Shared.Next(0, 512));
            }
            command.Parameters.AddWithValue("@password", Rfc2898DeriveBytes.Pbkdf2(Encoding.UTF8.GetBytes(password), salt.ToArray(), 600_000, HashAlgorithmName.SHA3_512, 512));
            command.Parameters.AddWithValue("@salt", salt.ToArray());
            command.Parameters.AddWithValue("@userguid", Guid.NewGuid());
            Connection.Open();
            command.ExecuteNonQuery();
            Connection.Close();
            return Ok();
        }
    }
}
