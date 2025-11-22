namespace ConsoleApp1;

class Program
{

    static List<Book> Books = new List<Book>();
    static Dictionary<int, User> Users = new Dictionary<int, User>();
    static Queue<Book> RequestQueue = new Queue<Book>();
    static Stack<Book> ReturnedBooks = new Stack<Book>();
    static HashSet<string> Genres = new HashSet<string>();

    static void Main(string[] args)
    {
        while (true)
        {
            System.Console.WriteLine("1. Add Book");
            System.Console.WriteLine("2. Add User");
            System.Console.WriteLine("3. Request Book");
            System.Console.WriteLine("4. Process Request");
            System.Console.WriteLine("5. Return Book");
            System.Console.WriteLine("6. Last Returned Book");
            System.Console.WriteLine("7. View All Users");
            System.Console.WriteLine("8. View All Books");
            System.Console.WriteLine("q. Quit");
            System.Console.WriteLine("Choose an option:");
            string choice = System.Console.ReadLine();

            switch (choice)
            {
                case "1": AddBook(); break;
                case "2": AddUser(); break;
                case "3": RequestBook(); break;
                case "4": ProcessRequest(); break;
                case "5": ReturnBook(); break;
                case "6": LastReturnedBook(); break;
                case "7": ViewAllUsers(); break;
                case "8": ViewAllBooks(); break;
                case "q": return;
                default: System.Console.WriteLine("Invalid option"); break;
            }
        }
    }

    static void AddBook()
    {
        System.Console.Write("ID: ");
        int id = Convert.ToInt32(System.Console.ReadLine());

        System.Console.Write("Title: ");
        string title = System.Console.ReadLine();

        System.Console.Write("Author: ");
        string author = System.Console.ReadLine();

        System.Console.Write("Genre: ");
        string genre = System.Console.ReadLine();

        System.Console.Write("Year: ");
        int year = Convert.ToInt32(System.Console.ReadLine());

        Book book = new Book(id, title, author, genre, year);

        Books.Add(book);

        Genres.Add(genre);

        System.Console.WriteLine($"Book added successfully! {book.Title}");
    }

    static void AddUser()
    {
        System.Console.Write("User ID: ");
        int userId = Convert.ToInt32(System.Console.ReadLine());

        System.Console.Write("User Name: ");
        string userName = System.Console.ReadLine();
        User user = new User(userId, userName);

        Users.Add(userId, user);

        System.Console.WriteLine($"User added successfully! {user.FullName}");
    }

    static void RequestBook()
    {
        System.Console.Write("User ID: ");
        int userId = Convert.ToInt32(System.Console.ReadLine());

        if (!Users.ContainsKey(userId))
        {
            System.Console.WriteLine("User not found.");
            return;
        }
        System.Console.Write("Book ID: ");
        int bookId = Convert.ToInt32(System.Console.ReadLine());
        Book book = Books.Find(b => b.Id == bookId);

        if (book == null)
        {
            System.Console.WriteLine("Book not found.");
            return;
        }
        RequestQueue.Enqueue(book);
        System.Console.WriteLine($"Book requested successfully! {book.Title}");
    }

    static void ProcessRequest()
    {
        if (RequestQueue.Count == 0)
        {
            System.Console.WriteLine("No pending requests.");
            return;
        }
        System.Console.Write("User ID to issue book to: ");
        int userId = Convert.ToInt32(System.Console.ReadLine());
        if (!Users.ContainsKey(userId))
        {
            System.Console.WriteLine("User not found.");
            return;
        }
        Book book = RequestQueue.Dequeue();
        Users[userId].BorrowedBooks.Add(book);
        System.Console.WriteLine($"Book issued successfully! {book.Title} to {Users[userId].FullName}");
    }

    static void ReturnBook()
    {
        int userId = Convert.ToInt32(System.Console.ReadLine());
        if (!Users.ContainsKey(userId))
        {
            System.Console.WriteLine("User not found.");
            return;
        }
        System.Console.Write("Book ID to return: ");
        int bookId = Convert.ToInt32(System.Console.ReadLine());
        User user = Users[userId];

        Book book = user.BorrowedBooks.Find(b => b.Id == bookId);

        if (book == null)
        {
            System.Console.WriteLine("Book not found in user's borrowed list.");
            return;
        }
        user.BorrowedBooks.Remove(book);
        System.Console.WriteLine($"Book returned successfully! {book.Title} from {user.FullName}");
    }

    static void LastReturnedBook()
    {
        if (ReturnedBooks.Count == 0)
        {
            System.Console.WriteLine("No returned books.");
            return;
        }
        Book book = ReturnedBooks.Pop();
        Books.Add(book);
        System.Console.WriteLine($"Last returned book processed: {book.Title}");
    }

    static void ViewAllUsers()
    {
        foreach (var user in Users.Values)
        {
            System.Console.WriteLine($"{user.Id}: {user.FullName}");
        }
    }

    static void ViewAllBooks()
    {
        foreach (var book in Books)
        {
            System.Console.WriteLine(book);
        }
    }
}
