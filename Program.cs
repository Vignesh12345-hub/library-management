// See https://aka.ms/new-console-template for more information
using library_management;
using static library_management.Book;

 public class Program
{
    public static void Main(String[]args)
    {
        LibraryService service = new LibraryService();

         while (true)
        {
            Console.WriteLine("\n1 Add Member");
            Console.WriteLine("2 Add Book");
            Console.WriteLine("3 Borrow Book");
            Console.WriteLine("4 Return Book");
            Console.WriteLine("5 Display Books");
            Console.WriteLine("6 Display Members");
            Console.WriteLine("7 Books by Member");
            Console.WriteLine("8 Search Book");
            Console.WriteLine("9 Exit");

            int choice = int.Parse(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    Member m = new Member();
                    Console.Write("Id:");
                    m.memberid = int.Parse(Console.ReadLine());
                    Console.Write("Name:");
                    m.membername = Console.ReadLine();
                    service.AddMember(m);
                    break;

                case 2:
                    Book b = new Book();
                    Console.Write("Id:");
                    b.BookId = int.Parse(Console.ReadLine());
                    Console.Write("Title:");
                    b.Title = Console.ReadLine();
                    Console.Write("Author:");
                    b.author = Console.ReadLine();
                    service.AddBook(b);
                    break;

                case 3:
                    Console.Write("Member Id:");
                    int mid = int.Parse(Console.ReadLine());
                    Console.Write("Book Id:");
                    int bid = int.Parse(Console.ReadLine());
                    service.BorrowBook(mid, bid);
                    break;

                case 4:
                    Console.Write("Member Id:");
                    mid = int.Parse(Console.ReadLine());
                    Console.Write("Book Id:");
                    bid = int.Parse(Console.ReadLine());
                    service.ReturnBook(mid, bid);
                    break;

                case 5:
                    service.DisplayBooks();
                    break;

                case 6:
                    service.DisplayMembers();
                    break;

                case 7:
                    Console.Write("Member Id:");
                    mid = int.Parse(Console.ReadLine());
                    service.BooksByMember(mid);
                    break;

                case 8:
                    Console.Write("Search:");
                    string text = Console.ReadLine();
                    service.Search(text);
                    break;

                case 9:
                    return;
            }
        }
    }
}












