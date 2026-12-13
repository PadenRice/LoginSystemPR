using Microsoft.Data.SqlClient;
namespace LoginApplication;
public class UserDB {
 private readonly string connectionString = @"Server=.\SQLEXPRESS;Database=LoginDatabase;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;";
 public User? GetUserByUsername(string username) {
  using SqlConnection connection = new(connectionString);
  connection.Open();
  using SqlCommand command = new("SELECT Username, PasswordHash, PasswordSalt FROM dbo.Users WHERE Username=@Username", connection);
  command.Parameters.AddWithValue("@Username", username);
  using SqlDataReader reader = command.ExecuteReader();
  if (!reader.Read()) return null;
  return new User { Username=reader.GetString(0), PasswordHash=reader.GetString(1), PasswordSalt=reader.GetString(2) };
 }
 public void CreateUser(User user) {
  using SqlConnection connection = new(connectionString);
  connection.Open();
  using SqlCommand command = new("INSERT INTO dbo.Users (Username, PasswordHash, PasswordSalt) VALUES (@Username,@Hash,@Salt)", connection);
  command.Parameters.AddWithValue("@Username", user.Username);
  command.Parameters.AddWithValue("@Hash", user.PasswordHash);
  command.Parameters.AddWithValue("@Salt", user.PasswordSalt);
  command.ExecuteNonQuery();
 }
}
