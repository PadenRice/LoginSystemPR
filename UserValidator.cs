namespace LoginApplication;
public class UserValidator {
 public string ValidateLogin(string username, string password) {
  if (string.IsNullOrWhiteSpace(username) || username.Length > 50) return "Enter a username of 1 to 50 characters.";
  if (string.IsNullOrWhiteSpace(password)) return "Enter a password.";
  return "";
 }
 public string ValidateRegistration(string username, string password, string confirm) {
  string error = ValidateLogin(username, password);
  if (error != "") return error;
  if (password.Length < 8) return "Password must have at least 8 characters.";
  if (password != confirm) return "Passwords do not match.";
  return "";
 }
}
