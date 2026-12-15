using System;
using System.Collections.Generic;
using WarehouseApp.DataAccess;
using WarehouseApp.Entities;

namespace WarehouseApp.Business
{
    public class WarehouseService
    {
        private readonly CategoryRepository _catRepo = new CategoryRepository();
        private readonly ProductRepository _prodRepo = new ProductRepository();
        private readonly StockMovementRepository _movRepo = new StockMovementRepository();

        public List<Category> GetCategories() => _catRepo.GetAll();
        public List<Product> GetProducts() => _prodRepo.GetAll();
        public List<StockMovement> GetMovements() => _movRepo.GetAll();

        public void AddCategory(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new Exception("Kateqoriya adi bos ola bilmez!");
            _catRepo.Add(name.Trim());
        }

        public void AddProduct(Product p)
        {
            if (string.IsNullOrWhiteSpace(p.Name) || string.IsNullOrWhiteSpace(p.Barcode))
                throw new Exception("Mehsul adi ve barkod mutleq doldurulmalidir!");
            if (p.Price <= 0)
                throw new Exception("Qiymet 0-dan boyuk olmalidir!");
            if (p.StockQuantity < 0)
                throw new Exception("Ilkin stok menfi ola bilmez!");

            _prodRepo.Add(p);
        }

        public void ProcessMovement(Product product, string type, int quantity, string note)
        {
            if (quantity <= 0)
                throw new Exception("Say en azi 1 eded olmalidir!");

            if (type == "Mexaric" && product.StockQuantity < quantity)
                throw new Exception($"Anbarda kifayet qeder mehsul yoxdur! Movcud stok: {product.StockQuantity}");

            int change = (type == "Medaxil") ? quantity : -quantity;
            _prodRepo.UpdateStock(product.Id, change);

            _movRepo.Add(new StockMovement
            {
                ProductId = product.Id,
                MovementType = type,
                Quantity = quantity,
                Note = note
            });
        }
    }
}