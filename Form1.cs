using Microsoft.Data.SqlClient;

namespace LoginApplication;

public partial class Form1 : Form
{
    private readonly UserDB db = new();
    private readonly UserValidator validator = new();
    private readonly PasswordHasher hasher = new();

    public Form1()
    {
        InitializeComponent();
    }

    private void btnLogin_Click(object? sender, EventArgs e)
    {
        string username = txtLoginUsername.Text.Trim();
        string password = txtLoginPassword.Text;

        string error = validator.ValidateLogin(username, password);

        if (error != "")
        {
            MessageBox.Show(error);
            return;
        }

        try
        {
            User? user = db.GetUserByUsername(username);

            if (user == null || !hasher.VerifyPassword(password, user))
            {
                MessageBox.Show("Invalid username or password.");
                return;
            }

            txtLoginPassword.Clear();

            using Form2 form = new(user.Username);

            Hide();

            if (form.ShowDialog() == DialogResult.Abort)
            {
                Close();
            }
            else
            {
                Show();
            }
        }
        catch (Exception ex)
        {
            if (!IsDisposed)
            {
                Show();
            }

            MessageBox.Show("Login failed: " + ex.Message);
        }
    }

    private void btnCreateUser_Click(object? sender, EventArgs e)
    {
        string username = txtNewUsername.Text.Trim();
        string password = txtNewPassword.Text;

        string error = validator.ValidateRegistration(
            username, password, txtConfirmPassword.Text);

        if (error != "")
        {
            MessageBox.Show(error);
            return;
        }

        try
        {
            if (db.GetUserByUsername(username) != null)
            {
                MessageBox.Show(
                    "Username already exists. Choose another username.");
                return;
            }

            string salt = hasher.GenerateSalt();

            db.CreateUser(new User
            {
                Username = username,
                PasswordSalt = salt,
                PasswordHash = hasher.HashPassword(password, salt)
            });

            MessageBox.Show("Account created successfully.");

            txtNewUsername.Clear();
            txtNewPassword.Clear();
            txtConfirmPassword.Clear();

            txtLoginUsername.Text = username;
            txtLoginPassword.Clear();
        }
        catch (SqlException ex) when (ex.Number == 2601 || ex.Number == 2627)
        {
            MessageBox.Show(
                "Username already exists. Choose another username.");
        }
        catch (Exception ex)
        {
            MessageBox.Show("Unable to create account: " + ex.Message);
        }
    }
}