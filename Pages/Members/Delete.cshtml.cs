using System;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

namespace RazorClubPortal.Pages.Members
{
    public class DeleteModel : PageModel
    {
        public void OnGet()
        {
            string connectionString =
                "Server=.\\SQLEXPRESS;Database=ClubDb;Trusted_Connection=True;TrustServerCertificate=True;";

            string ID = Request.Query["ID"];

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string sql = "DELETE FROM Members WHERE ID=@ID";

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@ID", ID);
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error deleting member: " + ex.Message);
            }

            Response.Redirect("/Members/Index");
        }
    }
}
