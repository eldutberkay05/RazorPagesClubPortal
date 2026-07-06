using System;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Data.SqlClient;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();

// Configure Session support
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(20);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});
builder.Services.AddHttpContextAccessor();

var app = builder.Build();

// Database Automatic Initialization
var connectionString = app.Configuration.GetConnectionString("DefaultConnection") ?? "";
if (!string.IsNullOrEmpty(connectionString))
{
    try
    {
        // 1. Try to connect to master to check/create ClubDb
        var masterConnString = connectionString.Replace("Database=ClubDb", "Database=master");
        using (var masterConn = new SqlConnection(masterConnString))
        {
            masterConn.Open();
            using (var cmd = new SqlCommand("IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = N'ClubDb') CREATE DATABASE [ClubDb]", masterConn))
            {
                cmd.ExecuteNonQuery();
            }
        }

        // 2. Connect to ClubDb and verify tables
        using (var conn = new SqlConnection(connectionString))
        {
            conn.Open();

            string createClubsTable = @"
                IF OBJECT_ID('Clubs', 'U') IS NULL
                BEGIN
                    CREATE TABLE Clubs (
                        Id INT IDENTITY(1,1) PRIMARY KEY,
                        ClubName NVARCHAR(150) NOT NULL,
                        Description NVARCHAR(MAX) NULL
                    );

                    INSERT INTO Clubs (ClubName, Description) VALUES
                    (N'Yazılım ve Yapay Zeka Kulübü', N'Bilgisayar mühendisliği, kodlama ve yapay zeka alanında çalışmalar yapar.'),
                    (N'Müzik ve Sanat Kulübü', N'Akustik dinletiler, koro çalışmaları ve tiyatro sanatı üzerine odaklanır.'),
                    (N'Girişimcilik ve İnovasyon', N'Yeni start-up fikirleri, network edinme ve inovasyon workshopları düzenler.'),
                    (N'Spor ve Sağlıklı Yaşam', N'Voleybol, basketbol ve doğa yürüyüşü etkinlikleri gerçekleştirir.');
                END";

            using (var cmd = new SqlCommand(createClubsTable, conn))
            {
                cmd.ExecuteNonQuery();
            }

            string createMembersTable = @"
                IF OBJECT_ID('Members', 'U') IS NULL
                BEGIN
                    CREATE TABLE Members (
                        Id INT IDENTITY(1,1) PRIMARY KEY,
                        FullName NVARCHAR(150) NOT NULL,
                        Email NVARCHAR(150) NOT NULL,
                        ClubID INT NOT NULL,
                        CONSTRAINT FK_Members_Clubs FOREIGN KEY (ClubID) REFERENCES Clubs(Id) ON DELETE CASCADE
                    );

                    DECLARE @Club1 INT, @Club2 INT;
                    SELECT TOP 1 @Club1 = Id FROM Clubs WHERE ClubName = N'Yazılım ve Yapay Zeka Kulübü';
                    SELECT TOP 1 @Club2 = Id FROM Clubs WHERE ClubName = N'Müzik ve Sanat Kulübü';

                    IF @Club1 IS NOT NULL AND @Club2 IS NOT NULL
                    BEGIN
                        INSERT INTO Members (FullName, Email, ClubID) VALUES
                        (N'Ahmet Yılmaz', N'ahmet@gmail.com', @Club1),
                        (N'Ayşe Kaya', N'ayse@gmail.com', @Club1),
                        (N'Mehmet Demir', N'mehmet@gmail.com', @Club2),
                        (N'Elif Şahin', N'elif@gmail.com', @Club2);
                    END
                END";

            using (var cmd = new SqlCommand(createMembersTable, conn))
            {
                cmd.ExecuteNonQuery();
            }
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine("Database Auto-Init Failed: " + ex.Message);
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

// Enable session
app.UseSession();

app.UseAuthorization();

// Session Authentication Check Middleware
app.Use(async (context, next) =>
{
    var path = context.Request.Path.Value?.ToLower() ?? "";
    
    // Allow static files, home, privacy, login and logout
    if (path == "/" || 
        path == "/index" || 
        path == "/privacy" || 
        path == "/account/login" || 
        path == "/account/logout" ||
        path.StartsWith("/css/") || 
        path.StartsWith("/js/") || 
        path.StartsWith("/lib/") || 
        path.StartsWith("/_content/") ||
        path.Contains("razorclubportal.styles.css") ||
        path == "/error")
    {
        await next();
        return;
    }
    
    // Redirect to login if user is not authenticated
    var userRole = context.Session.GetString("UserRole");
    if (string.IsNullOrEmpty(userRole))
    {
        context.Response.Redirect("/Account/Login");
        return;
    }
    
    // Role-based authorization: User role can only access Clubs list and Member Create page (registration)
    if (userRole.Equals("User", StringComparison.OrdinalIgnoreCase))
    {
        if (path != "/clubs/index" && path != "/members/create")
        {
            context.Response.Redirect("/Clubs/Index");
            return;
        }
    }
    
    await next();
});

app.MapStaticAssets();
app.MapRazorPages().WithStaticAssets();

app.Run();
