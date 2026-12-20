using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ChatRoom.Models;
using Microsoft.Data.SqlClient;
using System.Text;
using System.Security.Cryptography;
using static ChatRoom.Shared;

namespace ChatRoom.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RoomController : ControllerBase
    {
        [HttpGet("GetMessages")]
        public ActionResult<Room> GetMessages(Room room)
        {
            SqlConnection Connection = new SqlConnection(ConnectionString);
            SqlCommand command = new SqlCommand("SELECT * FROM Messages WHERE RoomGUID = @roomguid", Connection);
            command.Parameters.AddWithValue("@roomguid", room.RoomGUID);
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
            room.Messages = messages;
            return room;
        }
        [HttpGet("GetUsers")]
        public ActionResult<Room> GetUsers(Room room)
        {
            SqlConnection Connection = new SqlConnection(ConnectionString);
            SqlCommand command = new SqlCommand("SELECT * FROM UserRooms WHERE RoomGUID = @roomguid", Connection);
            command.Parameters.AddWithValue("@roomguid", room.RoomGUID);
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
            room.Users = users;
            return room;
        }
        [HttpGet("GetRoom")]
        public ActionResult<Room> GetRoom(string roomName)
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
        public ActionResult<Room> CreateRoom(string roomName, string description)
        {
            SqlConnection Connection = new SqlConnection(ConnectionString);
            SqlCommand command = new SqlCommand("INSERT INTO Rooms (RoomName, Description, RoomGUID) VALUES (@roomName, @description, @roomguid)", Connection);
            command.Parameters.AddWithValue("@roomName", roomName);
            command.Parameters.AddWithValue("@description", description);
            command.Parameters.AddWithValue("@roomguid", Guid.NewGuid());
            Connection.Open();
            command.ExecuteNonQuery();
            Connection.Close();
            return Ok();
        }
    }
}
