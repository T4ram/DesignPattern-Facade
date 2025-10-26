using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FastFood.Model
{
    public class Combo
    {
        public IItemCombo Burger { get; }
        public IItemCombo Bebida { get; }
        public IItemCombo Sobremesa { get; }

        public Combo(IItemCombo burger, IItemCombo bebida, IItemCombo sobremesa)
        {
            Burger = burger;
            Bebida = bebida;
            Sobremesa = sobremesa;
        }
        
        public double PrecoTotal => Burger.Preco + Bebida.Preco + Sobremesa.Preco;
    }
}