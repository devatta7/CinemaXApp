using System.Data;
using System.Drawing.Drawing2D;
using Microsoft.Data.SqlClient;

namespace CinemaX;

public class BookingForm : Form
{
    // ---------- data we need to remember ----------
    int movieId;
    int showtimeId;
    int hallId;
    decimal price;                                    // ticket price of the chosen showtime
    const decimal ServiceFee = 10;                    // fixed fee like in the design
    Dictionary<int, string> selectedSeats = new Dictionary<int, string>();   // SeatID -> "A3"
    Dictionary<int, string> seatNames = new Dictionary<int, string>();       // SeatID -> "A3" (all seats)

    // ---------- controls ----------
    Label lblTitle = new Label();
    Label lblMovieInfo = new Label();
    Label lblInfo = new Label();
    FlowLayoutPanel showtimePanel = new FlowLayoutPanel();
    Panel seatPanel = new Panel();
    Label lblSeats = new Label();
    Label lblTickets = new Label();
    Label lblFee = new Label();
    Label lblTotal = new Label();
    RadioButton rdoCard = new RadioButton();
    RadioButton rdoCash = new RadioButton();
    Button btnConfirm = new Button();
    Panel poster = new Panel();

    Color purple = Color.FromArgb(109, 40, 180);
    Color freeColor = Color.FromArgb(198, 239, 206);
    Color bookedColor = Color.FromArgb(217, 83, 79);
    Color selectedColor = Color.FromArgb(59, 130, 246);

    public BookingForm(int movieId, Color color1, Color color2)
    {
        this.movieId = movieId;

        Text = "🎬 CinemaX - Book Tickets";
        ClientSize = new Size(900, 520);
        StartPosition = FormStartPosition.CenterParent;
        BackColor = Color.FromArgb(243, 244, 248);

        BuildScreen(color1, color2);
        LoadMovie();
        LoadShowtimes();
    }

    // ------------------------------------------------------------
    // 1) Build the screen (positions and sizes of everything)
    // ------------------------------------------------------------
    void BuildScreen(Color color1, Color color2)
    {
        lblTitle.Font = new Font("Segoe UI", 15, FontStyle.Bold);
        lblTitle.Location = new Point(15, 10);
        lblTitle.AutoSize = true;

        // poster on the left
        poster.Size = new Size(130, 160);
        poster.Location = new Point(15, 55);
        poster.Paint += (s, e) =>
        {
            using var brush = new LinearGradientBrush(poster.ClientRectangle, color1, color2, 90f);
            e.Graphics.FillRectangle(brush, poster.ClientRectangle);
        };

        lblMovieInfo.Location = new Point(15, 225);
        lblMovieInfo.Size = new Size(140, 50);

        // showtimes box (white panel at the top of the middle)
        var infoBox = new Panel();
        infoBox.BackColor = Color.White;
        infoBox.Location = new Point(170, 55);
        infoBox.Size = new Size(530, 75);

        lblInfo.Location = new Point(10, 8);
        lblInfo.Size = new Size(510, 20);
        lblInfo.Font = new Font("Segoe UI", 9, FontStyle.Bold);

        showtimePanel.Location = new Point(10, 33);
        showtimePanel.Size = new Size(510, 38);

        infoBox.Controls.Add(lblInfo);
        infoBox.Controls.Add(showtimePanel);

        // seats box
        seatPanel.BackColor = Color.White;
        seatPanel.Location = new Point(170, 140);
        seatPanel.Size = new Size(530, 370);

        // booking summary on the right
        var summary = new Panel();
        summary.BackColor = Color.White;
        summary.Location = new Point(715, 55);
        summary.Size = new Size(170, 300);

        var lblSummaryTitle = new Label();
        lblSummaryTitle.Text = "🧾 Booking Summary";
        lblSummaryTitle.Font = new Font("Segoe UI", 11, FontStyle.Bold);
        lblSummaryTitle.Location = new Point(10, 10);
        lblSummaryTitle.AutoSize = true;

        lblSeats.Location = new Point(10, 50);
        lblSeats.Size = new Size(150, 36);

        lblTickets.Location = new Point(10, 90);
        lblTickets.Size = new Size(150, 20);

        lblFee.Location = new Point(10, 115);
        lblFee.Size = new Size(150, 20);

        lblTotal.Font = new Font("Segoe UI", 11, FontStyle.Bold);
        lblTotal.Location = new Point(10, 145);
        lblTotal.Size = new Size(150, 25);

        rdoCard.Text = "💳 Card";
        rdoCard.Checked = true;
        rdoCard.Location = new Point(10, 185);
        rdoCard.Width = 70;

        rdoCash.Text = "💵 Cash";
        rdoCash.Location = new Point(85, 185);
        rdoCash.Width = 70;

        btnConfirm.Text = "✅ Confirm Booking";
        btnConfirm.Location = new Point(10, 230);
        btnConfirm.Size = new Size(150, 38);
        btnConfirm.BackColor = purple;
        btnConfirm.ForeColor = Color.White;
        btnConfirm.FlatStyle = FlatStyle.Flat;
        btnConfirm.Click += btnConfirm_Click;

        summary.Controls.AddRange(new Control[]
            { lblSummaryTitle, lblSeats, lblTickets, lblFee, lblTotal, rdoCard, rdoCash, btnConfirm });

        Controls.AddRange(new Control[]
            { lblTitle, poster, lblMovieInfo, infoBox, seatPanel, summary });
    }

