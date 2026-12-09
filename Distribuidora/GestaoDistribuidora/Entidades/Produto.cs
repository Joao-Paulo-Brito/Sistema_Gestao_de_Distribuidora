using System;

namespace GestaoDistribuidora.Entidades
{
    internal class Produto
    {
        // Contador compartilhado entre todos os objetos
        /*Essa variável pertence à Classe, e não aos objetos, através do Static*/
        private static int contadorId = 0;

        // Atributos
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Categoria { get; set; }
        public string Descricao { get; set; }
        public double Preco { get; set; }
        public int Quantidade { get; set; }

        // Construtor
        public Produto(string nome, string categoria, string descricao, double preco, int quantidade)
        {
            // Cada vez que um objeto é instanciado, o "contadorId" aumenta em 1 e é atribuido ao "Id".
            Id = ++contadorId; 
            Nome = nome;
            Categoria = categoria;
            Descricao = descricao;

            if (preco < 0)
            {
                throw new ArgumentException("O preço deve ser igual ou maior que 0 reais", nameof(preco));
            }

            Preco = preco;

            if (quantidade < 0)
            {
                throw new ArgumentException("A quantidade do produto deve ser maior que 0", nameof(quantidade));
            }
            Quantidade = quantidade;
        }

        // Método
        public void AdicionarProduto(int qtd)
        {
            Quantidade += qtd;
        }

        public void RetirarProduto(int qtd)
        {
            Quantidade -= qtd;
        }

        public override string ToString()
        {
            return $"Id: {Id} | Produto: {Nome} | Categoria: {Categoria} | Quantidade: {Quantidade}";
        }
    }
}
