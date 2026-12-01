using StockManager.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace StockManager.Services
{
    public class StockService
    {
        /// <summary>
        /// Propriedade apenas para a leitura externa dos produtos em estoque
        /// </summary>
        public IReadOnlyCollection<Product> AllProducts => Products.Values;
        private Dictionary<string, Product> Products { get; } = new();
        private List<StockMovement> Movements { get; } = new();
        private int LastId { get; set; } //Guarda o id do ultimo registro de movimentações do estoque


        /// <summary>
        /// Registro para primeira entrada de um produto
        /// </summary>
        /// <param name="product"></param>
        /// <exception cref="InvalidOperationException"></exception>
        public void Register(Product product)
        {
            if (Products.ContainsKey(product.Code))
            {
                throw new InvalidOperationException("Um produto de mesmo código já está cadastrado no estoque");
            }

            Products.Add(product.Code, product);
            Movements.Add(new StockMovement(GetNewMovementId(), product.Code, MovementType.FirstEntry, product.Quantity, DateTime.Now));
        }

        public void RegisterStockEntry(string code, int quantity)
        {
            var product = GetProductOrThrow(code);

            product.AddStock(quantity);
            Movements.Add(new StockMovement(GetNewMovementId(), product.Code, MovementType.Entry, quantity, DateTime.Now));
        }

        public void RegisterStockExit(string code, int quantity)
        {
            var product = GetProductOrThrow(code);

            product.RemoveStock(quantity);
            Movements.Add(new StockMovement(GetNewMovementId(), product.Code, MovementType.Sale, quantity, DateTime.Now));
        }

        public Product? FindByCode(string code)
        {
            if (string.IsNullOrWhiteSpace(code))
            {
                return null;
            }

            Products.TryGetValue(code, out var product);
            return product;
        }

        private Product GetProductOrThrow(string code)
        {
            var product = FindByCode(code);
            if (product is null)
            {
                throw new KeyNotFoundException("O código fornecido não condiz com nenhum produto existente.");
            }

            return product;
        }
        private int GetNewMovementId()
        {
            return ++LastId;
        }
    }
}
