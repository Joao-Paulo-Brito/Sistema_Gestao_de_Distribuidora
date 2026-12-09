using System;

namespace GestaoDistribuidora.Entidades
{
    internal class Pedido
    {
        // Contador compartilhado entre todos os objetos
        private static int contadorId = 0;

        // Atributos
        public int Id { get; set; }
        public Cliente Cliente { get; set; }
        public DateTime Data { get; set; }
        public double ValorTotal { get; set; }
        // Lista de itens pedidos
        List<ItemPedido> itensPedidos = new List<ItemPedido>();

        // Construtor
        public Pedido(Cliente cliente, DateTime data)
        {
            Id = ++contadorId;
            Cliente = cliente;
            Data = data;
        }

        // Métodos
        public void AdicionarItensPedido(Produto produto, int quantidade)
        {
            itensPedidos.Add(new ItemPedido(produto, quantidade));

            // Retirar quantidade do produto do Estoque.
            produto.RetirarProduto(quantidade);
        }

        public double CalcularPedido()
        {
            ValorTotal = 0;

            foreach(ItemPedido item in itensPedidos)
            {
                ValorTotal += item.Quantidade * item.Produto.Preco;
            }

            return ValorTotal;
        }

        public void ListarItensPedido()
        {
            foreach(ItemPedido item in itensPedidos)
            {
                Console.WriteLine(item);
            }
        }

        public override string ToString()
        {
            return $"Id: {Id} | Cliente: {Cliente.Nome} | Data: {Data} | Valor Total: R${ValorTotal:F2}";
        }

    }
}
