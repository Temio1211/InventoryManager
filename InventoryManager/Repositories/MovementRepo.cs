using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using InventoryManager.Data;
using InventoryManager.Models;

namespace InventoryManager.Repositories
{
    public interface IMovementRepo : IRepository<Movement>
    {
        IEnumerable<Movement> GetByProduct(int productId);
    }

    public class MovementRepo : BaseRepository<Movement>, IMovementRepo
    {
        public MovementRepo(AppDbContext context) : base(context)
        {
        }

        public IEnumerable<Movement> GetByProduct(int productId)
        {
            return Context.Movements
                .Where(m => m.ProductId == productId)
                .OrderByDescending(m => m.Date)
                .ToList();
        }
    }
}