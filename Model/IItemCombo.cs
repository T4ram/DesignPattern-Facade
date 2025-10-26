using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FastFood.Model
{
    public interface IItemCombo
    {
        string Nome { get; }
        double Preco { get; }
    }
}       