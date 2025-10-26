using FastFood.Model;
using System;

namespace FastFood.Facade
{
    public class ComboFacade
    {
        private Combo _combo;

        /// <summary>
        /// Cria um combo baseado no código fornecido.
        /// </summary>
        /// <param name="codigo">Número do combo (1, 2 ou 3).</param>
        public void CriarCombo(int codigo)
        {
            _combo = null; // Reseta o combo anterior
            switch (codigo)
            {
                case 1:
                    // Combo Master
                    _combo = new Combo(
                        new Burger("Big Cheddar", 18.00),
                        new Bebida("Coca-Cola", 8.00),
                        new Sobremesa("Sundae", 9.90)
                    );
                    break;
                case 2:
                    // Super Combo
                    _combo = new Combo(
                        new Burger("Mega Bacon", 16.00),
                        new Bebida("Guaraná", 7.50),
                        new Sobremesa("Torta de Maçã", 9.00)
                    );
                    break;
                case 3:
                    // Combo Kids
                    _combo = new Combo(
                        new Burger("Mini Burger", 12.00),
                        new Bebida("Suco Laranja", 6.00),
                        new Sobremesa("Sorvete", 4.90)
                    );
                    break;
                default:
                    // O tratamento de erro é feito no cliente, mas poderíamos lançar uma exceção aqui.
                    Console.WriteLine("Código de combo inválido!");
                    break;
            }
        }

        /// <summary>
        /// Exibe todos os itens do combo criado.
        /// </summary>
        public void ExibirItens()
        {
            if (_combo == null)
            {
                Console.WriteLine("Nenhum combo foi criado ainda!");
                return;
            }

            Console.WriteLine("\n=== Detalhes do Pedido ===");
            Console.WriteLine($"🍔 Burger    : {_combo.Burger}");
            Console.WriteLine($"🥤 Bebida    : {_combo.Bebida}");
            Console.WriteLine($"🍰 Sobremesa : {_combo.Sobremesa}");
            Console.WriteLine("==========================");
        }

        /// <summary>
        /// Retorna o preço total do combo.
        /// </summary>
        /// <returns>O preço total ou 0 se nenhum combo foi criado.</returns>
        public double GetPrecoTotal()
        {
            if (_combo != null)
            {
                return _combo.PrecoTotal;
            }
            return 0.0;
        }
    }
}