namespace LoginApplication;
public partial class Form2 : Form {
 public Form2() { InitializeComponent(); }
 public Form2(string username) : this() { lblWelcome.Text = "Welcome, " + username + "! You have successfully logged in."; }
 private void btnLogout_Click(object? sender, EventArgs e) { DialogResult = DialogResult.OK; Close(); }
 private void btnExit_Click(object? sender, EventArgs e) { DialogResult = DialogResult.Abort; Close(); }
}
