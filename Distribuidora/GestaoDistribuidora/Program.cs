using GestaoDistribuidora.Entidades;
using GestaoDistribuidora.Services;
using System.Data;
using System.Globalization;

namespace GestaoDistribuidora
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Coleções
            // Será usado um dicionário para localizar clientes pelo CPF
            Dictionary<string, Cliente> clientes = new Dictionary<string, Cliente>();
            HashSet<Produto> produtos = new HashSet<Produto>();

            // Objetos
            PedidoService pedidoService = new PedidoService();

            try
            {
                int opcao = 0;
                while (opcao != 8)
                {
                    // Menu
                    Console.WriteLine("\n==========SISTEMA DE GESTÃO DE DISTRIBUIDORA==========");
                    Console.WriteLine("Digite o número de uma das opções do menu:");
                    Console.WriteLine("1. Cadastrar Produto");
                    Console.WriteLine("2. Cadastrar Clinte");
                    Console.WriteLine("3. Cadastrar Pedido");
                    Console.WriteLine("4. Consultar Produtos");
                    Console.WriteLine("5. Consultar Pedidos");
                    Console.WriteLine("6. Consultar Itens do Pedido");
                    Console.WriteLine("7. Cancelar Pedido");
                    Console.WriteLine("8. Sair");
                    Console.WriteLine("=======================================================");
                    opcao = int.Parse(Console.ReadLine());

                    switch (opcao)
                    {
                        case 1:
                            // Entrada de dados
                            Console.Write("\nDigite o nome do produto: ");
                            string nome_produto = Console.ReadLine();

                            Console.Write("Digite a categoria do produto: ");
                            string categoria = Console.ReadLine();

                            Console.Write("Digite a descrição do produto: ");
                            string descricao = Console.ReadLine();

                            Console.Write("Digite o preço do produto: R$");
                            double preco = double.Parse(Console.ReadLine());

                            Console.Write("Digite a quantidade do produto: ");
                            int quantidade = int.Parse(Console.ReadLine());

                            // Adicionar produto ao conjunto
                            produtos.Add(new Produto(nome_produto, categoria, descricao, preco, quantidade));

                            Console.WriteLine($"\nO produto {nome_produto} foi cadastrado com sucesso!");

                            break;

                        case 2:
                            Console.Write("\nDigite o nome do Cliente: ");
                            string nome_cliente = Console.ReadLine();

                            Console.Write("Digite o CPF do Cliente: ");
                            string CPF = Console.ReadLine();

                            Console.Write("Digite a data do cadastro (dd/MM/yyyy): ");
                            string data_entrada = Console.ReadLine();

                            if (DateTime.TryParse(data_entrada, new CultureInfo("pt-BR"), DateTimeStyles.None, out DateTime data))
                            {

                            }
                            else
                            {
                                Console.WriteLine("Formato de data Inválido");
                            }

                            clientes.Add(CPF, new Cliente(nome_cliente, CPF, data));

                            Console.WriteLine($"\nO cliente {nome_cliente} foi cadastrado com sucesso!");

                            break;

                        case 3:
                            Console.Write("Digite o CPF do Cliente que fez o pedido: ");
                            CPF = Console.ReadLine();

                            // Entrada de dados do cliente
                            // "TryGetValue" localiza a chave e recupera o valor associado.
                            if (clientes.TryGetValue(CPF, out Cliente cliente))
                            {
                                Console.WriteLine($"\nCliente encontrado: {cliente.Nome}\n");
                            }
                            else
                            {
                                Console.WriteLine("\nCliente não encontrado!\n");
                                return;
                            }

                            Console.Write("Digite a data do pedido (dd/MM/yyyy): ");
                            data_entrada = Console.ReadLine();

                            if (DateTime.TryParse(data_entrada, new CultureInfo("pt-BR"), DateTimeStyles.None, out DateTime data_pedido))
                            {
                                if (data_pedido < cliente.DataCadastro)
                                {
                                    throw new ArgumentOutOfRangeException(nameof(data_pedido), "A data do pedido não pode ser anterior à de Cadastro");
                                }
                            }
                            else
                            {
                                Console.WriteLine("Formato de data Inválido");
                                return;
                            }

                            Pedido pedido = new Pedido(cliente, data_pedido);

                            pedidoService.AdicionarPedido(pedido);

                            // Entrada de dados dos pedidos
                            Console.Write($"\nQuantos itens o cliente {cliente.Nome} selecionou? ");
                            int itens = int.Parse(Console.ReadLine());

                            for (int i = 0; i < itens; i++)
                            {
                                Console.Write("\nDigite o nome do Produto: ");
                                nome_produto = Console.ReadLine();

                                // Encontrando produto no Set de Produto
                                Produto produto = produtos.FirstOrDefault(p => p.Nome == nome_produto);

                                // Verificando se o produto foi encontrado
                                if (produto == null)
                                {
                                    Console.WriteLine("\nProduto não encontrado!");
                                    return;
                                }
                                else
                                {
                                    Console.WriteLine($"\nProduto encontrado: Id: {produto.Id} | Nome: {produto.Nome}");
                                }

                                Console.Write("Digite a quantidade de itens do Produto: ");
                                int qtd = int.Parse(Console.ReadLine());

                                // A alteração da variável "Pedido" também reflete no HashSet
                                pedido.AdicionarItensPedido(produto, qtd);
                            }

                            // Valor total
                            Console.WriteLine($"\nValor total do pedido: R${pedido.CalcularPedido():F2}");

                            break;

                        case 4:
                            // Listagem dos produtos
                            Console.WriteLine("\nProdutos:");
                            foreach (Produto p in produtos)
                            {
                                Console.WriteLine(p);
                            }

                            // Controle de Estoque
                            Console.Write("\nDeseja retirar ou adicionar uma quantidade de produtos?(sim/não) ");
                            string resp = Console.ReadLine();

                            if(resp.ToLower() == "sim")
                            {
                                Console.WriteLine("Digite 'retirar' ou 'adicionar': ");
                                string resp2 = Console.ReadLine();

                                if (resp2.ToLower() == "retirar")
                                {
                                    Console.Write("\nDigite o nome do Produto: ");
                                    nome_produto = Console.ReadLine();

                                    // Encontrando produto no Set de Produto
                                    Produto produto = produtos.FirstOrDefault(p => p.Nome == nome_produto);

                                    // Verificando se o produto foi encontrado
                                    if (produto == null)
                                    {
                                        Console.WriteLine("\nProduto não encontrado!");
                                        return;
                                    }
                                    else
                                    {
                                        Console.WriteLine($"\nProduto encontrado: {produto.Id} | {produto.Nome}");
                                    }

                                    // Quantidade a ser retirada
                                    Console.Write("\nDigite a quantidade de produtos a ser retirada: ");
                                    int qtd = int.Parse(Console.ReadLine());

                                    produto.RetirarProduto(qtd);
                                }
                                else if (resp2.ToLower() == "adicionar")
                                {
                                    Console.Write("\nDigite o nome do Produto: ");
                                    nome_produto = Console.ReadLine();

                                    // Encontrando produto no Set de Produto
                                    Produto produto = produtos.FirstOrDefault(p => p.Nome == nome_produto);

                                    // Verificando se o produto foi encontrado
                                    if (produto == null)
                                    {
                                        Console.WriteLine("\nProduto não encontrado!");
                                        return;
                                    }
                                    else
                                    {
                                        Console.WriteLine($"\nProduto encontrado: {produto.Id} | {produto.Nome}");
                                    }

                                    // Quantidade a ser adicionada
                                    Console.Write("\nDigite a quantidade de produtos a ser adicionada: ");
                                    int qtd = int.Parse(Console.ReadLine());

                                    produto.AdicionarProduto(qtd);
                                }
                                else
                                {
                                    Console.WriteLine("\nResposta Errada, Digite 'Retirar' ou 'Adicionar'");
                                    Console.WriteLine("Tente Novamente!\n");
                                }
                            } 
                            else if(resp.ToLower() == "não")
                            {

                            }
                            else
                            {
                                Console.WriteLine("\nResposta errada, digite 'sim' ou 'não'!");
                            }

                            break;

                        case 5:
                            Console.WriteLine("Pedidos:");
                            pedidoService.ConsultarPedidos();

                            break;

                        case 6:
                            Console.Write("Informe o Id do Pedido: ");
                            int id = int.Parse(Console.ReadLine());

                            pedidoService.ConsultarItensPedido(id);

                            break;

                        case 7:
                            Console.Write("Informe o Id do Pedido: ");
                            id = int.Parse(Console.ReadLine());

                            pedidoService.CancelarPedido(id);

                            break;

                        case 8:
                            Console.WriteLine("\nEncerrando o programa..\n");
                            break;

                        default:
                            Console.WriteLine("\nOpção inválida, tente novamente!\n");
                            break;
                    }
                }
            }
            catch (FormatException e)
            {
                Console.WriteLine("Erro de formatação: " + e.Message);
            }

        }
    }
}
