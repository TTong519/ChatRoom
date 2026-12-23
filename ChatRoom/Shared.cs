using Microsoft.Data.SqlClient;
using SharedLib.Models;
using System.Security.Cryptography;
using System.Text;
namespace ChatRoom
{
    public static class Shared
    {
        public static string ConnectionString = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=\"\\\\gmr.local\\Files\\Redirect\\tyler.tong\\Documents\\Visual Studio 2022\\Projects\\ChatRoom\\LibraryDB\\Main.mdf\";Integrated Security=True";
        public static bool isLogin(User user)
        {
            SqlConnection Connection = new SqlConnection(ConnectionString);
            SqlCommand command = new SqlCommand("SELECT * FROM Users WHERE Username = @username", Connection);
            command.Parameters.AddWithValue("@username", user.Username);
            Connection.Open();
            SqlDataReader reader = command.ExecuteReader();
            reader.Read();
            byte[] salt = (byte[])reader["Salt"];
            if (CryptographicOperations.FixedTimeEquals(user.Password, (byte[])reader["Password"]))
            {
                reader.Close();
                Connection.Close();
                return true;
            }
            else
            {
                reader.Close();
                Connection.Close();
                return false;
            }
        }
    }
}
