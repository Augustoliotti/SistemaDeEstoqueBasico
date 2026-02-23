
using System.Collections.Generic;
using System.IO;

string arquivoProdutos = "produtos.txt";
List<string> produtos = new List<string>();
bool executando = true;

CarregarProdutos(produtos);
Console.WriteLine("Sistema de Estoque\n");

while (executando)
{
    Menu();
    Console.Write("Selecione uma opção: ");
    string opcao = Console.ReadLine()!;

    switch (opcao)
    {
        case "1":
            LimparConsole();
            AddProduto(produtos);
            break;
        case "2":
            LimparConsole();
            Console.WriteLine($"Quantidade de Produtos: {produtos.Count}\n");
            break;
        case "3":
            LimparConsole();
            ListarProdutos(produtos);
            break;
        case "4":
            LimparConsole();
            RemoverProduto(produtos);
            break;
        case "5":
            LimparConsole();
            BuscarProduto(produtos);
            break;
        case "6":
            LimparConsole();
            Console.WriteLine("Saindo do sistema...");
            SalvarProdutos(produtos);
            executando = false;
            break;
        default:
            Console.WriteLine("Opção inválida.");
            break;
    }
}

void Menu()
{
    Console.WriteLine("----- MENU -----");
    Console.WriteLine("1 - Adicionar Produto");
    Console.WriteLine("2 - Quantidade de Produtos");
    Console.WriteLine("3 - Listar Produtos");
    Console.WriteLine("4 - Remover Produto");
    Console.WriteLine("5 - Buscar Produto");
    Console.WriteLine("6 - Sair");
    Console.WriteLine("----------------");
}

void AddProduto(List<string> produtos)
{
    Console.Write("Digite o nome do produto: ");
    string nomeProduto = Console.ReadLine()!;
    
    if (string.IsNullOrWhiteSpace(nomeProduto))
    {
        Console.WriteLine("Erro: O nome do produto não pode estar vazio.\n");
        return;
    }
    
    if (produtos.Contains(nomeProduto))
    {
        Console.WriteLine($"Erro: O produto '{nomeProduto}' já existe no estoque.\n");
        return;
    }
    
    produtos.Add(nomeProduto);
    Console.WriteLine($"Produto '{nomeProduto}' adicionado com sucesso!\n");
}

void ListarProdutos(List<string> produtos)
{
    if (produtos.Count == 0)
    {
        Console.WriteLine("Nenhum produto cadastrado.\n");
    }
    else
    {
        Console.WriteLine("----- LISTA DE PRODUTOS -----");
        for (int i = 0; i < produtos.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {produtos[i]}");
        }
        Console.WriteLine("-----------------------------\n");
    }
}

void RemoverProduto(List<string> produtos)
{
    if (produtos.Count == 0)
    {
        Console.WriteLine("Nenhum produto cadastrado.\n");
        return;
    }
    
    Console.Write("Digite o nome do produto a remover: ");
    string nomeProduto = Console.ReadLine()!;
    
    if (string.IsNullOrWhiteSpace(nomeProduto))
    {
        Console.WriteLine("Erro: O nome do produto não pode estar vazio.\n");
        return;
    }
    
    if (produtos.Remove(nomeProduto))
    {
        Console.WriteLine($"Produto '{nomeProduto}' removido com sucesso!\n");
    }
    else
    {
        Console.WriteLine($"Erro: Produto '{nomeProduto}' não encontrado.\n");
    }
}

void BuscarProduto(List<string> produtos)
{
    if (produtos.Count == 0)
    {
        Console.WriteLine("Nenhum produto cadastrado.\n");
        return;
    }
    
    Console.Write("Digite o nome do produto a buscar: ");
    string busca = Console.ReadLine()!.ToLower();
    
    if (string.IsNullOrWhiteSpace(busca))
    {
        Console.WriteLine("Erro: O termo de busca não pode estar vazio.\n");
        return;
    }
    
    var resultados = produtos.FindAll(p => p.ToLower().Contains(busca));
    
    if (resultados.Count == 0)
    {
        Console.WriteLine($"Nenhum produto encontrado com '{busca}'.\n");
    }
    else
    {
        Console.WriteLine($"----- RESULTADOS DA BUSCA POR '{busca}' -----");
        for (int i = 0; i < resultados.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {resultados[i]}");
        }
        Console.WriteLine("-------------------------------------------\n");
    }
}

void LimparConsole()
{
    Console.Clear();
}

void SalvarProdutos(List<string> produtos)
{
    try
    {
        File.WriteAllLines(arquivoProdutos, produtos);
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Erro ao salvar produtos: {ex.Message}");
    }
}

void CarregarProdutos(List<string> produtos)
{
    try
    {
        if (File.Exists(arquivoProdutos))
        {
            var linhas = File.ReadAllLines(arquivoProdutos);
            produtos.AddRange(linhas.Where(l => !string.IsNullOrWhiteSpace(l)));
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Erro ao carregar produtos: {ex.Message}");
    }
}