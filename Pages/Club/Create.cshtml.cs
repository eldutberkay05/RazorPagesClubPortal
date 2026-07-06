using System;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

namespace RazorClubPortal.Pages.Club
{
    public class CreateModel : PageModel
    {
        public club club = new club();

        public string errorMessage = "";
        public string successMessage = "";

        public void OnGet()
        {
        }

        public void OnPost()
        {
            club.ClubName = Request.Form["ClubName"];
            club.Description = Request.Form["Description"];

            if (string.IsNullOrEmpty(club.ClubName))
            {
                errorMessage = "Kulüp adı zorunludur";
                return;
            }

            try
            {
                string connectionString =
                    "Server=.\\SQLEXPRESS;Database=ClubDb;Trusted_Connection=True;TrustServerCertificate=True;";

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string sql = "INSERT INTO Clubs(ClubName,Description) VALUES(@ClubName,@Description)";

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@ClubName", club.ClubName);
                        command.Parameters.AddWithValue("@Description", string.IsNullOrEmpty(club.Description) ? DBNull.Value : club.Description);

                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return;
            }

            successMessage = "Kulüp başarıyla eklendi";
            Response.Redirect("/Clubs/Index");
        }
    }
}
