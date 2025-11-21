using EntityFrameworkCore_Project.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

namespace EntityFrameworkCore_Project.Controllers
{
    public class HomeController : Controller
    {
        private readonly ShopContext _context;

        public HomeController(ShopContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            #region CRUD
            //Create
            //var product = new Product("Mac Book Pro", 3999);
            //product.SetDiscountRate(6);
            ////_context.Products.Add(product);
            //_context.Add(product);

            //var product2 = new Product("Ipad", 1999);
            //product2.SetDiscountRate(3);
            //_context.Products.Add(product2);

            //var product3 = new Product("galaxy s20", 699);
            //_context.Products.Add(product3);

            //_context.SaveChanges();

            //Read
            //var products = _context.Products.ToList(); // Select All
            //var product = _context.Products.FirstOrDefault(); // first record of database
            //var product = _context.Products.FirstOrDefault(x => x.Id == 2); // first record of database with condition
            //var product = _context.Products.FirstOrDefault(x => x.Id == 15); // null
            //var product = _context.Products.First(x => x.Id == 3); // first element of sequence
            //var product = _context.Products.First(x => x.Id == 15); // exception
            //var product = _context.Products.FirstOrDefault(product => product.Name == "ipad");
            //var product = _context.Products
            //    .FirstOrDefault(product => product.IsInStock == true && product.DiscountRate == 0);
            //var product = _context.Products.SingleOrDefault(x => !x.IsInStock);
            //var product = _context.Products.SingleOrDefault(x => x.DiscountRate > 0);
            //var product = _context.Products.Single(x => x.Id == 15);
            //var product = _context.Products.Find(Convert.ToInt64(2));
            //var products = _context.Products
            //    .Where(x => x.UnitPrice < 1000 && x.IsInStock)
            //    .ToList();
            //var products = _context.Products
            //    .Where(x => x.UnitPrice < 1000)
            //    .Where(x => x.IsInStock)
            //    .ToList();

            //var maxUnitPrice = _context.Products.Max(x => x.UnitPrice);
            //var minUnitPrice = _context.Products.Min(product => product.UnitPrice);
            //var productsCount = _context.Products.Count();
            //var productsCoutn1 = _context.Products.LongCount(x => x.IsInStock);
            //var productsCoutn2 = _context.Products.LongCount(x => x.DiscountRate > 0);
            //var any = _context.Products.Any(x => x.Name == "ipad" && x.IsInStock);
            //var any1 = _context.Products.Any(x => x.Name == "ipad" && !x.IsInStock);

            //var all = _context.Products.All(x => x.Name == "ipad" && x.IsInStock);
            //var all1 = _context.Products.All(x => x.Name == "ipad" && !x.IsInStock);

            //Update
            //var product = _context.Products.FirstOrDefault(product => product.Id == 4);
            //if(product != null)
            //{
            //    product.UnitPrice = 899;
            //    product.DiscountRate = 2;
            //    _context.SaveChanges();
            //}
            //var products = _context.Products.ToList();
            //products.ForEach(product => product.IsInStock = false);
            //_context.SaveChanges();


            //Delete

            //A)Physical Delete
            //var productToDelete = _context.Products.FirstOrDefault(x => x.Id == 4);
            //if (productToDelete != null)
            //{
            //    _context.Products.Remove(productToDelete);
            //    _context.SaveChanges();
            //}

            //B)Logical Delete
            //var productToDelete = _context.Products.FirstOrDefault(x => x.Id == 3);
            //if (productToDelete != null)
            //{
            //    productToDelete.IsRemoved = true;
            //    _context.SaveChanges();
            //}

            //var product = _context.Products.First();
            //product.SetDiscountRate(5);
            //var state = _context.Entry(product).State;
            //var productToAdd = new Product("IPod", 199);
            //_context.Products.Add(productToAdd);
            //var changeTrackerStatusBeforSave = DisplayStates(_context.ChangeTracker.Entries());
            //_context.SaveChanges();
            //var changeTrackerStatusAfterSave = DisplayStates(_context.ChangeTracker.Entries());
            //var products = _context.Products.Where(x => x.IsRemoved == false).ToList();

            #endregion

            #region EagerLoading
            
            var book = _context.Books
                .Include(x => x.BookCategories)
                    .ThenInclude(x => x.Category)
                .Include(x => x.Author)
                .ToList();

            #endregion

            #region Explicit Loading
            // Select * from ProductCategories where id = 1
            var productCategory = _context.ProductCategories.First();

            // some code ...

            //_context.Entry(productCategory).Collection(x => x.Products).Load();

            var productsCount =
                _context.Entry(productCategory).Collection(x => x.Products).Query().Count();

            var author = _context.Authors.First();
            _context.Entry(author).Reference(x => x.Biagraphy).Load();
            #endregion

            return View(new List<Product>());
        }

        //private object DisplayStates(IEnumerable<EntityEntry> entities)
        //{
        //    var result = new List<string>();
        //    foreach (var entiry in entities)
        //    {
        //        var text =
        //            $"Entity: {entiry.Entity.GetType().Name} - State: {entiry.State}";
        //        result.Add(text);
        //    }
        //    return result;
        //}

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}