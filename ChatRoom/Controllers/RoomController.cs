using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SharedLib.Models;
using Microsoft.Data.SqlClient;
using System.Text;
using System.Security.Cryptography;
using SharedLib.DTClasses;
using static ChatRoom.Shared;

namespace ChatRoom.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class RoomController : ControllerBase
    {
        [HttpGet("GetMessages")]
        public ActionResult<Room> GetMessages([FromBody] RoomUserDat messageData)
        {
            if (!isLogin(messageData.User))
            {
                return BadRequest("User is not logged in.");
            }
            if (messageData.User.Rooms == null || !messageData.User.Rooms.Any(r => r.RoomGUID == messageData.Room.RoomGUID))
            {
                return BadRequest("User is not in the specified room.");
            }
            SqlConnection Connection = new SqlConnection(ConnectionString);
            SqlCommand command = new SqlCommand("SELECT * FROM Messages WHERE RoomGUID = @roomguid", Connection);
            command.Parameters.AddWithValue("@roomguid", messageData.Room.RoomGUID);
            Connection.Open();
            SqlDataReader reader = command.ExecuteReader();
            List<Message> messages = new List<Message>();
            while (reader.Read())
            {
                Message message = new Message
                {
                    Content = (string)reader["MessageText"],
                    UserGUID = (Guid)reader["UserGUID"],
                    RoomGUID = (Guid)reader["RoomGUID"],
                    Timestamp = (DateTime)reader["Timestamp"]
                };
                messages.Add(message);
            }
            Connection.Close();
            messageData.Room.Messages = messages;
            return messageData.Room;
        }
        [HttpGet("GetUsers")]
        public ActionResult<Room> GetUsers([FromBody] RoomUserDat userData)
        {
            if (!isLogin(userData.User))
            {
                return BadRequest("User is not logged in.");
            }
            if (userData.User.Rooms == null || !userData.User.Rooms.Any(r => r.RoomGUID == userData.Room.RoomGUID))
            {
                return BadRequest("User is not in the specified room.");
            }
            SqlConnection Connection = new SqlConnection(ConnectionString);
            SqlCommand command = new SqlCommand("SELECT * FROM UserRooms WHERE RoomGUID = @roomguid", Connection);
            command.Parameters.AddWithValue("@roomguid", userData.Room.RoomGUID);
            Connection.Open();
            SqlDataReader reader = command.ExecuteReader();
            List<User> users = new List<User>();
            while (reader.Read())
            {
                User user = new User
                {
                    Username = (string)reader["Username"],
                    UserGUID = (Guid)reader["UserGUID"]
                };
                users.Add(user);
            }
            Connection.Close();
            userData.Room.Users = users;
            return userData.Room;
        }
        [HttpGet("GetRoom")]
        public ActionResult<Room> GetRoom([FromBody] string roomName)
        {
            SqlConnection Connection = new SqlConnection(ConnectionString);
            SqlCommand command = new SqlCommand("SELECT * FROM Rooms WHERE RoomName = @roomName", Connection);
            command.Parameters.AddWithValue("@roomName", roomName);
            Connection.Open();
            SqlDataReader reader = command.ExecuteReader();
            if (reader.Read())
            {
                Room room = new Room
                {
                    RoomName = (string)reader["RoomName"],
                    Description = (string)reader["Description"],
                    RoomGUID = (Guid)reader["RoomGUID"]
                };
                reader.Close();
                Connection.Close();
                return room;
            }
            else
            {
                reader.Close();
                Connection.Close();
                return NotFound();
            }
        }
        [HttpGet("CreateRoom")]
        public ActionResult<Room> CreateRoom([FromBody] RoomDat roomData)
        {
            if (!isLogin(roomData.User))
            {
                return BadRequest("User is not logged in.");
            }
            SqlConnection Connection = new SqlConnection(ConnectionString);
            SqlCommand command = new SqlCommand("INSERT INTO Rooms (RoomName, Description, RoomGUID) VALUES (@roomName, @description, @roomguid)", Connection);
            command.Parameters.AddWithValue("@roomName", roomData.RoomName);
            command.Parameters.AddWithValue("@description", roomData.Description);
            command.Parameters.AddWithValue("@roomguid", Guid.NewGuid());
            Connection.Open();
            command.ExecuteNonQuery();
            Connection.Close();
            return Ok();
        }
    }
}
