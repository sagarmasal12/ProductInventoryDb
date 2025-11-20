using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PractInventory.Data;
using PractInventory.Models;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace PractInventory.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        //private static List<Product> Products = new List<Product>
        //     {
        //          new Product {Id=1, Name= "Jaggery", Quantity=40, Price = 1500 },
        //          new Product{Id=2, Name= "Coconut", Quantity=30, Price = 950 },
        //          new Product{Id=3, Name= "Rice", Quantity=40, Price = 950 },
        //          new Product{Id=4, Name= "Onion", Quantity=15, Price = 600 },
        //     };

        private readonly InventoryContext _context;

        public ProductController(InventoryContext context)
        {
            _context = context;
        }
        [HttpGet("test")]
        public IActionResult TestApi()
        {
            return Ok("APi is working");
        }

        [HttpGet("sample")]

        public async Task<IActionResult> GetSampleProductAsync()
        {
            var product = new Product
            {
                Id = 1,
                Name = "Sugar",
                Quantity = 5,
                Price = 45
            };

            var products = await _context.Product.ToListAsync();
            return Ok(products);
            //return Ok(product);


        }

        [HttpGet("all")]

        public async Task<IActionResult> getallproductAsync()
        {
            //var product = new Product;
            var products = await _context.Product.ToListAsync();
            return Ok(products);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetProductById(int id)
        {


            var prod = await _context.Product.FindAsync(id);
            if(prod == null)
            {
                return NotFound($"Id not found in data {id}");
            }
            else
            {
            
                return Ok(prod);
            }
           
        }

        //--------------------------------------------------------------------------------------

        [HttpPost]
        public async Task<IActionResult> AddnewProductAsync(Product data)
        {
            _context.Product.Add(data);
            await _context.SaveChangesAsync();
            return Ok("Data added successfully..");
        }

        [HttpPut("{id}")]

        public async Task<IActionResult> UpdateDataAsync(int id , Product updateDa)
        {
            var product = await _context.Product.FindAsync(id);
            //product.Name = update.Name;
            

            if (product == null)
            {
                return NotFound("Enter valid id ..try again...");
            }
            product.Name = updateDa.Name;
            product.Quantity = updateDa.Quantity;
            product.Price = updateDa.Price;
            await _context.SaveChangesAsync();
            return Ok("Data updated successfully..");
           
        }


        //---------------------------------------------------------------------------

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProductAsync(int id)
        {
            var product = await _context.Product.FindAsync(id);
            //product.Name = update.Name;
            
            if (product == null)
            {
                return NotFound($"Data not found in this id :- {id}");
            }
            _context.Product.Remove(product);

            await _context.SaveChangesAsync();
            return Ok($"Product with ID - {id} Successfully deleted..");
            
        }
    }


}
