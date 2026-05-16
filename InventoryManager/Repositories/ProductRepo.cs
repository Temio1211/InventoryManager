using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using InventoryManager.Data;
using InventoryManager.Models;

namespace InventoryManager.Repositories
{
    public interface IProductRepo : IRepository<Product>
    {
        IEnumerable<Product> GetByCategory(int categoryId);
    }

    public class ProductRepo : BaseRepository<Product>, IProductRepo
    {
        public ProductRepo(AppDbContext context) : base(context)
        {
        }

        public IEnumerable<Product> GetByCategory(int categoryId)
        {
            return Context.Products
                .Where(p => p.CategoryId == categoryId)
                .ToList();
        }
    }
}