    // ------------------------------------------------------------
    // 2) Load the movie data (title, runtime, rating)
    // ------------------------------------------------------------
    void LoadMovie()
    {
        var t = Db.GetTable("SELECT Title, Runtime, Rating FROM Movies WHERE MoviesID = @id",
            new SqlParameter("@id", movieId));

        var row = t.Rows[0];
        lblTitle.Text = row["Title"] + " — Book Tickets";
        lblMovieInfo.Text = row["Runtime"] + " min\r\n★ " + row["Rating"] + " / 10";
    }

    // ------------------------------------------------------------
    // 3) Load the showtimes of this movie and show them as buttons
    // ------------------------------------------------------------
    void LoadShowtimes()
    {
        var showtimes = Db.GetTable(@"
            SELECT s.ShowtimeID, s.HallID, s.StartTime, s.Price,
                   h.HallName, h.HallType, c.Name AS CinemaName, c.City
            FROM Showtimes s
            JOIN Halls h   ON h.HallID = s.HallID
            JOIN Cinemas c ON c.CinemaID = h.CinemaID
            WHERE s.MoviesID = @id
            ORDER BY s.StartTime",
            new SqlParameter("@id", movieId));

        foreach (DataRow row in showtimes.Rows)
        {
            var btn = new Button();
            btn.Text = ((DateTime)row["StartTime"]).ToString("dd/MM HH:mm");
            btn.Size = new Size(95, 28);
            btn.FlatStyle = FlatStyle.Flat;
            btn.ForeColor = purple;
            btn.Tag = row;                       // keep the row inside the button
            btn.Click += (s, e) => ChooseShowtime((DataRow)btn.Tag);
            showtimePanel.Controls.Add(btn);
        }

        // choose the first showtime automatically
        if (showtimes.Rows.Count > 0)
            ChooseShowtime(showtimes.Rows[0]);
        else
            lblInfo.Text = "No showtimes for this movie.";
    }

