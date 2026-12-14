using Microsoft.Data.SqlClient;

namespace CinemaX;

public class LoginForm : Form
{
    TextBox txtEmail = new TextBox();
    TextBox txtPassword = new TextBox();
    Button btnLogin = new Button();
    Button btnCreateAccount = new Button();

    public LoginForm()
    {
        // ----- form settings -----
        Text = "CinemaX - Login";
        ClientSize = new Size(340, 340);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        BackColor = Color.FromArgb(243, 244, 248);

        // ----- controls -----
        var lblTitle = new Label();
        lblTitle.Text = "🎬 CinemaX";
        lblTitle.Font = new Font("Segoe UI", 22, FontStyle.Bold);
        lblTitle.ForeColor = Color.FromArgb(109, 40, 180);
        lblTitle.Location = new Point(20, 15);
        lblTitle.AutoSize = true;

        var lblEmail = new Label();
        lblEmail.Text = "✉️ Email";
        lblEmail.Location = new Point(20, 80);
        lblEmail.AutoSize = true;

        txtEmail.Location = new Point(20, 102);
        txtEmail.Width = 300;

        var lblPass = new Label();
        lblPass.Text = "🔒 Password";
        lblPass.Location = new Point(20, 140);
        lblPass.AutoSize = true;

        txtPassword.Location = new Point(20, 162);
        txtPassword.Width = 300;
        txtPassword.UseSystemPasswordChar = true;

        btnLogin.Text = "🎟️ Login";
        btnLogin.Location = new Point(20, 205);
        btnLogin.Size = new Size(300, 38);
        btnLogin.BackColor = Color.FromArgb(109, 40, 180);
        btnLogin.ForeColor = Color.White;
        btnLogin.FlatStyle = FlatStyle.Flat;
        btnLogin.Click += btnLogin_Click;

        btnCreateAccount.Text = "✨ Create account";
        btnCreateAccount.Location = new Point(20, 250);
        btnCreateAccount.Size = new Size(300, 34);
        btnCreateAccount.Click += (s, e) =>
        {
            using var form = new CreateAccountForm();
            form.ShowDialog(this);
        };

        var lblHint = new Label();
        lblHint.Text = "Sign in with your cinema account.";
        lblHint.ForeColor = Color.Gray;
        lblHint.Location = new Point(20, 295);
        lblHint.AutoSize = true;

        Controls.AddRange(new Control[] { lblTitle, lblEmail, txtEmail, lblPass, txtPassword, btnLogin, btnCreateAccount, lblHint });
        AcceptButton = btnLogin;   // pressing Enter = clicking Login
    }

    void btnLogin_Click(object sender, EventArgs e)
    {
        try
        {
            // Look for a customer with this email + password
            var table = Db.GetTable(
                "SELECT CustomerID, FullName, Role FROM Customers WHERE Email = @email AND PasswordHash = @pass",
                new SqlParameter("@email", txtEmail.Text.Trim()),
                new SqlParameter("@pass", txtPassword.Text));

            if (table.Rows.Count == 0)
            {
                MessageBox.Show("Wrong email or password.");
                return;
            }

            // Save the user, then open the movies screen
            Session.CustomerId = (int)table.Rows[0]["CustomerID"];
            Session.FullName = table.Rows[0]["FullName"].ToString();
            Session.Role = table.Rows[0]["Role"].ToString();

            var movies = new MoviesForm();
            movies.FormClosed += (s, args) => Close();   // closing movies closes the app
            Hide();
            movies.Show();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Database error: " + ex.Message);
        }
    }
}
