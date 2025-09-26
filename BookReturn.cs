using System;

namespace LibrarySystem
{
    public class BookReturn
    {
        public Book ReturnedBook { get; }
        public Reader Returner { get; }
        public DateTime ReturnDate { get; }
        public decimal? Fine { get; }

        public BookReturn() { } // Для JSON

        public BookReturn(BookLoan loan, DateTime returnDate)
        {
            ReturnedBook = loan.LoanedBook;
            Returner = loan.Borrower;
            ReturnDate = returnDate;
            if (returnDate > loan.DueDate)
            {
                var daysLate = (returnDate - loan.DueDate).Days;
                Fine = daysLate * 10;
            }
            else
            {
                Fine = null;
            }
            ReturnedBook.IsAvailable = true;
            Returner.RemoveBorrowedBook(ReturnedBook);
        }

        public string GetReturnInfo()
        {
            string fineInfo = Fine.HasValue ? $"Штраф: {Fine} руб." : "Штраф отсутствует";
            return $"Книга: {ReturnedBook.Title}, Читатель: {Returner.FullName}, Дата возврата: {ReturnDate.ToShortDateString()}, {fineInfo}";
        }
    }
}