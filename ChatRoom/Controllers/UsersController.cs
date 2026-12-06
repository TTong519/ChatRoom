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
            if (CryptographicOperations.FixedTimeEquals(Rfc2898DeriveBytes.Pbkdf2(Encoding.UTF8.GetBytes(password), salt, 600_000, HashAlgorithmName.SHA256, 32), (byte[])reader["Password"]))
            {
                User user = new User();
                user.Username = (string)reader["Username"];
                user.Password = (string)reader["Password"];
                user.UserGUID = (Guid)reader["UserGUID"];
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
        public void Register(string username, string password)
        {
            SqlConnection Connection = new SqlConnection(ConnectionString);
            SqlCommand command = new SqlCommand("INSERT INTO Users (Username, Password, Salt, UserGUID) VALUES (@username, @password, @salt, @userguid)", Connection);
            command.Parameters.AddWithValue("@username", username);
            List<byte> salt = new List<byte>();
            int saltLength = Random.Shared.Next(128, 256);
            for(int i = 0; i < saltLength; i++)
            {
                salt.Add((byte)Random.Shared.Next(0, 256));
            }
            command.Parameters.AddWithValue("@password", Rfc2898DeriveBytes.Pbkdf2(Encoding.UTF8.GetBytes(password), salt.ToArray(), 600_000, HashAlgorithmName.SHA256, 32));
            command.Parameters.AddWithValue("@salt", salt.ToArray());
            command.Parameters.AddWithValue("@userguid", Guid.NewGuid());
            Connection.Open();
            command.ExecuteNonQuery();
            Connection.Close();
        }
    }
}
