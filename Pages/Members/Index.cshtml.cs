using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using RazorClubPortal.Pages.Club;

namespace RazorClubPortal.Pages.Members
{
    public class IndexModel : PageModel
    {
        public List<member> memberList = new List<member>();

        public void OnGet()
        {
            string connectionString =
                "Server=.\\SQLEXPRESS;Database=ClubDb;Trusted_Connection=True;TrustServerCertificate=True;";

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string sql = "SELECT m.Id, m.FullName, m.Email, m.ClubID, c.ClubName " +
                                 "FROM Members m " +
                                 "LEFT JOIN Clubs c ON m.ClubID = c.Id";

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                member m = new member();

                                m.Id = reader.GetInt32(0);
                                m.FullName = reader.GetString(1);
                                m.Email = reader.GetString(2);
                                m.ClubId = reader.GetInt32(3);
                                m.Club = new club
                                {
                                    Id = m.ClubId,
                                    ClubName = reader.IsDBNull(4) ? "Kulüpsüz" : reader.GetString(4)
                                };

                                memberList.Add(m);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error loading members: " + ex.Message);
            }
        }
    }
}
