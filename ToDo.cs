using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


 public static class ToDo
    {
        public static void TodoMenu(string connStr, int userId)
        {
            while (true)
            {
                Console.WriteLine("\n=== Todo Menu ===");
                Console.WriteLine("1. View Todos");
                Console.WriteLine("2. Add Todo");
                Console.WriteLine("3. Complete Todo");
                Console.WriteLine("4. Delete Todo");
                Console.WriteLine("5. Logout");
                Console.Write("Choose an option: ");
                string choice = Console.ReadLine();

                if (choice == "1")
                    ViewTodos(connStr, userId);
                else if (choice == "2")
                    AddTodo(connStr, userId);
                else if (choice == "3")
                    CompleteTodo(connStr, userId);
                else if (choice == "4")
                    DeleteTodo(connStr, userId);
                else if (choice == "5")
                    break;
                else
                    Console.WriteLine("Invalid choice!");
            }
        }

        static List<int> ViewTodos(string connStr, int userId)
        {
            // My list of todo Ids to map display numbers to database Ids
            var todoIds = new List<int>();

            // Connect to my SQL Server DataBase
            using var conn = new SqlConnection(connStr);
            conn.Open();

            // SQL query that orders todos by their Id, first added first listed
            string sql = "SELECT Id, Title, Completed FROM Todos WHERE UserId=@uid ORDER BY Id";
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@uid", userId);

            // Start reader to read data from database row by row based on query
            using var reader = cmd.ExecuteReader();
            Console.WriteLine("\n--- Your Todos ---");

            int displayNumber = 1;
            while (reader.Read())
            {
                 // Display number for users personal list (not database Id) 
                int id = reader.GetInt32(0);
                // Get title and completed status from database
                string title = reader.GetString(1);
                bool completed = reader.GetBoolean(2);

                string status; 

            if (completed)
            {
                status = "[X]";
            }
            else
            {
                status = "[ ]";
            }

                Console.WriteLine($"{displayNumber}: {status} {title}");

                todoIds.Add(id);
                displayNumber++;
            }

        // Update or add the list of todo Ids
        return todoIds;
        }
        static void AddTodo(string connStr, int userId)
        {
            // Prompt user for todo title
            Console.Write("Enter todo title: ");
            string title = Console.ReadLine();

            // COnnect to database
            using var conn = new SqlConnection(connStr);
            conn.Open();

            // SQL query to insert new todo
            string sql = "INSERT INTO Todos (UserId, Title) VALUES (@uid, @title)";
            using var cmd = new SqlCommand(sql, conn);
            // This user is set to USerId from login/registration
            cmd.Parameters.AddWithValue("@uid", userId);
            // Title from user input
            cmd.Parameters.AddWithValue("@title", title);

        // Execute the insert command and return number of rows affected
        int rows = cmd.ExecuteNonQuery();
            Console.WriteLine(rows > 0 ? "Todo added! OK" : "Failed to add todo! NOK");
        }
        static void CompleteTodo(string connStr, int userId)
        {
            // Get list of todo Ids
            var todoIds = ViewTodos(connStr, userId);
            if (todoIds.Count == 0)
            {
                Console.WriteLine("No todos found!");
                return;
            }

            Console.Write("Enter the number of the todo to mark as completed: ");
            if (!int.TryParse(Console.ReadLine(), out int number) || number < 1 || number > todoIds.Count)
            {
                Console.WriteLine("Invalid number!");
                return;
            }

            int todoId = todoIds[number - 1]; // map display number to database Id

            using var conn = new SqlConnection(connStr);
            conn.Open();

            string sql = "UPDATE Todos SET Completed = 1 WHERE Id = @id AND UserId = @uid";
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", todoId);
            cmd.Parameters.AddWithValue("@uid", userId);

            int rows = cmd.ExecuteNonQuery();
            Console.WriteLine(rows > 0 ? "Todo marked as completed! OK" : "Todo not found! NOK");
        }
        static void DeleteTodo(string connStr, int userId)
        {
            var todoIds = ViewTodos(connStr, userId);
            if (todoIds.Count == 0)
            {
                Console.WriteLine("No todos found!");
                return;
            }

            Console.Write("Enter the number of the todo to delete: ");
            if (!int.TryParse(Console.ReadLine(), out int number) || number < 1 || number > todoIds.Count)
            {
                Console.WriteLine("Invalid number!");
                return;
            }

            int todoId = todoIds[number - 1]; // map display number to database Id

            using var conn = new SqlConnection(connStr);
            conn.Open();

            string sql = "DELETE FROM Todos WHERE Id = @id AND UserId = @uid";
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", todoId);
            cmd.Parameters.AddWithValue("@uid", userId);

            int rows = cmd.ExecuteNonQuery();
            Console.WriteLine(rows > 0 ? "Todo deleted! OK" : "Todo not found! NOK");
        }
    }

