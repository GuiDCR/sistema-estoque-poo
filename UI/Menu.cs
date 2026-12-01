using Spectre.Console;
using StockManager.Services;
using StockManager.Models;

namespace StockManager.UI
{
    public class Menu
    {
        private StockService Service { get; }

        public Menu(StockService service)
        {
            Service = service;
        }

        public void Run()
        {
            int option;

            do
            {
                DisplayOptions();
                option = ReadInt();
                HandleOption(option);
            }
            while (option != 0);
        }
        private static void DisplayOptions()
        {
            Console.WriteLine();
            Console.WriteLine("Escolha uma ação:");
            Console.WriteLine("(1) Consultar estoque");
            Console.WriteLine("(2) Cadastrar novo produto");
            Console.WriteLine("Movimentações de Estoque");
            Console.WriteLine("├──(3) Entrada");
            Console.WriteLine("├──(4) Saída");
            Console.WriteLine("└──(5) Ver histórico");
            Console.WriteLine();
            Console.WriteLine("(0) Sair\n");

            Console.Write("Digite o número da opção ->");
        }

        private void HandleOption(int option)
        {

            switch (option)
            {
                case 0:
                    break;
                case 1:
                    DisplayStock();
                    break;
                case 2:
                    RegisterProduct();
                    break;
                case 3:
                    StockEntry();
                    break;
                case 4:
                    break;
                default:
                    break;
            }
        }

        private void RegisterProduct()
        {
            Console.Clear();
            AnsiConsole.Write(new Rule("Cadastro de Produtos"));

            try
            {
                Console.WriteLine("Preencha os campos do produto");

                Console.Write("Código -> ");
                string? code = Console.ReadLine();    
                
                Console.Write("Nome -> ");
                string? name = Console.ReadLine();

                decimal salePrice = ReadDecimal("Preço de venda -> ");

                decimal costPrice = ReadDecimal("Preço de custo -> ");

                int minStock = ReadInt("Estoque mínimo (0 para nenhum) -> ");          

                var product = new Product(code, name, salePrice, costPrice, minStock);

                Console.Write("(Opcional) Fornecedor -> ");
                string? supplier = Console.ReadLine();
                product.Supplier = string.IsNullOrWhiteSpace(supplier) ? null : supplier;


                Console.Write("(Opcional) Marca -> ");
                string? brand = Console.ReadLine();
                product.Brand = string.IsNullOrWhiteSpace(brand) ? null : brand;

                Service.Register(product);

                AnsiConsole.MarkupLine("[Green1]Produto cadastrado com sucesso![/]");

            }
            catch(ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch(InvalidOperationException ex)
            {
                Console.WriteLine(ex.Message);
            }
               
        }

        private void DisplayStock()
        {
            var currency = new string[] {"R$", "$"};

            Console.Clear();

            var table = new Table();
            table.AddColumns(
                "Código",
                "Nome",
                "Preço de venda",
                "Preço de custo",
                "Quantidade",
                "Estoque mínimo",
                "Fornecedor",
                "Marca"
                );
            
            foreach(var product in Service.AllProducts)
            {
                table.AddRow(
                    Markup.Escape(product.Code),
                    Markup.Escape(product.Name),
                    Markup.Escape(currency[0] + product.SalePrice),
                    Markup.Escape(currency[0] + product.CostPrice),
                    product.Quantity.ToString(),
                    product.MinimumStock.ToString(),
                    Markup.Escape(product.Supplier ?? ""),
                    Markup.Escape(product.Brand ?? "")
                    );
            }

            AnsiConsole.Write(new Rule("Consulta de Estoque"));
            AnsiConsole.Write(Align.Center(table));
        }

        private void CheckHistory()
        {

        }

        private void StockEntry()
        {
            AnsiConsole.Clear();

            string code = AnsiConsole.Ask<string>("Digite o código do produto -> ");

            var product = Service.FindByCode(code);
            if(product is null)
            {
                AnsiConsole.MarkupLine("[red]Produto não encontrado.[/]");
                return;
            }

            AnsiConsole.MarkupLine($"Produto: [bold]{Markup.Escape(product.Name)}[/] [grey](cód. {Markup.Escape(product.Code)})[/]");

            var quantityPrompt = new TextPrompt<int>("Digite a quantidade -> ")
                .ValidationErrorMessage("[red]Digite um número inteiro válido.[/]")
                .Validate(input => input > 0, "[red]Escolha um valor maior que 0.[/]");

            var quantity = AnsiConsole.Prompt(quantityPrompt);
            Service.RegisterStockEntry(code, quantity);

            AnsiConsole.MarkupLine($"[green]{quantity} unidades de {product.Name} adicionado com successo[/]");           
        }

        private void StockExit()
        {

        }

        private static int ReadInt(string prompt = "")
        {
            while (true)
            {
                Console.Write(prompt);

                if (int.TryParse(Console.ReadLine(), out int value))
                {
                    return value;
                }

                Console.WriteLine("Valor Inválido. Digite um número inteiro.");
            }
        }

        private static decimal ReadDecimal(string prompt = "")
        {
            while (true)
            {
                Console.Write(prompt);

                if(decimal.TryParse(Console.ReadLine(), out decimal value))
                {
                    return value;
                }

                Console.WriteLine("Valor Inválido. Digite um número decimal");
            }
            
        }

    }
}
