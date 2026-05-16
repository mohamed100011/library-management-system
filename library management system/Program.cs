namespace library_management_system
{
    internal class Program
    {
        static void Main(string[] args)
        {
            AddBook("Clean Code", "Robert Martin", "ISBN-001");
            AddBook("The Pragmatic Programmer", "David Thomas", "ISBN-002");

            DisplayAllBooks();

            BorrowBook("ISBN-001");
            BorrowBook("ISBN-001"); 

            SearchBook("clean");

            ReturnBook("ISBN-001");
            DisplayAllBooks();
        }


        static string[,] books = new string[100, 4];
        static int bookCount = 0;

 
        const int TITLE = 0;
        const int AUTHOR = 1;
        const int ISBN = 2;
        const int AVAILABLE = 3;


        static void AddBook(string title, string author, string isbn)
        {
            books[bookCount, TITLE] = title;
            books[bookCount, AUTHOR] = author;
            books[bookCount, ISBN] = isbn;
            books[bookCount, AVAILABLE] = "true";

            bookCount++;

            Print("Book '");
            Print(title);
            Print("' added successfully.\n");
        }

        static void SearchBook(string query)
        {
            bool found = false;

            for (int i = 0; i < bookCount; i++)
            {
                if (Contains(books[i, TITLE], query) || Contains(books[i, AUTHOR], query))
                {
                    Print("Found: ");
                    Print(books[i, TITLE]);
                    Print(" | Author: ");
                    Print(books[i, AUTHOR]);
                    Print(" | Available: ");
                    Print(books[i, AVAILABLE]);
                    Print("\n");
                    found = true;
                }
            }

            if (!found)
                Print("No books found.\n");
        }

        static void BorrowBook(string isbn)
        {
            for (int i = 0; i < bookCount; i++)
            {
                if (Equal(books[i, ISBN], isbn))
                {
                    if (Equal(books[i, AVAILABLE], "false"))
                    {
                        Print("Book is already borrowed.\n");
                        return;
                    }

                    books[i, AVAILABLE] = "false";
                    Print("You borrowed '");
                    Print(books[i, TITLE]);
                    Print("'.\n");
                    return;
                }
            }

            Print("Book not found.\n");
        }

        static void ReturnBook(string isbn)
        {
            for (int i = 0; i < bookCount; i++)
            {
                if (Equal(books[i, ISBN], isbn))
                {
                    if (Equal(books[i, AVAILABLE], "true"))
                    {
                        Print("This book wasn't borrowed.\n");
                        return;
                    }

                    books[i, AVAILABLE] = "true";
                    Print("Book '");
                    Print(books[i, TITLE]);
                    Print("' returned successfully.\n");
                    return;
                }
            }

            Print("Book not found.\n");
        }

        static void DisplayAllBooks()
        {
            if (bookCount == 0)
            {
                Print("No books in library.\n");
                return;
            }

            for (int i = 0; i < bookCount; i++)
            {
                Print("Title: "); Print(books[i, TITLE]);
                Print(" | Author: "); Print(books[i, AUTHOR]);
                Print(" | ISBN: "); Print(books[i, ISBN]);
                Print(" | Available: "); Print(books[i, AVAILABLE]);
                Print("\n");
            }
        }


        static void Print(string text)
        {
            Console.Write(text);
        }

        static bool Equal(string a, string b)
        {
            if (a.Length != b.Length) return false;

            for (int i = 0; i < a.Length; i++)
                if (a[i] != b[i]) return false;

            return true;
        }

        static bool Contains(string source, string query)
        {
            if (query.Length > source.Length) return false;

            for (int i = 0; i <= source.Length - query.Length; i++)
            {
                bool match = true;

                for (int j = 0; j < query.Length; j++)
                {
                    char s = source[i + j];
                    char q = query[j];

                    bool sameChar = (s == q);
                    bool sameIgnoreCase = false;

                    if (s >= 'A' && s <= 'Z' && q >= 'a' && q <= 'z')
                        sameIgnoreCase = (s + 32 == q);
                    else if (s >= 'a' && s <= 'z' && q >= 'A' && q <= 'Z')
                        sameIgnoreCase = (s - 32 == q);

                    if (!sameChar && !sameIgnoreCase)
                    {
                        match = false;
                        break;
                    }
                }

                if (match) return true;
            }

            return false;
        }
    }
}
