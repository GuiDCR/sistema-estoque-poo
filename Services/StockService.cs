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
        public IReadOnlyCollection<StockMovement> AllMovements => Movements;
        private Dictionary<string, Product> Products { get; } = new();
        private List<StockMovement> Movements { get; } = new();
        private int LastId { get; set; }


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

        /// <summary>
        /// Registers a stock entry for a product and records the resulting movement.
        /// </summary>
        /// <param name="code">The unique code of the product.</param>
        /// <param name="quantity">The quantity to add to the product's stock.</param>
        public void RegisterStockEntry(string code, int quantity)
        {
            var product = GetProductOrThrow(code);

            product.AddStock(quantity);
            Movements.Add(new StockMovement(GetNewMovementId(), product.Code, MovementType.Entry, quantity, DateTime.Now));
        }

        /// <summary>
        /// Registers a stock exit and records a sale movement for the specified product.
        /// </summary>
        /// <param name="code">The product code.</param>
        /// <param name="quantity">The quantity of stock removed.</param>
        public void RegisterStockExit(string code, int quantity)
        {
            var product = GetProductOrThrow(code);

            product.RemoveStock(quantity);
            Movements.Add(new StockMovement(GetNewMovementId(), product.Code, MovementType.Sale, quantity, DateTime.Now));
        }

        /// <summary>
        /// Updates the product identified by the specified code.
        /// </summary>
        /// <param name="code">The code that identifies the product.</param>
        /// <param name="changes">The values to apply to the product.</param>
        /// <exception cref="ArgumentException">No fields were provided for the update.</exception>
        /// <exception cref="KeyNotFoundException"></exception>
        public void UpdateProduct(string code, ProductUpdateData changes)
        {
            var product = GetProductOrThrow(code);

            if (changes.IsEmpty)
            {
                throw new ArgumentException("Nenhum campo foi informado para alteração.");
            }

            product.Update(changes);
        }

        /// <summary>
        /// Remove o produto da memória 
        /// </summary>
        /// <param name="code"></param>
        /// <exception cref="KeyNotFoundException"></exception>
        /// <exception cref="InvalidOperationException"></exception>
        public void DeleteProduct(string code)
        {
            var product = GetProductOrThrow(code);

            if(product.Quantity > 0)
            {
                throw new InvalidOperationException("O produto só pode ser removido com o estoque vazio");
            }

            Products.Remove(code);
        }

        /// <summary>
        /// Finds a product by its code.
        /// </summary>
        /// <param name="code">The code of the product to find.</param>
        /// <returns>The matching product, or null if the code is empty or no product is found.</returns>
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
