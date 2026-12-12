namespace HW13
{
    class Play : IDisposable
    {
        private bool isDisposed = false;

        public string Title { get; set; }
        public string Author { get; set; }
        public string Genre { get; set; }
        public int Year { get; set; }

        public Play(string title, string author, string genre, int year)
        {
            Title = title;
            Author = author;
            Genre = genre;
            Year = year;
        }

        public override string ToString()
        {
            return "П'єса \"" + Title + "\", автор: " + Author + ", жанр: " + Genre + ", рік: " + Year;
        }

        private void Cleaning(bool disposing)
        {
            if (!isDisposed)
            {
                if (disposing)
                    Console.WriteLine("Dispose: " + Title);
                else
                    Console.WriteLine("Деструктор: " + Title);
                isDisposed = true;
            }
        }

        public void Dispose()
        {
            Cleaning(true);
            GC.SuppressFinalize(this);
        }

        ~Play()
        {
            Cleaning(false);
        }
    }

    enum StoreType
    {
        Food,
        Household,
        Clothes,
        Footwear
    }

    class Store : IDisposable
    {
        private bool isDisposed = false;

        public string Name { get; set; }
        public string Address { get; set; }
        public StoreType Type { get; set; }

        public Store(string name, string address, StoreType type)
        {
            Name = name;
            Address = address;
            Type = type;
        }

        public override string ToString()
        {
            return "Магазин \"" + Name + "\", адреса: " + Address + ", тип: " + Type;
        }

        private void Cleaning(bool disposing)
        {
            if (!isDisposed)
            {
                if (disposing)
                    Console.WriteLine("Dispose: " + Name);
                else
                    Console.WriteLine("Деструктор: " + Name);
                isDisposed = true;
            }
        }

        public void Dispose()
        {
            Cleaning(true);
            GC.SuppressFinalize(this);
        }

        ~Store()
        {
            Cleaning(false);
        }
    }

    internal class Program
    {
        static void CreatePlays()
        {
            for (int i = 1; i <= 3; i++)
            {
                Play play = new Play("П'єса " + i, "Автор " + i, "Драма", 2000 + i);
                Console.WriteLine(play);
            }
        }

        static void CreateStores()
        {
            for (int i = 1; i <= 3; i++)
            {
                Store store = new Store("Магазин " + i, "вул. Тестова, " + i, StoreType.Food);
                Console.WriteLine(store);
            }
        }

        static void Main(string[] args)
        {
            // N1
            Console.WriteLine("=== Завдання 1 ===");
            Play play = new Play("Наталка Полтавка", "Котляревський Іван Петрович", "Комедія", 1819);
            Console.WriteLine(play);
            play.Genre = "Драма";
            Console.WriteLine(play);

            CreatePlays();
            GC.Collect();
            GC.WaitForPendingFinalizers();

            // N2
            Console.WriteLine();
            Console.WriteLine("=== Завдання 2 ===");
            Store store = new Store("Сільпо", "м. Одеса, вул. Дерибасівська, 10", StoreType.Food);
            Console.WriteLine(store);
            store.Type = StoreType.Household;
            Console.WriteLine(store);
            store.Dispose();

            // N3
            Console.WriteLine();
            Console.WriteLine("=== Завдання 3 ===");
            play.Dispose();
            using (Play drama = new Play("Лісова пісня", "Українка Леся", "Драма", 1911))
            {
                Console.WriteLine(drama);
            }

            CreateStores();
            GC.Collect();
            GC.WaitForPendingFinalizers();
        }
    }
}
