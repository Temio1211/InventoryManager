using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using InventoryManager.Data;
using InventoryManager.Models;

namespace InventoryManager.Repositories
{
    public interface ICategoryRepo : IRepository<Category>
    {
    }

    public class CategoryRepo : BaseRepository<Category>, ICategoryRepo
    {
        public CategoryRepo(AppDbContext context) : base(context)
        {
        }
    }
}