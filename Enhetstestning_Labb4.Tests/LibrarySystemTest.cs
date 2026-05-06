using System.Diagnostics.Metrics;
using System.Reflection;

namespace Enhetstestning_Labb4.Tests;

[TestClass]
public class LibrarySystemTest
{
    private LibrarySystem _ls;
    public LibrarySystemTest()
    {
        _ls = new LibrarySystem();
    }

    [TestMethod]
    public void AddBook_CheckIfBookHasIsbnNumber_ReturnFalls()
    {
        var book = new Book("Harry Potter", "J.K Rowling", "", 1999);

        var actual = _ls.AddBook(book);

        Assert.IsFalse(actual);
    }
    [TestMethod]
    public void Addbook_AddCheckIfIsbnDublicate_ReturnFals()
    {
        var book = new Book("Test", "Testersson", "12345678910", 2026);
        var bookDublicate = new Book("Test", "Testersson", "12345678910", 2026);

        _ls.AddBook(book);
        var actual = _ls.AddBook(bookDublicate);

        Assert.IsFalse(actual);
    }
    [TestMethod]
    public void RemoveBook_CheckIfBookGetsDeletedWithCorrect_ReturnFals()
    {
        var book = new Book("Test", "Testersson", "12345678910", 2026);
        _ls.AddBook(book);

        var actual = _ls.RemoveBook("12345678911");

        Assert.IsFalse(actual);
    }
    [TestMethod]
    public void RemoveBook_CheckIfBookGetsDeletedWithCorrect_ReturnTrue()
    {
        var book = new Book("Test", "Testersson", "12345678910", 2026);
        _ls.AddBook(book);

        var actual = _ls.RemoveBook("12345678910");

        Assert.IsTrue(actual);
    }

    [TestMethod]
    public void RemoveBook_BorrowedBooksCannotBeRemoved_ReturnFalls()
    {
        var book = new Book("Test", "Testersson", "12345678910", 2026) { IsBorrowed=true};

        _ls.AddBook(book);

        //_ls.BorrowBook("12345678910");

        var actual =_ls.RemoveBook("12345678910");

        Assert.IsFalse(actual);
    }

    [TestMethod]
    public void SearchByTitle_CheckIfSearchedBookIsFound_ReturnMatchingObject()
    {
        var book = new Book("Test", "Testersson", "12345678910", 2026) { IsBorrowed=true};

        _ls.AddBook(book);

        var actual = _ls.SearchByTitle("TEST");

        var expected = book;

        Assert.AreEqual(1, actual.Count);
    }

    [TestMethod]
    public void SearchByAutor_CheckIfSearchedBookIsFound_ReturnMatchingObject()
    {
        var book = new Book("Test", "Testersson", "12345678910", 2026) { IsBorrowed = true };

        _ls.AddBook(book);

        var actual = _ls.SearchByAuthor("TestErsson");

        var expected = book;

        Assert.AreEqual(1, actual.Count);
    }

    [TestMethod]
    public void SearchByTitle_FindBooksWithPairedMatching_ReturnMatchingObject()
    {
        var book = new Book("Test", "Testersson", "12345678910", 2026) { IsBorrowed = true };

        _ls.AddBook(book);

        var actual = _ls.SearchByTitle("TES");

        var expected = book;

        Assert.AreEqual(1, actual.Count);
    }
    [TestMethod]
    public void SearchByAutor_FindBooksWithPairedMatching_ReturnMatchingObject()
    {
        var book = new Book("Test", "Testersson", "12345678910", 2026) { IsBorrowed = true };
        _ls.AddBook(book);


        var actual = _ls.SearchByAuthor("TestErs");

        var expected = book;

        Assert.AreEqual(1, actual.Count);
    }

    [TestMethod]
    public void BorrowBook_CheckIfMarkedAsBorrowed_ReturnTrue()
    {
        var book = new Book("Test", "Testersson", "12345678910", 2026) { IsBorrowed = false };
        _ls.AddBook(book);

        var actual = _ls.BorrowBook("12345678910");

        Assert.IsTrue(actual);
    }

    [TestMethod]
    public void BorrowBook_BorrowedBookCantBeBorrowed_ReturnFalse()
    {
        var book = new Book("Test", "Testersson", "12345678910", 2026) { IsBorrowed = true };
        _ls.AddBook(book);
        
        var actual = _ls.BorrowBook("12345678910");

        Assert.IsFalse(actual);
    }

    [TestMethod]
    public void BorrowBook_BorrowDateUpdateCorrect_ReturnTrue()
    {
        var BeforeBorrow = DateTime.Now;

        var book = new Book("Test", "Testersson", "12345678910", 2026) { IsBorrowed = false };
        _ls.AddBook(book);

        _ls.BorrowBook("12345678910");

        var afterBorrow = DateTime.Now;

        var actual = book.BorrowDate > BeforeBorrow && book.BorrowDate < afterBorrow;

        Assert.IsTrue(actual);
    }

    [TestMethod]
    public void ReturnBook_BorrowDateIsReset_ReturnNull()
    {
        var book = new Book("Test", "Testersson", "12345678910", 2026) { IsBorrowed = false };
        _ls.AddBook(book);
        _ls.BorrowBook("12345678910");

        _ls.ReturnBook("12345678910");

        Assert.IsNull(book.BorrowDate);
    }

    [TestMethod]
    public void ReturnBook_AvailibleBookCanBeReturned_ReturnFalse()
    {
        var book = new Book("Test", "Testersson", "12345678910", 2026) { IsBorrowed = false };
        _ls.AddBook(book);


        var actual =_ls.ReturnBook("12345678910");

        Assert.IsFalse(actual);
    }

    [TestMethod]
    public void IsBookOverdue_CheckIfBorrowedBookIsOverdue_ReturnTrue()
    {
        var book = new Book("Test", "Testersson", "12345678910", 2026) { IsBorrowed = true, BorrowDate = DateTime.Now.AddDays(-20) };
        _ls.AddBook(book);

        var actual = _ls.IsBookOverdue("12345678910", 10);

        Assert.IsTrue(actual);
    }

    [TestMethod]
    public void CalculateLateFee_CalculatesCorrectly_ReturnTrue()
    {
        var book = new Book("Test", "Testersson", "12345678910", 2026) { IsBorrowed = true, BorrowDate = DateTime.Now.AddDays(-20) };
        _ls.AddBook(book);

        var actual = _ls.CalculateLateFee("12345678910", 10);

        var expected = 5.0m;

        Assert.AreEqual(expected, actual);
    }


}
