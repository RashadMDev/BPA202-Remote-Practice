using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    public class User
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public List<Book> BorrowedBooks { get; set; }

        public User(int id, string fullName)
        {
            Id = id;
            FullName = fullName;
            BorrowedBooks = new List<Book>();
        }
    }
}