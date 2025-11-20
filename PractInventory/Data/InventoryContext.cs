using Microsoft.EntityFrameworkCore;     //allow using dbset 
using PractInventory.Models;             //Give access to product model
namespace PractInventory.Data
{
    public class InventoryContext:DbContext
    {
        public InventoryContext(DbContextOptions<InventoryContext> options)
            : base(options) 
        {
            
        }
        public DbSet<Product> Product { get; set; }  // This will create a table named 'Products'
        public DbSet<MedicalProducts> Medicalproducts { get; set; } // this is for MedicalProduct table 

    }
}
