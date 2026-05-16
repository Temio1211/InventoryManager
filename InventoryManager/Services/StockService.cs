using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using InventoryManager.Models;
using InventoryManager.Repositories;

namespace InventoryManager.Services
{
    public class StockService : IStockService
    {
        private readonly IProductRepo _productRepo;
        private readonly IMovementRepo _movementRepo;

        public StockService(IProductRepo productRepo, IMovementRepo movementRepo)
        {
            _productRepo = productRepo;
            _movementRepo = movementRepo;
        }

        public void AddIncome(int productId, int quantity, string comment)
        {
            if (quantity <= 0)
                throw new ArgumentException("Количество должно быть положительным");

            Product product = _productRepo.GetById(productId);
            if (product == null)
                throw new InvalidOperationException("Товар не найден");

            product.Quantity += quantity;
            _productRepo.Update(product);

            _movementRepo.Add(new Movement
            {
                ProductId = productId,
                Type = MovementType.In,
                Quantity = quantity,
                Comment = comment,
                Date = DateTime.Now
            });

            _movementRepo.SaveChanges();
        }

        public void AddOutcome(int productId, int quantity, string comment)
        {
            if (quantity <= 0)
                throw new ArgumentException("Количество должно быть положительным");

            Product product = _productRepo.GetById(productId);
            if (product == null)
                throw new InvalidOperationException("Товар не найден");

            if (product.Quantity < quantity)
                throw new InvalidOperationException("Недостаточно товара на складе");

            product.Quantity -= quantity;
            _productRepo.Update(product);

            _movementRepo.Add(new Movement
            {
                ProductId = productId,
                Type = MovementType.Out,
                Quantity = quantity,
                Comment = comment,
                Date = DateTime.Now
            });

            _movementRepo.SaveChanges();
        }
    }
}