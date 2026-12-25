using SharedLib.Models;
using SharedLib.DTClasses;
using System.Net.Http;
using System.Text.Json;
namespace ChatClient
{
    internal class Program
    {
        static readonly HttpClient client = new HttpClient();
        static async Task Main(string[] args)
        {
            User currentUser = null;
            
            while(true)
            {
                if(currentUser == null)
                {
                    Console.WriteLine("Please create an account or log in. You may also exit.");
                    string choice = Console.ReadLine();
                    if(choice.ToLower() == "create")
                    {
                        Console.WriteLine("Enter a username:");
                        string username = Console.ReadLine();
                        Console.WriteLine("Enter a password:");
                        string password = Console.ReadLine();
                        var request = new HttpRequestMessage(HttpMethod.Post, "https://localhost:7111/Users/Register");
                        request.Content = new StringContent(JsonSerializer.Serialize(new UserDat { Username = username, Password = password }), System.Text.Encoding.UTF8, "application/json");
                        using var response = await client.SendAsync(request);
                    }
                    else if (choice.ToLower() == "login")
                    {
                        Console.WriteLine("Enter your username:");
                        string username = Console.ReadLine();
                        Console.WriteLine("Enter your password:");
                        string password = Console.ReadLine();
                        var request = new HttpRequestMessage(HttpMethod.Get, "https://localhost:7111/Users/Login");
                        request.Content = new StringContent(JsonSerializer.Serialize(new UserDat { Username = username, Password = password }), System.Text.Encoding.UTF8, "application/json");
                        using var response = await client.SendAsync(request);
                        string responseContent = await response.Content.ReadAsStringAsync();
                        currentUser = JsonSerializer.Deserialize<User>(responseContent, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                        var roomRequest = new HttpRequestMessage(HttpMethod.Get, "https://localhost:7111/Users/GetRooms");
                        roomRequest.Content = new StringContent(JsonSerializer.Serialize(currentUser), System.Text.Encoding.UTF8, "application/json");
                        using var roomResponse = await client.SendAsync(roomRequest);
                        string roomResponseContent = await roomResponse.Content.ReadAsStringAsync();
                        currentUser = JsonSerializer.Deserialize<User>(roomResponseContent, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                    }
                    else if (choice.ToLower() == "exit")
                    {
                        break;
                    }
                }
                else
                {
                    Console.WriteLine($"Welcome {currentUser.Username}. You may: log out, list current rooms, create a room, join a room, inspect rooms, view messages in a room, or message a room");
                    string choice = Console.ReadLine();
                    if(choice.ToLower() == "list")
                    {
                        var request = new HttpRequestMessage(HttpMethod.Get, "https://localhost:7111/Users/GetRooms");
                        request.Content = new StringContent(JsonSerializer.Serialize(currentUser), System.Text.Encoding.UTF8, "application/json");
                        using var response = await client.SendAsync(request);
                        string responseContent = await response.Content.ReadAsStringAsync();
                        currentUser = JsonSerializer.Deserialize<User>(responseContent, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                        foreach (Room r in currentUser.Rooms)
                        {
                            Console.WriteLine($"Room Name: {r.Name}");
                            Console.WriteLine($"Room Description: {r.Description}");
                            Console.WriteLine("");
                        }
                    }
                    else if(choice.ToLower() == "create")
                    {
                        Console.WriteLine("Enter a room name:");
                        string roomName = Console.ReadLine();
                        Console.WriteLine("Enter a room description:");
                        string roomDescription = Console.ReadLine();
                        var request = new HttpRequestMessage(HttpMethod.Get, "https://localhost:7111/Room/CreateRoom");
                        request.Content = new StringContent(JsonSerializer.Serialize(new RoomDat { RoomName = roomName, Description = roomDescription, User = currentUser }), System.Text.Encoding.UTF8, "application/json");
                        using var response = await client.SendAsync(request);
                    }
                    else if (choice.ToLower() == "join")
                    {
                        Console.WriteLine("Enter the name of the room you wish to join:");
                        string roomName = Console.ReadLine();
                        var request = new HttpRequestMessage(HttpMethod.Get, "https://localhost:7111/Room/JoinRoom");
                        request.Content = new StringContent(JsonSerializer.Serialize(new RoomDat { RoomName = roomName, Description = "", User = currentUser }), System.Text.Encoding.UTF8, "application/json");
                        using var response = await client.SendAsync(request);
                    }
                    else if (choice.ToLower() == "inspect")
                    {
                        Console.WriteLine("Enter the name of the room you wish to inspect:");
                        string roomName = Console.ReadLine();
                        var request = new HttpRequestMessage(HttpMethod.Get, "https://localhost:7111/Room/GetRoom");
                        request.Content = new StringContent(JsonSerializer.Serialize(roomName), System.Text.Encoding.UTF8, "application/json");
                        using var response = await client.SendAsync(request);
                        string responseContent = await response.Content.ReadAsStringAsync();
                        Room inspectedRoom = JsonSerializer.Deserialize<Room>(responseContent, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                        Console.WriteLine($"Room Name: {inspectedRoom.Name}");
                        Console.WriteLine($"Room Description: {inspectedRoom.Description}");
                    }
                    else if (choice.ToLower() == "view")
                    {
                        Console.WriteLine("Which room do you want to view?");
                        string roomName = Console.ReadLine();
                        Room roomToView = currentUser.Rooms.FirstOrDefault(r => r.Name == roomName);
                        var request = new HttpRequestMessage(HttpMethod.Get, "https://localhost:7111/Room/GetMessages");
                        request.Content = new StringContent(JsonSerializer.Serialize(new RoomUserDat { User = currentUser, Room = roomToView }), System.Text.Encoding.UTF8, "application/json");
                        using var response = await client.SendAsync(request);
                        roomToView = JsonSerializer.Deserialize<Room>(await response.Content.ReadAsStringAsync(), new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                        roomToView.Messages.Sort((m1, m2) => m1.Timestamp.CompareTo(m2.Timestamp));
                        var userRequest = new HttpRequestMessage(HttpMethod.Get, "https://localhost:7111/Room/GetUsers");
                        userRequest.Content = new StringContent(JsonSerializer.Serialize(new RoomUserDat { User = currentUser, Room = roomToView }), System.Text.Encoding.UTF8, "application/json");
                        using var userResponse = await client.SendAsync(userRequest);
                        roomToView = JsonSerializer.Deserialize<Room>(await userResponse.Content.ReadAsStringAsync(), new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                        foreach (var message in roomToView.Messages)
                        {
                            Console.WriteLine($"[{message.Timestamp:yyyy-MM-dd HH:mm:ss} UTC] {roomToView.Users.FirstOrDefault(u => u.UserGUID == message.UserGUID)?.Username ?? "Unknown"}: {message.Content}");
                        }
                    }
                    else if (choice.ToLower() == "message")
                    {
                        Console.WriteLine("Which room do you want to message?");
                        string roomName = Console.ReadLine();
                        Room roomToMessage = currentUser.Rooms.FirstOrDefault(r => r.Name == roomName);
                        Console.WriteLine("Enter your message:");
                        string messageContent = Console.ReadLine();
                        var request = new HttpRequestMessage(HttpMethod.Post, "https://localhost:7111/Users/SendMessage");
                        request.Content = new StringContent(JsonSerializer.Serialize(new MessageDat { User = currentUser, Room = roomToMessage, Content = messageContent }), System.Text.Encoding.UTF8, "application/json");
                        using var response = await client.SendAsync(request);
                    }
                    else if (choice.ToLower() == "logout")
                    {
                        currentUser = null;
                    }
                }
            }
        }
    }
}
