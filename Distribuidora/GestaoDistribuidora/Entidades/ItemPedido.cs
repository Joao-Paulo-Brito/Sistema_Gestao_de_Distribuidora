using System;

namespace GestaoDistribuidora.Entidades
{
    internal class ItemPedido
    {
        public Produto Produto { get; set; }
        public int Quantidade { get; set; }

        // Construtor
        public ItemPedido(Produto produto, int quantidade)
        {
            Produto = produto;

            if (quantidade < 0)
            {
                throw new ArgumentException("A quantidade deve ser maior ou igual a 0", nameof(quantidade));
            }

            Quantidade = quantidade;
        }

        // Métodos
        public override string ToString()
        {
            return $"Produto: {Produto.Nome} | Quantidade: {Quantidade} | Preço Unitário: R${Produto.Preco:F2} | Total: R${(Quantidade * Produto.Preco):F2}";
        }

    }
}
