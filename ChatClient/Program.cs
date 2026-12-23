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
                        currentUser = JsonSerializer.Deserialize<User>(responseContent);
                        var roomRequest = new HttpRequestMessage(HttpMethod.Get, "https://localhost:7111/Users/GetRooms");
                        roomRequest.Content = new StringContent(JsonSerializer.Serialize(currentUser), System.Text.Encoding.UTF8, "application/json");
                        using var roomResponse = await client.SendAsync(roomRequest);
                        string roomResponseContent = await roomResponse.Content.ReadAsStringAsync();
                        currentUser = JsonSerializer.Deserialize<User>(roomResponseContent);
                    }
                    else if (choice.ToLower() == "exit")
                    {
                        break;
                    }
                }
                else
                {

                }
            }
        }
    }
}
