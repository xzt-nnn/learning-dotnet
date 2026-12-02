using Microsoft.EntityFrameworkCore;
using SecondCoreDemo.Models;
using System.ComponentModel.DataAnnotations;

namespace SecondCoreDemo.Models
{
    public class Category
    {
        public int Id { get; set; }
        public string CategoryName { get; set; }
        public List<Book> Books { get; set; } = new List<Book>();
    }
}
