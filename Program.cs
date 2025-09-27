namespace Aula_4_Console_app
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("Selecione o programa que deseja executar: ");
                Console.WriteLine("1 - Conversor de Temperatura");
                Console.WriteLine("2 - Cadastro de Produtos");
                Console.WriteLine("3 - Conta Bancária");
                Console.WriteLine("0 - Sair");
                Console.WriteLine();

                Console.Write("Opção: ");
                string opcao = Console.ReadLine();
                Console.Clear();

                switch (opcao)
                {
                    case "0":
                        return;

                    case "1":
                        Conversor conversor = new Conversor();
                        conversor.ExibirMenu();
                        break;

                    case "2":
                        Produto produto = new Produto();
                        produto.ExibirMenu();
                        break;

                    case "3":
                        ContaBancaria conta = new ContaBancaria();
                        conta.ExibirMenu();
                        break;

                    default:
                        Console.WriteLine("Opção inválida. Pressione ENTER para continuar...");
                        break;
                }
            }
        }
    }
}
