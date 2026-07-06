using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

namespace RazorClubPortal.Pages.Reports
{
    public class IndexModel : PageModel
    {
        public int TotalClubs { get; set; } = 0;
        public int TotalMembers { get; set; } = 0;
        public double AvgMembersPerClub { get; set; } = 0.0;
        
        public List<ClubStats> ClubChartData { get; set; } = new();
        public List<JoinedRecord> JoinedGridData { get; set; } = new();

        public class ClubStats
        {
            public string ClubName { get; set; } = string.Empty;
            public int MemberCount { get; set; }
        }

        public class JoinedRecord
        {
            public int MemberId { get; set; }
            public string MemberName { get; set; } = string.Empty;
            public string MemberEmail { get; set; } = string.Empty;
            public string ClubName { get; set; } = string.Empty;
        }

        public void OnGet()
        {
            string connectionString =
                "Server=.\\SQLEXPRESS;Database=ClubDb;Trusted_Connection=True;TrustServerCertificate=True;";

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    // Total Clubs
                    using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Clubs", connection))
                    {
                        TotalClubs = (int)cmd.ExecuteScalar();
                    }

                    // Total Members
                    using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Members", connection))
                    {
                        TotalMembers = (int)cmd.ExecuteScalar();
                    }

                    // Avg members per club
                    AvgMembersPerClub = TotalClubs > 0 ? Math.Round((double)TotalMembers / TotalClubs, 1) : 0.0;

                    // Club chart data
                    string chartSql = "SELECT c.ClubName, COUNT(m.Id) " +
                                     "FROM Clubs c " +
                                     "LEFT JOIN Members m ON c.Id = m.ClubID " +
                                     "GROUP BY c.ClubName";
                    using (SqlCommand cmd = new SqlCommand(chartSql, connection))
                    {
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                ClubChartData.Add(new ClubStats
                                {
                                    ClubName = reader.GetString(0),
                                    MemberCount = reader.GetInt32(1)
                                });
                            }
                        }
                    }

                    // Joined Grid Data
                    string gridSql = "SELECT m.Id, m.FullName, m.Email, c.ClubName " +
                                    "FROM Members m " +
                                    "LEFT JOIN Clubs c ON m.ClubID = c.Id";
                    using (SqlCommand cmd = new SqlCommand(gridSql, connection))
                    {
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                JoinedGridData.Add(new JoinedRecord
                                {
                                    MemberId = reader.GetInt32(0),
                                    MemberName = reader.GetString(1),
                                    MemberEmail = reader.GetString(2),
                                    ClubName = reader.IsDBNull(3) ? "Kulüpsüz" : reader.GetString(3)
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error loading reports data: " + ex.Message);
            }
        }
    }
}
