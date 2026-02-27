using a;

Book book = new Book();

book.SetTitle("Clean Code");
book.SetAuthor("Robert Martin");

Console.WriteLine(book.GetTitle());
Console.WriteLine(book.GetAuthor());

book.Read();
book.Borrow();
book.ReturnBook();