    void ChooseShowtime(DataRow row)
    {
        showtimeId = (int)row["ShowtimeID"];
        hallId = (int)row["HallID"];
        price = (decimal)row["Price"];

        lblInfo.Text = "Branch: " + row["City"] + " — " + row["CinemaName"] +
                       "     Hall: " + row["HallName"] + " (" + row["HallType"] + ")" +
                       "     Date: " + ((DateTime)row["StartTime"]).ToString("ddd dd MMM yyyy");

        // colour the selected showtime button
        foreach (Button b in showtimePanel.Controls)
        {
            bool isThis = ((int)((DataRow)b.Tag)["ShowtimeID"]) == showtimeId;
            b.BackColor = isThis ? purple : Color.White;
            b.ForeColor = isThis ? Color.White : purple;
        }

        LoadSeats();
    }

    // ------------------------------------------------------------
    // 4) Draw the seats (green = free, red = booked, blue = selected)
    // ------------------------------------------------------------
    void LoadSeats()
    {
        seatPanel.Controls.Clear();
        selectedSeats.Clear();
        seatNames.Clear();

        // screen label
        var lblScreen = new Label();
        lblScreen.Text = "SCREEN";
        lblScreen.TextAlign = ContentAlignment.MiddleCenter;
        lblScreen.BackColor = Color.LightGray;
        lblScreen.Location = new Point(90, 10);
        lblScreen.Size = new Size(340, 20);
        seatPanel.Controls.Add(lblScreen);

        // all seats of the hall
        var seats = Db.GetTable(
            "SELECT SeatID, RowLabel, SeatNumber FROM Seats WHERE HallID = @h ORDER BY RowLabel, SeatNumber",
            new SqlParameter("@h", hallId));

        // seats already booked for this showtime
        var tickets = Db.GetTable("SELECT SeatID FROM Tickets WHERE ShowtimeID = @s",
            new SqlParameter("@s", showtimeId));

        var bookedIds = new HashSet<int>();
        foreach (DataRow t in tickets.Rows)
            bookedIds.Add((int)t["SeatID"]);

        foreach (DataRow row in seats.Rows)
        {
            int seatId = (int)row["SeatID"];
            string rowLabel = row["RowLabel"].ToString().Trim();
            int number = (int)row["SeatNumber"];
            int rowIndex = rowLabel[0] - 'A';          // A=0, B=1, C=2 ...

            seatNames[seatId] = rowLabel + number;

            // write the row letter in front of the first seat of each row
            if (number == 1)
            {
                var lblRow = new Label();
                lblRow.Text = rowLabel;
                lblRow.Location = new Point(15, 45 + rowIndex * 38 + 5);
                lblRow.AutoSize = true;
                seatPanel.Controls.Add(lblRow);
            }

            var btn = new Button();
            btn.Text = number.ToString();
            btn.Size = new Size(34, 30);
            btn.Location = new Point(40 + (number - 1) * 46, 45 + rowIndex * 38);
            btn.FlatStyle = FlatStyle.Flat;
            btn.Font = new Font("Segoe UI", 8);
            btn.Tag = seatId;

            if (bookedIds.Contains(seatId))
            {
                btn.BackColor = bookedColor;
                btn.ForeColor = Color.White;
                btn.Enabled = false;                   // cannot click a booked seat
            }
            else
            {
                btn.BackColor = freeColor;
                btn.Click += Seat_Click;
            }

            seatPanel.Controls.Add(btn);
        }

        // legend
        AddLegend("Available", freeColor, 40);
        AddLegend("Booked", bookedColor, 150);
        AddLegend("Selected", selectedColor, 250);

        UpdateSummary();
    }

    void AddLegend(string text, Color color, int x)
    {
        var box = new Panel();
        box.BackColor = color;
        box.Size = new Size(16, 16);
        box.Location = new Point(x, 340);

        var lbl = new Label();
        lbl.Text = text;
        lbl.AutoSize = true;
        lbl.Location = new Point(x + 20, 340);

        seatPanel.Controls.Add(box);
        seatPanel.Controls.Add(lbl);
    }

