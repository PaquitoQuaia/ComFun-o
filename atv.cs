using System;
using System.Globalization;
using System.Threading;

namespace AppRestaurante
{
    class ComFuncao
    {
        // 1ª FUNÇÃO
        static double ProcessarPedido(int numero)
        {
            Console.Write($"Pedido {numero} - quantos itens? ");
            int qtd = int.Parse(Console.ReadLine());

            double total = 0;

            for (int i = 1; i <= qtd; i++)
            {
                Console.Write($"  Item {i}: R$ ");
                total += double.Parse(Console.ReadLine());
            }

            // Desconto de 10% para pedidos acima de R$ 80,00
            if (total > 80)
                total -= total * 0.10;

            return total;
        }

        // 2ª FUNÇÃO
        static void ExibirComprovante(int numero, string garcom, double total)
        {
            Console.WriteLine("---------------------------");
            Console.WriteLine($" COMPROVANTE - Pedido {numero}");
            Console.WriteLine("---------------------------");
            Console.WriteLine($"Garçom: {garcom}");
            Console.WriteLine($"Total: R$ {total:F2}");
            Console.WriteLine("---------------------------");
            Console.WriteLine();
        }

        // 3ª FUNÇÃO
        static void ExibirResumoTurno(double[] totais, string garcom)
        {
            double totalGeral = 0;

            Console.WriteLine("===========================");
            Console.WriteLine("      RESUMO DO TURNO");
            Console.WriteLine("===========================");
            Console.WriteLine($"Garçom: {garcom}");
            Console.WriteLine();

            for (int i = 0; i < totais.Length; i++)
            {
                Console.WriteLine($"Pedido {i + 1}: R$ {totais[i]:F2}");
                totalGeral += totais[i];
            }

            Console.WriteLine("---------------------------");
            Console.WriteLine($"TOTAL GERAL: R$ {totalGeral:F2}");
            Console.WriteLine("===========================");
        }

        static void Main(string[] args)
        {
            Thread.CurrentThread.CurrentCulture = new CultureInfo("pt-BR");

            Console.WriteLine("=== RESTAURANTE INDIANA JULIOS ===");
            Console.WriteLine();

            Console.Write("Nome do Indiano: ");
            string garcom = Console.ReadLine();

            Console.Write("Quantos pedidos no turno? ");
            int qtdPedidos = int.Parse(Console.ReadLine());

            Console.WriteLine();

            // Cria o vetor
            double[] totais = new double[qtdPedidos];

            // Processa todos os pedidos
            for (int i = 0; i < qtdPedidos; i++)
            {
                totais[i] = ProcessarPedido(i + 1);
                ExibirComprovante(i + 1, garcom, totais[i]);
            }

            // Exibe o resumo do turno
            ExibirResumoTurno(totais, garcom);
        }
    }
}
