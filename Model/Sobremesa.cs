using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FastFood.Model
{
    public class Sobremesa : IItemCombo
    {
        public string Nome { get; }
        public double Preco { get; }

        public Sobremesa(string nome, double preco)
        {
            Nome = nome;
            Preco = preco;
        }

        public override string ToString()
        {
            return $"{Nome} ({Preco:C2})";
        }
    }
}