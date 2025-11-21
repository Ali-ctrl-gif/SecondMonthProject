using System.Collections.Generic;

namespace EntityFrameworkCore_Project.Models
{
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; }
        //public List<Book> Books { get; set; }
        public List<BookCategory> BookCategories { get; set; }
    }
}
