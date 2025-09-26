using System;
using System.Collections.Generic;

namespace LibrarySystem
{
    public class Reader
    {
        public int ReaderId { get; }
        public string FullName { get; set; }
        public string ContactInfo { get; set; }
        private List<Book> _borrowedBooks = new List<Book>();
        private static int s_readerIdSeed = 1;

        public Reader() { } // Для JSON

        public Reader(string fullName, string contactInfo)
        {
            ReaderId = s_readerIdSeed++;
            FullName = fullName;
            ContactInfo = contactInfo;
        }

        public string GetReaderInfo()
        {
            return $"ID: {ReaderId}, ФИО: {FullName}, Контакты: {ContactInfo}, Книг на руках: {_borrowedBooks.Count}";
        }

        public List<Book> GetBorrowedBooks()
        {
            return new List<Book>(_borrowedBooks);
        }

        internal void AddBorrowedBook(Book book)
        {
            _borrowedBooks.Add(book);
        }

        internal void RemoveBorrowedBook(Book book)
        {
            _borrowedBooks.Remove(book);
        }
    }
}