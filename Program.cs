using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

class Program
{
    static List<Movie> movies = new List<Movie>();
    static List<Customer> customers = new List<Customer>();
    static List<Ticket> tickets = new List<Ticket>();
    static List<Theater> theaters = new List<Theater>();
    static List<Screen> screens = new List<Screen>();
    static List<Showtime> showtimes = new List<Showtime>();

    static void Main()
    {
        LoadData();
        LoadSampleData();

        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== CINEMA MANAGER ===");
            Console.WriteLine("1. View Movies");
            Console.WriteLine("2. View/Add Customers");
            Console.WriteLine("3. View/Add Tickets");
            Console.WriteLine("4. View Theaters");
            Console.WriteLine("5. View Screens");
            Console.WriteLine("6. View Showtimes");
            Console.WriteLine("0. Exit");
            Console.Write("Zgjedh: ");
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1": ViewMovies(); break;
                case "2": ViewCustomers(); break;
                case "3": ViewTickets(); break;
                case "4": ViewTheaters(); break;
                case "5": ViewScreens(); break;
                case "6": ViewShowtimes(); break;
                case "0": SaveData(); return;
                default:
                    Console.WriteLine("Opsion i pavlefshëm!");
                    Console.ReadLine();
                    break;
            }
        }
    }

    // =================== LOAD SAMPLE DATA ===================
    static void LoadSampleData()
    {
        // ===== Movies =====
        List<Movie> sampleMovies = new List<Movie>
        {
            new Movie { MovieId = 1, Title = "Anabella", Genre = "Horror", Duration = 120, Rating = 8.5 },
            new Movie { MovieId = 2, Title = "Inception", Genre = "Sci-Fi", Duration = 148, Rating = 9.0 },
            new Movie { MovieId = 3, Title = "Titanic", Genre = "Romance", Duration = 195, Rating = 8.7 },
            new Movie { MovieId = 4, Title = "Avengers", Genre = "Action", Duration = 143, Rating = 8.9 },
            new Movie { MovieId = 5, Title = "The Lion King", Genre = "Animation", Duration = 88, Rating = 8.3 }
        };
        foreach (var m in sampleMovies)
            if (!movies.Exists(x => x.MovieId == m.MovieId))
                movies.Add(m);

        // ===== Theaters =====
        List<Theater> sampleTheaters = new List<Theater>
        {
            new Theater { TheaterId = 1, Name = "CineStar", Location = "Downtown" },
            new Theater { TheaterId = 2, Name = "MegaCinema", Location = "City Center" },
            new Theater { TheaterId = 3, Name = "Galaxy Cinema", Location = "Uptown" }
        };
        foreach (var t in sampleTheaters)
            if (!theaters.Exists(x => x.TheaterId == t.TheaterId))
                theaters.Add(t);

        // ===== Screens =====
        List<Screen> sampleScreens = new List<Screen>
        {
            new Screen { ScreenId = 1, TheaterId = 1, ScreenNumber = 1, Capacity = 50 },
            new Screen { ScreenId = 2, TheaterId = 1, ScreenNumber = 2, Capacity = 40 },
            new Screen { ScreenId = 3, TheaterId = 2, ScreenNumber = 1, Capacity = 60 }
        };
        foreach (var s in sampleScreens)
            if (!screens.Exists(x => x.ScreenId == s.ScreenId))
                screens.Add(s);

        // ===== Showtimes =====
        List<Showtime> sampleShowtimes = new List<Showtime>
        {
            new Showtime { ShowtimeId = 1, MovieId = 1, ScreenId = 1, DateTime = DateTime.Now.AddHours(2) },
            new Showtime { ShowtimeId = 2, MovieId = 2, ScreenId = 2, DateTime = DateTime.Now.AddHours(3) },
            new Showtime { ShowtimeId = 3, MovieId = 3, ScreenId = 3, DateTime = DateTime.Now.AddHours(4) }
        };
        foreach (var st in sampleShowtimes)
            if (!showtimes.Exists(x => x.ShowtimeId == st.ShowtimeId))
                showtimes.Add(st);

        // ===== Customers =====
        if (customers.Count == 0)
            customers.Add(new Customer { CustomerId = 1, Name = "Erza Zejnullahu", MovieId = 1, ScreenId = 1, SeatNumber = 3 });

        // ===== Tickets =====
        if (tickets.Count == 0)
            tickets.Add(new Ticket { TicketId = 1, CustomerId = 1, MovieId = 1, Price = 5.0 });
    }

    // =================== VIEW METHODS ===================
    static void ViewMovies()
    {
        Console.Clear();
        Console.WriteLine("=== MOVIES ===\n");

        if (movies.Count == 0)
            Console.WriteLine("Nuk ka filma për momentin.");
        else
            foreach (var m in movies)
                Console.WriteLine($"{m.MovieId}. {m.Title} | Genre: {m.Genre} | Duration: {m.Duration} min | Rating: {m.Rating}/10");

        Console.WriteLine("\nENTER për menu...");
        Console.ReadLine();
    }

    static void ViewCustomers()
    {
        Console.Clear();
        Console.WriteLine("=== CUSTOMERS ===\n");

        if (customers.Count == 0)
            Console.WriteLine("Nuk ka klientë për momentin.");
        else
            foreach (var c in customers)
            {
                var movie = movies.Find(m => m.MovieId == c.MovieId)?.Title ?? "Unknown";
                var screen = screens.Find(s => s.ScreenId == c.ScreenId)?.ScreenNumber ?? 0;
                Console.WriteLine($"Name: {c.Name} | Movie: {movie} | Screen#: {screen} | Seat: {c.SeatNumber}");
            }

        Console.WriteLine("\nDëshiron të shtosh një klient të ri? (Y/N)");
        string add = Console.ReadLine()?.ToUpper();
        if (add == "Y") AddCustomer();

        Console.WriteLine("\nENTER për menu...");
        Console.ReadLine();
    }

    static void AddCustomer()
    {
        try
        {
            Console.Write("Shkruaj emrin e klientit: ");
            string name = Console.ReadLine();

            Console.Write("Shkruaj Movie ID: ");
            int movieId = int.Parse(Console.ReadLine());

            Console.Write("Shkruaj Screen ID: ");
            int screenId = int.Parse(Console.ReadLine());

            Console.Write("Shkruaj Seat Number: ");
            int seatNumber = int.Parse(Console.ReadLine());

            int newId = customers.Count > 0 ? customers[^1].CustomerId + 1 : 1;

            Customer newCustomer = new Customer
            {
                CustomerId = newId,
                Name = name,
                MovieId = movieId,
                ScreenId = screenId,
                SeatNumber = seatNumber
            };

            customers.Add(newCustomer);

            Console.WriteLine("Klienti u regjistrua me sukses!");
        }
        catch
        {
            Console.WriteLine("Gabim gjatë shtimit të klientit.");
        }
    }

    static void ViewTickets()
    {
        Console.Clear();
        Console.WriteLine("=== TICKETS ===\n");

        if (tickets.Count == 0)
            Console.WriteLine("Nuk ka bileta për momentin.");
        else
            foreach (var t in tickets)
            {
                var customer = customers.Find(c => c.CustomerId == t.CustomerId)?.Name ?? "Unknown";
                var movie = movies.Find(m => m.MovieId == t.MovieId)?.Title ?? "Unknown";
                Console.WriteLine($"TicketID: {t.TicketId} | Customer: {customer} | Movie: {movie} | Price: {t.Price}€");
            }

        Console.WriteLine("\nDëshiron të shtosh një biletë të re? (Y/N)");
        string add = Console.ReadLine()?.ToUpper();
        if (add == "Y") AddTicket();

        Console.WriteLine("\nENTER për menu...");
        Console.ReadLine();
    }

    static void AddTicket()
    {
        try
        {
            Console.Write("Shkruaj Customer ID: ");
            int customerId = int.Parse(Console.ReadLine());

            Console.Write("Shkruaj Movie ID: ");
            int movieId = int.Parse(Console.ReadLine());

            Console.Write("Shkruaj Price : ");
            double price = double.Parse(Console.ReadLine());

            int newId = tickets.Count > 0 ? tickets[^1].TicketId + 1 : 1;

            Ticket newTicket = new Ticket
            {
                TicketId = newId,
                CustomerId = customerId,
                MovieId = movieId,
                Price = price
            };

            tickets.Add(newTicket);

            Console.WriteLine("Bileta u regjistrua me sukses!");
        }
        catch
        {
            Console.WriteLine("Gabim gjatë shtimit të biletës.");
        }
    }

    static void ViewTheaters()
    {
        Console.Clear();
        Console.WriteLine("=== THEATERS ===\n");

        if (theaters.Count == 0)
            Console.WriteLine("Nuk ka teatro për momentin.");
        else
            foreach (var t in theaters)
                Console.WriteLine($"{t.TheaterId}. {t.Name} | Location: {t.Location}");

        Console.WriteLine("\nENTER për menu...");
        Console.ReadLine();
    }

    static void ViewScreens()
    {
        Console.Clear();
        Console.WriteLine("=== SCREENS ===\n");

        if (screens.Count == 0)
            Console.WriteLine("Nuk ka sallë për momentin.");
        else
            foreach (var s in screens)
            {
                var theater = theaters.Find(t => t.TheaterId == s.TheaterId)?.Name ?? "Unknown";
                Console.WriteLine($"{s.ScreenId}. Theater: {theater} | Screen#: {s.ScreenNumber} | Capacity: {s.Capacity}");
            }

        Console.WriteLine("\nENTER për menu...");
        Console.ReadLine();
    }

    static void ViewShowtimes()
    {
        Console.Clear();
        Console.WriteLine("=== SHOWTIMES ===\n");

        if (showtimes.Count == 0)
            Console.WriteLine("Nuk ka shfaqje për momentin.");
        else
            foreach (var st in showtimes)
            {
                var movie = movies.Find(m => m.MovieId == st.MovieId)?.Title ?? "Unknown";
                var screen = screens.Find(s => s.ScreenId == st.ScreenId)?.ScreenNumber ?? 0;
                Console.WriteLine($"{st.ShowtimeId}. Movie: {movie} | Screen#: {screen} | Date/Time: {st.DateTime}");
            }

        Console.WriteLine("\nENTER për menu...");
        Console.ReadLine();
    }

    // =================== JSON ===================
    static void SaveData()
    {
        File.WriteAllText("movies.json", JsonSerializer.Serialize(movies));
        File.WriteAllText("customers.json", JsonSerializer.Serialize(customers));
        File.WriteAllText("tickets.json", JsonSerializer.Serialize(tickets));
        File.WriteAllText("theaters.json", JsonSerializer.Serialize(theaters));
        File.WriteAllText("screens.json", JsonSerializer.Serialize(screens));
        File.WriteAllText("showtimes.json", JsonSerializer.Serialize(showtimes));
    }

    static void LoadData()
    {
        if (File.Exists("movies.json"))
            movies = JsonSerializer.Deserialize<List<Movie>>(File.ReadAllText("movies.json")) ?? new List<Movie>();
        if (File.Exists("customers.json"))
            customers = JsonSerializer.Deserialize<List<Customer>>(File.ReadAllText("customers.json")) ?? new List<Customer>();
        if (File.Exists("tickets.json"))
            tickets = JsonSerializer.Deserialize<List<Ticket>>(File.ReadAllText("tickets.json")) ?? new List<Ticket>();
        if (File.Exists("theaters.json"))
            theaters = JsonSerializer.Deserialize<List<Theater>>(File.ReadAllText("theaters.json")) ?? new List<Theater>();
        if (File.Exists("screens.json"))
            screens = JsonSerializer.Deserialize<List<Screen>>(File.ReadAllText("screens.json")) ?? new List<Screen>();
        if (File.Exists("showtimes.json"))
            showtimes = JsonSerializer.Deserialize<List<Showtime>>(File.ReadAllText("showtimes.json")) ?? new List<Showtime>();
    }
}

