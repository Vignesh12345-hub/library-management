using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace library_management
{
     public class Book
    {
        public int BookID { get; set; }
        public  string Title { get; set; }
        public string author { get; set; }
        public bool isavailable { get; set; }
        public Book(int bookid,string title,string author,bool isavailable)
        {
            BookID = bookid;
            Title = title;
            author = author;
            isavailable = true;

        }
        public class Member
        {
            public int memberid { get; set; }
            public string membername {  get; set; }
            public Member(int memberid, string membername)
            {
                memberid = memberid;
                membername = membername;
            }

        }


    }
}
