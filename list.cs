using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace library_management
{
    using System;
    using System.Collections.Generic;
    using static library_management.Book;

    public class LibraryService
    {
        List<Book> books = new List<Book>();
        List<Member> members = new List<Member>();

        Dictionary<int, List<int>> borrowings =
            new Dictionary<int, List<int>>();


        public void AddBook(Book book)
        {
            books.Add(book);
            Console.WriteLine("Book Added");
        }

        public void AddMember(Member member)
        {
            members.Add(member);
            Console.WriteLine("Member Added");
        }
        public void BorrowBook(int memberId, int bookId)
        {
            Book book = books.Find(b => b.BookId == bookId);

            if (book == null)
                throw new Exception("Book not found");

            if (!book.isavailable)
                throw new Exception("Book not available");

            book.isavailable = false;

            if (!borrowings.ContainsKey(memberId))
                borrowings[memberId] = new List<int>();

            borrowings[memberId].Add(bookId);

            Console.WriteLine("Book Borrowed");
        }
        public void ReturnBook(int memberId, int bookId)
        {
            Book book = books.Find(b => b.bookid == bookId);

            book.isavailable = true;

            if (borrowings.ContainsKey(memberId))
                borrowings[memberId].Remove(bookId);

            Console.WriteLine("Book Returned");
        }

        public void DisplayBooks()
        {
            foreach (var b in books)
            {
                Console.WriteLine(b.bookid + " " +
                b.Title + " " +
                b.author + " " +
                (b.isavailable ? "Available" : "Borrowed"));
            }
        }
        public void DisplayMembers()
        {
            foreach (var m in members)
            {
                Console.WriteLine(m.memberid + " " + m.membername);
            }
        }

        public void BooksByMember(int memberId)
        {
            if (!borrowings.ContainsKey(memberId))
            {
                Console.WriteLine("No books borrowed");
                return;
            }

            foreach (int id in borrowings[memberId])
            {
                Book book = books.Find(b => b.bookid == id);
                Console.WriteLine(book.Title);
            }
        }
        public void Search(string text)
        {
            text = text.ToLower();

            foreach (var b in books)
            {
                if (b.Title.ToLower().Contains(text) ||
                    b.author.ToLower().Contains(text))
                {
                    Console.WriteLine(b.Title + " " + b.author);
                }
            }
        }
    }