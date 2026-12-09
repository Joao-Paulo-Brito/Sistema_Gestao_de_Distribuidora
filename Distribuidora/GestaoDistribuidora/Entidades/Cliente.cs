using System;

namespace GestaoDistribuidora.Entidades
{
    internal class Cliente
    {
        // Contador compartilhado entre todos os objetos
        private static int contadorId = 0;

        // Atributos
        public int Id { get; set; }
        public string Nome { get; set; }
        public string CPF { get; set; }
        public DateTime DataCadastro { get; set; }

        // Construtor
        public Cliente(string nome, string cpf, DateTime dataCadastro)
        {
            Id = ++contadorId;
            Nome = nome;
            CPF = cpf;
            DataCadastro = dataCadastro;
        }

        // GetHashCode e Equals para impedir o cadastro de clientes com o mesmo CPF
        public override bool Equals(object obj)
        {
            if(!(obj is Cliente))
            {
                return false;
            }

            Cliente outro = obj as Cliente;

            return CPF.Equals(outro.CPF);
        }

        public override int GetHashCode()
        {
            return CPF.GetHashCode();
        }
    }
}
