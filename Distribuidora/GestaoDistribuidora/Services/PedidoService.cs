using GestaoDistribuidora.Entidades;
using System;

namespace GestaoDistribuidora.Services
{
    internal class PedidoService
    {
        // Lista de pedidos
        List<Pedido> pedidos = new List<Pedido>();

        // Métodos
        public void AdicionarPedido(Pedido pedido)
        {
            pedidos.Add((pedido));
        }

        public void ConsultarPedidos()
        {
            if(pedidos.Count == 0)
            {
                Console.WriteLine("\nA lista de pedidos está vazia!\n");
                return;
            }

            foreach(Pedido pedido in pedidos)
            {
                Console.WriteLine(pedido);
            }
        }

        public void CancelarPedido(int id)
        {
            // Busca a posição do pedido a ser cancelado
            int index = pedidos.FindIndex(p => p.Id == id);

            // Pedido não encontrado
            if(index == -1)
            {
                throw new KeyNotFoundException($"O pedido com Id {id} não foi encontrado.");
            }

            pedidos.RemoveAt(index);
            Console.WriteLine($"\nO Pedido de Id {id} foi cancelado.\n");
        }

        public void ConsultarItensPedido(int id)
        {
            // Busca do pedido
            int index = pedidos.FindIndex(p => p.Id == id);

            // Pedido não encontrado
            if (index == -1)
            {
                throw new KeyNotFoundException($"O pedido com Id {id} não foi encontrado.\n");
            }

            // Listar itens do pedido com Id
            Console.WriteLine($"\nPedido de {pedidos[index].Cliente.Nome}");
            pedidos[index].ListarItensPedido();
        }
    }
}
