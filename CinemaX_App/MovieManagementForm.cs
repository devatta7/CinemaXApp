using System.Data;
using Microsoft.Data.SqlClient;

namespace CinemaX;

// Basic movie maintenance screen. Only staff and admins can open it from MoviesForm.
public class MovieManagementForm : Form
{
    readonly DataGridView grid = new();
    readonly TextBox txtTitle = new();
    readonly TextBox txtOverview = new();
    readonly TextBox txtRuntime = new();
    readonly TextBox txtRating = new();
    readonly DateTimePicker dateRelease = new();
    int selectedMovieId;

    public MovieManagementForm()
    {
        Text = "🛠️ CinemaX - Manage Movies";
        ClientSize = new Size(850, 560);
        StartPosition = FormStartPosition.CenterParent;
        MinimumSize = new Size(700, 450);

        grid.Dock = DockStyle.Top;
        grid.Height = 260;
        grid.ReadOnly = true;
        grid.AllowUserToAddRows = false;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.MultiSelect = false;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.SelectionChanged += SelectMovie;

        var fields = new TableLayoutPanel { Dock = DockStyle.Top, Height = 190, ColumnCount = 4, RowCount = 3, Padding = new Padding(10) };
        fields.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 90));
        fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        fields.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 90));
        fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        AddInput(fields, "Title", txtTitle, 0, 0);
        AddInput(fields, "Runtime (min)", txtRuntime, 0, 2);
        AddInput(fields, "Rating (0-10)", txtRating, 1, 0);
        dateRelease.Format = DateTimePickerFormat.Short;
        dateRelease.ShowCheckBox = true;
        AddInput(fields, "Release date", dateRelease, 1, 2);
        AddInput(fields, "Overview", txtOverview, 2, 0);
        fields.SetColumnSpan(txtOverview, 3);

        var buttons = new FlowLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(10) };
        buttons.Controls.Add(MakeButton("➕ Insert", InsertMovie));
        buttons.Controls.Add(MakeButton("✏️ Update", UpdateMovie));
        buttons.Controls.Add(MakeButton("🗑️ Delete", DeleteMovie));
        buttons.Controls.Add(MakeButton("🧹 Clear", (s, e) => ClearFields()));

        Controls.Add(buttons);
        Controls.Add(fields);
        Controls.Add(grid);
        LoadMovies();
    }

    static void AddInput(TableLayoutPanel panel, string label, Control input, int row, int column)
    {
        var caption = new Label { Text = label, AutoSize = true, Anchor = AnchorStyles.Left };
        panel.Controls.Add(caption, column, row);
        panel.Controls.Add(input, column + 1, row);
        input.Dock = DockStyle.Fill;
    }

    static Button MakeButton(string text, EventHandler click)
    {
        var button = new Button { Text = text, Width = 110, Height = 34 };
        button.Click += click;
        return button;
    }

    void LoadMovies()
    {
        grid.DataSource = Db.GetTable("SELECT MoviesID, Title, Runtime, ReleaseDate, Rating, Overview FROM Movies ORDER BY MoviesID");
        if (grid.Columns["MoviesID"] != null) grid.Columns["MoviesID"].Visible = false;
    }

    void SelectMovie(object sender, EventArgs e)
    {
        if (grid.CurrentRow == null || grid.CurrentRow.IsNewRow) return;
        var row = grid.CurrentRow;
        selectedMovieId = Convert.ToInt32(row.Cells["MoviesID"].Value);
        txtTitle.Text = Convert.ToString(row.Cells["Title"].Value) ?? "";
        txtRuntime.Text = Convert.ToString(row.Cells["Runtime"].Value) ?? "";
        txtRating.Text = row.Cells["Rating"].Value == DBNull.Value ? "" : Convert.ToString(row.Cells["Rating"].Value);
        txtOverview.Text = row.Cells["Overview"].Value == DBNull.Value ? "" : Convert.ToString(row.Cells["Overview"].Value);
        dateRelease.Checked = row.Cells["ReleaseDate"].Value != DBNull.Value;
        if (dateRelease.Checked) dateRelease.Value = Convert.ToDateTime(row.Cells["ReleaseDate"].Value);
    }

    bool ReadFields(out int runtime, out decimal rating)
    {
        runtime = 0;
        rating = 0;
        if (string.IsNullOrWhiteSpace(txtTitle.Text) || !int.TryParse(txtRuntime.Text, out runtime) || runtime <= 0 ||
            !decimal.TryParse(txtRating.Text, out rating) || rating < 0 || rating > 10)
        {
            MessageBox.Show("Enter a title, a positive runtime, and a rating from 0 to 10.");
            return false;
        }
        return true;
    }

    SqlParameter[] MovieParameters(int runtime, decimal rating) => new[]
    {
        new SqlParameter("@title", txtTitle.Text.Trim()),
        new SqlParameter("@overview", string.IsNullOrWhiteSpace(txtOverview.Text) ? DBNull.Value : txtOverview.Text.Trim()),
        new SqlParameter("@runtime", runtime),
        new SqlParameter("@releaseDate", dateRelease.Checked ? dateRelease.Value.Date : DBNull.Value),
        new SqlParameter("@rating", rating)
    };

    void InsertMovie(object sender, EventArgs e)
    {
        if (!ReadFields(out int runtime, out decimal rating)) return;
        try
        {
            Db.Execute("INSERT INTO Movies (Title, Overview, Runtime, ReleaseDate, Rating) VALUES (@title, @overview, @runtime, @releaseDate, @rating)", MovieParameters(runtime, rating));
            LoadMovies(); ClearFields();
            MessageBox.Show("Movie inserted.");
        }
        catch (Exception ex) { MessageBox.Show("Could not insert movie: " + ex.Message); }
    }

    void UpdateMovie(object sender, EventArgs e)
    {
        if (selectedMovieId == 0) { MessageBox.Show("Select a movie first."); return; }
        if (!ReadFields(out int runtime, out decimal rating)) return;
        try
        {
            var parameters = MovieParameters(runtime, rating).ToList();
            parameters.Add(new SqlParameter("@id", selectedMovieId));
            Db.Execute("UPDATE Movies SET Title=@title, Overview=@overview, Runtime=@runtime, ReleaseDate=@releaseDate, Rating=@rating WHERE MoviesID=@id", parameters.ToArray());
            LoadMovies(); ClearFields();
            MessageBox.Show("Movie updated.");
        }
        catch (Exception ex) { MessageBox.Show("Could not update movie: " + ex.Message); }
    }

    void DeleteMovie(object sender, EventArgs e)
    {
        if (selectedMovieId == 0) { MessageBox.Show("Select a movie first."); return; }
        if (MessageBox.Show("Delete this movie?", "Confirm delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
        try
        {
            Db.Execute("DELETE FROM Movies WHERE MoviesID=@id", new SqlParameter("@id", selectedMovieId));
            LoadMovies(); ClearFields();
            MessageBox.Show("Movie deleted.");
        }
        catch (Exception ex) { MessageBox.Show("Could not delete movie. It may be linked to showtimes or bookings. " + ex.Message); }
    }

    void ClearFields()
    {
        selectedMovieId = 0;
        txtTitle.Clear(); txtOverview.Clear(); txtRuntime.Clear(); txtRating.Clear();
        dateRelease.Checked = false;
        grid.ClearSelection();
    }
}
