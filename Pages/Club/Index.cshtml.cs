using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

namespace RazorClubPortal.Pages.Club
{
    public class IndexModel : PageModel
    {
        public List<club> liste = new();
        
        public void OnGet()
        {
            string connectionString =
                "Server=.\\SQLEXPRESS;Database=ClubDb;Trusted_Connection=True;TrustServerCertificate=True;";

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string sql = "SELECT * FROM Clubs";

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                club club = new club();

                                club.Id = reader.GetInt32(0);
                                club.ClubName = reader.GetString(1);
                                club.Description = reader.IsDBNull(2) ? "" : reader.GetString(2);

                                liste.Add(club);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error loading clubs: " + ex.Message);
            }
        }
    }
}
