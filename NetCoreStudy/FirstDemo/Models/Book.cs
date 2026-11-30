using System;
using System.Collections.Generic;
using System.Text;

namespace FirstDemo.Models
{
    public class Book
    {
        public Book(string bookName, string author, double price)
        {
            BookName = bookName;
            Author = author;
            Price = price;
        }

        public string BookName { get; set; }
        public string Author { get; set; }

        public double Price { get; set; }

        public void ShowBook(Book book)
        {
            Console.WriteLine("书名：" + book.BookName + "，作者：" + book.Author + "，价格：" + book.Price);
        }
    }
}
