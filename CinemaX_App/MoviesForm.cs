using System.Data;
using System.Drawing.Drawing2D;

namespace CinemaX;

public class MoviesForm : Form
{
    FlowLayoutPanel flow = new FlowLayoutPanel();

    // Some gradient colours for the fake posters (one pair per movie, repeated)
    Color[][] colors = new Color[][]
    {
        new[] { Color.FromArgb(124, 58, 180), Color.FromArgb(225, 85, 140) },
        new[] { Color.FromArgb(20, 130, 120), Color.FromArgb(90, 230, 200) },
        new[] { Color.FromArgb(190, 35, 25),  Color.FromArgb(250, 150, 60) },
        new[] { Color.FromArgb(30, 80, 220),  Color.FromArgb(90, 220, 250) },
        new[] { Color.FromArgb(170, 110, 10), Color.FromArgb(250, 220, 70) },
        new[] { Color.FromArgb(60, 60, 200),  Color.FromArgb(170, 130, 250) },
        new[] { Color.FromArgb(190, 30, 100), Color.FromArgb(250, 160, 200) },
        new[] { Color.FromArgb(50, 65, 85),   Color.FromArgb(150, 165, 185) },
    };

    public MoviesForm()
    {
        Text = "🎬 CinemaX - Now Showing";
        ClientSize = new Size(900, 600);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.FromArgb(243, 244, 248);

        // Scrollable area that holds the movie cards
        flow.Dock = DockStyle.Fill;
        flow.AutoScroll = true;
        flow.Padding = new Padding(15);

        // Top bar with the welcome text
        var top = new Panel { Dock = DockStyle.Top, Height = 50 };
        var welcome = new Label { Dock = DockStyle.Fill, Text = "🍿 Now Showing   -   Welcome, " + Session.FullName, Font = new Font("Segoe UI", 14, FontStyle.Bold), TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(15, 0, 0, 0) };
        var manage = new Button { Dock = DockStyle.Right, Width = 170, Text = "🛠️ Manage Movies", Visible = Session.Role == "Admin" || Session.Role == "Staff" };
        manage.Click += (s, e) => new MovieManagementForm().ShowDialog(this);
        top.Controls.Add(welcome);
        top.Controls.Add(manage);

        Controls.Add(flow);   // add the Fill control first, then the Top one
        Controls.Add(top);

        LoadMovies();
    }

    void LoadMovies()
    {
        // Only movies that have at least one showtime. Genre = first genre of the movie.
        var movies = Db.GetTable(@"
            SELECT m.MoviesID, m.Title, m.Rating,
                   ISNULL((SELECT TOP 1 g.Name
                           FROM Movies_Genres mg JOIN Genres g ON g.GenreID = mg.GenreID
                           WHERE mg.MoviesID = m.MoviesID
                           ORDER BY g.GenreID), 'Movie') AS Genre
            FROM Movies m
            WHERE EXISTS (SELECT 1 FROM Showtimes s WHERE s.MoviesID = m.MoviesID)
            ORDER BY m.MoviesID");

        int i = 0;
        foreach (DataRow row in movies.Rows)
        {
            int movieId = (int)row["MoviesID"];
            string title = row["Title"].ToString();
            string genre = row["Genre"].ToString();
            string rating = row["Rating"].ToString();
            Color[] pair = colors[i % colors.Length];
            i++;

            // --- the card ---
            var card = new Panel();
            card.Size = new Size(150, 250);
            card.BackColor = Color.White;
            card.Margin = new Padding(8);

            // --- the "poster" (a gradient with the title on it) ---
            var poster = new Panel();
            poster.Size = new Size(130, 160);
            poster.Location = new Point(10, 10);
            poster.Paint += (s, e) =>
            {
                using var brush = new LinearGradientBrush(poster.ClientRectangle, pair[0], pair[1], 90f);
                e.Graphics.FillRectangle(brush, poster.ClientRectangle);
                TextRenderer.DrawText(e.Graphics, title, new Font("Segoe UI", 9, FontStyle.Bold),
                    new Rectangle(6, 6, 118, 148), Color.White,
                    TextFormatFlags.Left | TextFormatFlags.Bottom | TextFormatFlags.WordBreak);
            };

            var lblTitle = new Label();
            lblTitle.Text = title;
            lblTitle.Font = new Font("Segoe UI", 8, FontStyle.Bold);
            lblTitle.Location = new Point(10, 175);
            lblTitle.Size = new Size(130, 18);   // long titles are simply cut

            var lblInfo = new Label();
            lblInfo.Text = genre + "  •  ★ " + rating;
            lblInfo.ForeColor = Color.Gray;
            lblInfo.Font = new Font("Segoe UI", 8);
            lblInfo.Location = new Point(10, 194);
            lblInfo.Size = new Size(130, 16);

            var btnBook = new Button();
            btnBook.Text = "🎟️ Book";
            btnBook.Location = new Point(10, 215);
            btnBook.Size = new Size(130, 26);
            btnBook.BackColor = Color.FromArgb(109, 40, 180);
            btnBook.ForeColor = Color.White;
            btnBook.FlatStyle = FlatStyle.Flat;
            btnBook.Click += (s, e) =>
            {
                new BookingForm(movieId, pair[0], pair[1]).ShowDialog();   // open booking screen
            };

            card.Controls.AddRange(new Control[] { poster, lblTitle, lblInfo, btnBook });
            flow.Controls.Add(card);
        }
    }
}
