using Microsoft.Data.SqlClient;

namespace CinemaX;

public class CreateAccountForm : Form
{
    readonly TextBox txtName = new();
    readonly TextBox txtEmail = new();
    readonly TextBox txtPhone = new();
    readonly TextBox txtPassword = new();

    public CreateAccountForm()
    {
        Text = "✨ CinemaX - Create Account";
        ClientSize = new Size(360, 360);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;

        var title = new Label { Text = "✨ Create account", Font = new Font("Segoe UI", 18, FontStyle.Bold), AutoSize = true, Location = new Point(20, 15) };
        AddField("Full name", txtName, 70);
        AddField("Email", txtEmail, 125);
        AddField("Phone (optional)", txtPhone, 180);
        AddField("Password", txtPassword, 235);
        txtPassword.UseSystemPasswordChar = true;

        var save = new Button { Text = "Create account", Location = new Point(20, 295), Size = new Size(320, 38), BackColor = Color.FromArgb(109, 40, 180), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
        save.Click += SaveAccount;
        Controls.AddRange(new Control[] { title, save });
        AcceptButton = save;
    }

    void AddField(string label, TextBox box, int y)
    {
        Controls.Add(new Label { Text = label, Location = new Point(20, y), AutoSize = true });
        box.Location = new Point(20, y + 20);
        box.Size = new Size(320, 25);
        Controls.Add(box);
    }

    void SaveAccount(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtEmail.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
        {
            MessageBox.Show("Enter your name, email and password.");
            return;
        }

        try
        {
            var exists = Db.GetTable("SELECT CustomerID FROM Customers WHERE Email = @email",
                new SqlParameter("@email", txtEmail.Text.Trim()));
            if (exists.Rows.Count > 0)
            {
                MessageBox.Show("An account already uses this email.");
                return;
            }

            // Role and JoinDate use defaults already defined in the database.
            Db.Execute(@"INSERT INTO Customers (FullName, Email, Phone, PasswordHash)
                         VALUES (@name, @email, @phone, @password)",
                new SqlParameter("@name", txtName.Text.Trim()),
                new SqlParameter("@email", txtEmail.Text.Trim()),
                new SqlParameter("@phone", string.IsNullOrWhiteSpace(txtPhone.Text) ? DBNull.Value : txtPhone.Text.Trim()),
                new SqlParameter("@password", txtPassword.Text));

            MessageBox.Show("Account created. You can now log in.");
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Could not create account: " + ex.Message);
        }
    }
}
