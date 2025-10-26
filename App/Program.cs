using FastFood.Facade;
using System;

namespace FastFood.App
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8; // Para exibir emojis corretamente

            Console.WriteLine("╔════════════════════════════════╗");
            Console.WriteLine("║   LANCHONETE FAST-FOOD        ║");
            Console.WriteLine("╚════════════════════════════════╝");
            Console.WriteLine("\n=== MENU DE COMBOS ===");
            Console.WriteLine("1 – Combo Master    (R$ 35,90)");
            Console.WriteLine("2 – Super Combo     (R$ 32,50)");
            Console.WriteLine("3 – Combo Kids      (R$ 22,90)");
            Console.WriteLine("0 – Sair");

            bool continuar = true;
            var facade = new ComboFacade(); // 'var' infere o tipo ComboFacade

            while (continuar)
            {
                Console.Write("\nSua escolha: ");
                // Usamos int.TryParse para uma conversão segura da entrada do usuário
                if (int.TryParse(Console.ReadLine(), out int escolha))
                {
                    switch (escolha)
                    {
                        case 0:
                            Console.WriteLine("Obrigado pela preferência!");
                            continuar = false;
                            break;

                        case 1:
                        case 2:
                        case 3:
                            facade.CriarCombo(escolha);
                            facade.ExibirItens();
                            Console.WriteLine($"\n💰 Total a pagar: {facade.GetPrecoTotal():C2}");
                            break;

                        default:
                            Console.WriteLine("❌ Opção inválida! Por favor, escolha um número do menu.");
                            break;
                    }
                }
                else
                {
                    Console.WriteLine("❌ Entrada inválida! Por favor, digite um número.");
                }
            }
        }
    }
}