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
                    Content = (string)reader["Content"],
                    UserGUID = (Guid)reader["UserGUID"],
                    RoomGUID = (Guid)reader["RoomGUID"],
                    Timestamp = (DateTime)reader["Timestamp"],
                    MessageGUID = (Guid)reader["MessageGUID"]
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
            List<Guid> userGuids = new List<Guid>();
            while (reader.Read())
            {
                userGuids.Add((Guid)reader["UserGUID"]);
            }
            Connection.Close();
            SqlCommand getCommand = new SqlCommand("SELECT * FROM Users WHERE UserGUID = @userguid", Connection);
            List<User> users = new List<User>();
            foreach (Guid userGuid in userGuids)
            {
                getCommand.Parameters.Clear();
                getCommand.Parameters.AddWithValue("@userguid", userGuid);
                Connection.Open();
                SqlDataReader getReader = getCommand.ExecuteReader();
                if (getReader.Read())
                {
                    User user = new User
                    {
                        Username = (string)getReader["Username"],
                        UserGUID = (Guid)getReader["UserGUID"],
                        Password = default,
                        Salt = default,
                        Rooms = new()
                    };
                    users.Add(user);
                }
                Connection.Close();
            }
            userData.Room.Users = users;
            return userData.Room;
        }
        [HttpGet("GetRoom")]
        public ActionResult<Room> GetRoom([FromBody] string roomName)
        {
            SqlConnection Connection = new SqlConnection(ConnectionString);
            SqlCommand command = new SqlCommand("SELECT * FROM Rooms WHERE Name = @roomName", Connection);
            command.Parameters.AddWithValue("@roomName", roomName);
            Connection.Open();
            SqlDataReader reader = command.ExecuteReader();
            if (reader.Read())
            {
                Room room = new Room
                {
                    Name = (string)reader["Name"],
                    Description = (string)reader["Description"],
                    RoomGUID = (Guid)reader["RoomGUID"],
                    Users = new(),
                    Messages = new()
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
        [HttpGet("JoinRoom")]
        public ActionResult<Room> JoinRoom([FromBody] RoomDat roomData)
        {
            if (!isLogin(roomData.User))
            {
                return BadRequest("User is not logged in.");
            }
            SqlConnection Connection = new SqlConnection(ConnectionString);
            SqlCommand command = new SqlCommand("SELECT RoomGUID FROM Rooms WHERE Name = @roomname", Connection);
            command.Parameters.AddWithValue("@roomname", roomData.RoomName);
            Connection.Open();
            Guid roomGuid = (Guid)command.ExecuteScalar();
            Connection.Close();
            command = new SqlCommand("INSERT INTO UserRooms (UserGUID, RoomGUID) VALUES (@userguid, @roomguid)", Connection);
            command.Parameters.AddWithValue("@userguid", roomData.User.UserGUID);
            command.Parameters.AddWithValue("@roomguid", roomGuid);
            Connection.Open();
            command.ExecuteNonQuery();
            Connection.Close();
            return Ok();
        }
        [HttpGet("CreateRoom")]
        public ActionResult<Room> CreateRoom([FromBody] RoomDat roomData)
        {
            if (!isLogin(roomData.User))
            {
                return BadRequest("User is not logged in.");
            }
            SqlConnection Connection = new SqlConnection(ConnectionString);
            SqlCommand command = new SqlCommand("INSERT INTO Rooms (Name, Description, RoomGUID) VALUES (@roomName, @description, @roomguid)", Connection);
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
