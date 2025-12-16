using Microsoft.Data.SqlClient;
using System.Data;

namespace PizzaMizzaApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            SqlConnection connection = new SqlConnection(
                "Server=DESKTOP-4SJQ49B\\SQLEXPRESS;Database=PizzaMizza;Trusted_Connection=True;TrustServerCertificate=True;"
            );

            connection.Open();

        start:
            Console.Clear();
            Console.WriteLine(" PizzaMizza");
            Console.WriteLine("1. Pizzalara bax");
            Console.WriteLine("2. Pizza elave et");
            Console.WriteLine("3. Pizza sil");
            Console.WriteLine("4. Çıxış");
            Console.Write("Seçim edin: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Console.Clear();
                    ShowAllPizzas(connection);
                    Console.ReadKey();
                    goto start;

                case "2":
                    Console.Clear();
                    AddPizza(connection);
                    Console.ReadKey();
                    goto start;

                case "3":
                    Console.Clear();
                    ShowAllPizzas(connection);
                    DeletePizza(connection);
                    Console.ReadKey();
                    goto start;

                case "4":
                    Console.WriteLine("Nus Olsun !");
                    return;

                default:
                    goto start;
            }
        }

        // Butun pizzalar
        static void ShowAllPizzas(SqlConnection connection)
        {
            SqlCommand all = new SqlCommand("SELECT * FROM Pizzas", connection);
            SqlDataReader reader = all.ExecuteReader();

            if (!reader.HasRows)
            {
                Console.WriteLine("Pizza yoxdur.");
                reader.Close();
                return;
            }

            while (reader.Read())
            {
                Console.WriteLine($"{reader["Id"]}. {reader["Name"]} | Price: {reader["Price"]}$ | Ingredients: {reader["Ingredients"]}");
            }

            reader.Close();
        }

        //Add methodu
        static void AddPizza(SqlConnection connection)
        {
        name:
            Console.Write("Pizza adı: ");
            string name = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(name))
            {
                Console.WriteLine(" Ad boş ola bilməz!");
                goto name;
            }

        price:
            Console.Write("Qiymet: ");
            if (!decimal.TryParse(Console.ReadLine(), out decimal price) || price <= 0)
            {
                Console.WriteLine(" Qiymet 0-dan böyük olmalıdır!");
                goto price;
            }

        ingredients:
            Console.Write("Nece ingredient: ");
            if (!int.TryParse(Console.ReadLine(), out int ingredients) || ingredients <= 0)
            {
                Console.WriteLine("Ingredient sayi musbet olmalıdır!");
                goto ingredients;
            }

            SqlCommand all = new SqlCommand(
                "INSERT INTO Pizzas (Name, Price, Ingredients) VALUES (@n, @p, @i)",
                connection
            );

            all.Parameters.AddWithValue("@n", name);
            all.Parameters.AddWithValue("@p", price);
            all.Parameters.AddWithValue("@i", ingredients);

            all.ExecuteNonQuery();
            Console.WriteLine(" Pizza elave olundu!");
        }

        // Delete methodu
        static void DeletePizza(SqlConnection connection)
        {
            Console.Write("Silinecek pizzanin Id-si: ");
            int id = int.Parse(Console.ReadLine());

            SqlCommand all = new SqlCommand("DELETE FROM Pizzas WHERE Id=@id", connection);
            all.Parameters.AddWithValue("@id", id);

            int result = all.ExecuteNonQuery();

            Console.WriteLine(result == 0
                ? " Pizza tapilmadi"
                : "Pizza silindi");
        }
    }
}