    // user clicks a free seat -> select / unselect it
    void Seat_Click(object sender, EventArgs e)
    {
        var btn = (Button)sender;
        int seatId = (int)btn.Tag;

        if (selectedSeats.ContainsKey(seatId))
        {
            selectedSeats.Remove(seatId);
            btn.BackColor = freeColor;
            btn.ForeColor = Color.Black;
        }
        else
        {
            selectedSeats[seatId] = seatNames[seatId];
            btn.BackColor = selectedColor;
            btn.ForeColor = Color.White;
        }

        UpdateSummary();
    }

    // ------------------------------------------------------------
    // 5) Update the Booking Summary box
    // ------------------------------------------------------------
    decimal GetTotal()
    {
        if (selectedSeats.Count == 0) return 0;
        return selectedSeats.Count * price + ServiceFee;
    }

    void UpdateSummary()
    {
        lblSeats.Text = "Seats: " + string.Join(", ", selectedSeats.Values);
        lblTickets.Text = "Tickets (" + selectedSeats.Count + "): " + selectedSeats.Count + " x " + price.ToString("0");
        lblFee.Text = "Service fee: " + (selectedSeats.Count == 0 ? 0 : ServiceFee).ToString("0") + " EGP";
        lblTotal.Text = "Total: " + GetTotal().ToString("0") + " EGP";
    }

    // ------------------------------------------------------------
    // 6) Confirm booking: save Booking + Tickets + Payment
    //    (inside ONE transaction: either everything is saved or nothing)
    // ------------------------------------------------------------
    void btnConfirm_Click(object sender, EventArgs e)
    {
        if (selectedSeats.Count == 0)
        {
            MessageBox.Show("Please select at least one seat.");
            return;
        }

        using var con = new SqlConnection(Db.ConnectionString);
        con.Open();
        using var tran = con.BeginTransaction();

        try
        {
            // a) the booking
            var cmdBooking = new SqlCommand(
                "INSERT INTO Bookings (CustomerID, ShowtimeID) OUTPUT INSERTED.BookingID VALUES (@c, @s)",
                con, tran);
            cmdBooking.Parameters.AddWithValue("@c", Session.CustomerId);
            cmdBooking.Parameters.AddWithValue("@s", showtimeId);
            int bookingId = (int)cmdBooking.ExecuteScalar();

            // b) one ticket for each selected seat
            foreach (int seatId in selectedSeats.Keys)
            {
                var cmdTicket = new SqlCommand(
                    "INSERT INTO Tickets (BookingID, SeatID, ShowtimeID, Price) VALUES (@b, @seat, @s, @p)",
                    con, tran);
                cmdTicket.Parameters.AddWithValue("@b", bookingId);
                cmdTicket.Parameters.AddWithValue("@seat", seatId);
                cmdTicket.Parameters.AddWithValue("@s", showtimeId);
                cmdTicket.Parameters.AddWithValue("@p", price);
                cmdTicket.ExecuteNonQuery();
            }

            // c) the payment
            var cmdPay = new SqlCommand(
                "INSERT INTO Payments (BookingID, Amount, Method) VALUES (@b, @a, @m)",
                con, tran);
            cmdPay.Parameters.AddWithValue("@b", bookingId);
            cmdPay.Parameters.AddWithValue("@a", GetTotal());
            cmdPay.Parameters.AddWithValue("@m", rdoCard.Checked ? "Card" : "Cash");
            cmdPay.ExecuteNonQuery();

            tran.Commit();
            MessageBox.Show("Booking confirmed! Booking number: " + bookingId);
        }
        catch (SqlException ex)
        {
            tran.Rollback();

            // 2627 / 2601 = duplicate key -> somebody booked the same seat before us
            if (ex.Number == 2627 || ex.Number == 2601)
                MessageBox.Show("Sorry, one of the seats was just booked by someone else.");
            else
                MessageBox.Show("Database error: " + ex.Message);
        }

        LoadSeats();   // refresh: the seats we booked now appear red
    }
}
