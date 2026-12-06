using Microsoft.Data.SqlClient;



namespace Netflix_Projekt_2sem
{
    public class UserSeriesRepository
    {
        private readonly string connectionString;

        public UserSeriesRepository(IConfiguration configuration)
        {
            connectionString =
                configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException(
                    "Connection string blev ikke fundet.");
        }

        // Tilføj en serie til brugerens profil
        public void AddSeries(int userId, int seriesId)
        {
            string query = @"
                INSERT INTO UserSeries (UserId, SeriesId, Status)
                VALUES (@UserId, @SeriesId, 'WantToWatch')";

            using (SqlConnection connection =
                   new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@UserId", userId);
                command.Parameters.AddWithValue("@SeriesId", seriesId);

                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        // Hent brugerens serier efter status
        public List<Series> GetSeriesByStatus(int userId, string status)
        {
            List<Series> seriesList = new List<Series>();

            string query = @"
        SELECT
            s.SeriesId,
            s.Title,
            s.Description,
            s.ReleaseYear,
            s.Image
        FROM UserSeries us
        INNER JOIN Series s ON us.SeriesId = s.SeriesId
        WHERE us.UserId = @UserId
        AND us.Status = @Status";

            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@UserId", userId);
                command.Parameters.AddWithValue("@Status", status);

                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Series series = new Series
                        {
                            SeriesId = reader.GetInt32(0),
                            Title = reader.GetString(1),
                            Description = reader.IsDBNull(2) ? "" : reader.GetString(2),
                            ReleaseYear = reader.GetDateTime(3),
                            Image = reader.IsDBNull(4) ? null : reader.GetString(4)
                        };

                        seriesList.Add(series);
                    }
                }
            }

            return seriesList;
        }
        // Ændr status på en serie
        public void UpdateStatus(int userId, int seriesId, string status)
        {
            string query = @"
                UPDATE UserSeries
                SET Status = @Status
                WHERE UserId = @UserId
                AND SeriesId = @SeriesId";

            using (SqlConnection connection =
                   new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@UserId", userId);
                command.Parameters.AddWithValue("@SeriesId", seriesId);
                command.Parameters.AddWithValue("@Status", status);

                connection.Open();
                command.ExecuteNonQuery();
            }
        }
    }
}
