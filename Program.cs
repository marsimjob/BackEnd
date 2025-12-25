using Microsoft.Data.SqlClient;

class Program
{
    static void Main()
    {
        string connectionString = "Server=localhost\\SQLEXPRESS;Database=MyFirstApp;Trusted_Connection=True;TrustServerCertificate=True;";

        Console.WriteLine("=== Welcome ===");
        Console.WriteLine("1. Login");
        Console.WriteLine("2. Register");
        Console.Write("Choose an option: ");
        string choice = Console.ReadLine();

        int? userId = null;

        if (choice == "1")
            userId = Login(connectionString);
        else if (choice == "2")
            userId = Register(connectionString);
        else
            Console.WriteLine("Invalid choice!");

        if (userId != null)
            ToDo.TodoMenu(connectionString, userId.Value);

        Console.WriteLine("Press any key to exit...");
        Console.ReadKey();
    }

    static int? Login(string connStr)
    {
        Console.Write("Username: ");
        string username = Console.ReadLine();

        Console.Write("Password: ");
        string password = Console.ReadLine();

        using var conn = new SqlConnection(connStr);
        conn.Open();

        string sql = "SELECT Id FROM Users WHERE Username=@u AND PasswordHash=@p";
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@u", username);
        cmd.Parameters.AddWithValue("@p", password);

        var result = cmd.ExecuteScalar();
        if (result != null)
        {
            Console.WriteLine("Login successful! ✅");
            return (int)result; // return UserId
        }
        else
        {
            Console.WriteLine("Invalid username or password ❌");
            return null;
        }
    }

    static int? Register(string connStr)
    {
        Console.Write("Choose a username: ");
        string username = Console.ReadLine();

        Console.Write("Enter your email: ");
        string email = Console.ReadLine();

        Console.Write("Choose a password: ");
        string password = Console.ReadLine();

        using var conn = new SqlConnection(connStr);
        conn.Open();

        string sql = "INSERT INTO Users (Username, Email, PasswordHash) OUTPUT INSERTED.Id VALUES (@u, @e, @p)";
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@u", username);
        cmd.Parameters.AddWithValue("@e", email);
        cmd.Parameters.AddWithValue("@p", password);

        try
        {
            int userId = (int)cmd.ExecuteScalar();
            Console.WriteLine("Registration successful! ✅");
            return userId;
        }
        catch (SqlException ex)
        {
            if (ex.Number == 2627)
                Console.WriteLine("Username already exists! ❌");
            else
                Console.WriteLine("SQL Error: " + ex.Message);
            return null;
        }
    }
}