using Spectre.Console;
using StockManager.Services;
using StockManager.Models;
using StockManager.UI.Helpers;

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
            int option = -1;

            do
            {
                try
                {
                    option = DisplayOptions();
                    AnsiConsole.Clear();
                    HandleOption(option);
                }
                catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or KeyNotFoundException)
                {
                    AnsiConsole.MarkupLine($"[red]{Markup.Escape(ex.Message)}[/]");
                }
            }
            while (option != 0);

            //Pausa antes de fechar a janela para o usuário ler a mensagem
            Console.WriteLine("Pressione qualquer tecla para sair...");
            Console.ReadKey(true);
        }

        private static int DisplayOptions()
        { 
            AnsiConsole.WriteLine("""
                Escolha uma opção:
                (1) Consultar estoque

                Gerenciar produtos
                ├──(2) Cadastrar novo produto
                ├──(3) Alterar dados
                └──(4) Apagar produto

                Movimentações de Estoque
                ├──(5) Entrada
                ├──(6) Saída
                └──(7) Ver histórico

                (0) Sair
                """);

            return AnsiConsole.Prompt(
                new TextPrompt<int>("Digite o número da opção ->")
                    .ValidationErrorMessage("[red]Digite um número válido.[/]")
                    );
        }

        private void HandleOption(int option)
        {

            switch (option)
            {
                case 0: break;
                case 1: DisplayStock(); break;
                case 2: RegisterProduct(); break;
                case 3: UpdateProduct(); break;
                case 4: DeleteProduct(); break;
                case 5: StockEntry(); break;
                case 6: StockExit(); break;
                case 7: CheckHistory(); break;
                default: AnsiConsole.MarkupLine("[red]Opção inexistente.[/]"); break;
            }
        }

        private void UpdateProduct()
        {
            AnsiConsole.Clear();

            var product = AskProduct();

            if (product is null)
                return;

            AnsiConsole.Write(new Rule("Alteração de Dados"));

            new ProductUpdateScreen(product, Service).Run();


        }

        private void DeleteProduct()
        {

        }

        private void DisplayStock()
        {
            if (Service.AllProducts.Count == 0)
            {
                AnsiConsole.MarkupLine("[red]Nenhum produto registrado no momento.[/]");
                return;
            }

            AnsiConsole.Write(new Rule("Consulta de Estoque"));
            DisplayProducts(Service.AllProducts);
        }

        private void RegisterProduct()
        {
            AnsiConsole.Write(new Rule("Cadastro de Produtos"));
            AnsiConsole.WriteLine("Preencha os campos do produto");

            string code = InputHelper.AskText("Código -> ");
            string name = InputHelper.AskText("Nome -> ");
            decimal salePrice = InputHelper.AskPrice("Preço de venda -> ");
            decimal costPrice = InputHelper.AskPrice("Preço de custo -> ");
            int minStock = InputHelper.AskQuantityInt("(Valor Padrão: 0) Estoque mínimo -> ", 0);

            var product = new Product(code, name, salePrice, costPrice, minStock);

            string? supplier = InputHelper.AskOptionalText("Fornecedor -> ");
            string? brand = InputHelper.AskOptionalText("Marca -> ");

            product.Supplier = supplier;
            product.Brand = brand;

            Service.Register(product);

            AnsiConsole.Clear();
            AnsiConsole.MarkupLine("[green]Produto cadastrado com sucesso[/]");

            DisplayProducts(product);
        }

        private void StockEntry()
        {
            var product = AskProduct();

            if(product is null)
                return;

            DisplayProducts(product);

            int quantity = InputHelper.AskQuantityInt("Digite a quantidade -> ");

            //Não impede valor 0 mas não registra
            if(quantity != 0)
                Service.RegisterStockEntry(product.Code, quantity);

            AnsiConsole.MarkupLine($"[green]{quantity} unidades de {product.Name} adicionado com sucesso[/]");           
        }
    
        private void StockExit()
        {
            var product = AskProduct();

            if(product is null)
                return;

            AnsiConsole.MarkupLine($"Produto: [bold]{Markup.Escape(product.Name)}[/] [grey](cód. {Markup.Escape(product.Code)})[/]");

            int quantity = InputHelper.AskQuantityInt("Digite a quantidade -> ");

            try
            {
                Service.RegisterStockExit(product.Code, quantity);
                AnsiConsole.MarkupLine($"[green]{quantity} unidades de {product.Name} removido com sucesso[/]");
            }
            catch(InvalidOperationException ex)
            {
                AnsiConsole.MarkupLine($"[red]{ex.Message}[/]");
            }
            
        }

        private void CheckHistory()
        {
            if (Service.AllMovements.Count == 0)
            {
                AnsiConsole.MarkupLine("[red]Nenhuma movimentação registrada no momento.[/]");
                return;
            }

            var table = new Table();
            table.AddColumns(
                "ID",
                "Código do produto",
                "Nome",
                "Tipo de movimentação",
                "Quantidade",
                "Data de modificação"
                );

            foreach (var movement in Service.AllMovements.OrderByDescending(m => m.Id))
            {
                string productCode = movement.ProductCode;
                string productName = Service.FindByCode(productCode)?.Name ?? "Desconhecido";

                table.AddRow(
                    movement.Id.ToString(),
                    Markup.Escape(productCode),
                    Markup.Escape(productName),
                    movement.Type.ToString(),
                    movement.Quantity.ToString(),
                    movement.Date.ToString()
                    );
            }

            AnsiConsole.Write(new Rule("Histórico de Movimentações"));
            AnsiConsole.Write(Align.Left(table));
        }

        private static void DisplayProducts(IEnumerable<Product> products)
        {
            var items = products.ToList();

            var table = new Table().Border(TableBorder.Rounded);

            table.AddColumn("Código");
            table.AddColumn("Nome");
            table.AddColumn(new TableColumn("Preço de venda").RightAligned());
            table.AddColumn(new TableColumn("Preço de custo").RightAligned());
            table.AddColumn(new TableColumn("Quantidade").RightAligned());
            table.AddColumn(new TableColumn("Estoque mínimo").RightAligned());
            table.AddColumn("Fornecedor");
            table.AddColumn("Marca");

            foreach (var product in items)
            {
                table.AddRow(
                    Markup.Escape(product.Code),
                    Markup.Escape(product.Name),
                    $"R$ {product.SalePrice:N2}",
                    $"R$ {product.CostPrice:N2}",
                    product.Quantity.ToString(),
                    product.MinimumStock.ToString(),
                    string.IsNullOrWhiteSpace(product.Supplier) ? "-" : Markup.Escape(product.Supplier),
                    string.IsNullOrWhiteSpace(product.Brand) ? "-" : Markup.Escape(product.Brand)
                );
            }

            AnsiConsole.Write(Align.Left(table));
        }
        
        private static void DisplayProducts(Product product)
        {
            DisplayProducts(new[] {product});
        }

        private Product? AskProduct()
        {
            while (true)
            {
                string code = AnsiConsole.Prompt(
                    new TextPrompt<string>("Código do produto (Enter para cancelar) -> ")
                        .AllowEmpty());

                if (string.IsNullOrWhiteSpace(code))
                    return null;

                var product = Service.FindByCode(code);

                if (product is not null)
                    return product;

                AnsiConsole.MarkupLine("[red]Produto não encontrado.[/]");
            }   
        }
    }
}
