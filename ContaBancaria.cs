namespace Aula_4_Console_app
{
    public class ContaBancaria
    {
        private double _saldo;

        public void Depositar (double valor)
        {
            _saldo += valor;
        }

        public bool Sacar (double valor)
        {
            if (valor > _saldo)
            {
                Console.WriteLine();
                Console.WriteLine("Saldo insuficiente.");

                return false;
            }

            _saldo -= valor;
            return true;
        }

        public double ExibirSaldo ()
        {
            return _saldo;
        }

        public void ExibirMenu()
        {
            ContaBancaria conta = new ContaBancaria();

            while (true)
            {
                Console.WriteLine("<<< Conta Bancária >>>");
                Console.WriteLine();
                Console.WriteLine("Selecione a operação que deseja realizar: ");
                Console.WriteLine("1 - Depositar");
                Console.WriteLine("2 - Sacar");
                Console.WriteLine("3 - Exibir Saldo");
                Console.WriteLine("0 - Voltar ao menu principal");
                Console.WriteLine();
                Console.Write("Opção: ");
                string opcao = Console.ReadLine();
                Console.Clear();

                if (opcao == "0")
                {
                    break;
                }
                else
                {
                    if (opcao == "1")
                    {
                        Console.WriteLine("Digite o valor que deseja depositar e tecle ENTER: ");
                        double valor = Convert.ToDouble(Console.ReadLine());

                        conta.Depositar(valor);

                        Console.WriteLine();
                        Console.WriteLine($"Depósito de R$ {valor:F2} realizado com sucesso!");
                        LimparTela();
                    }
                    else if (opcao == "2")
                    {
                        Console.WriteLine("Digite o valor que deseja sacar e tecle ENTER: ");
                        double valor = Convert.ToDouble(Console.ReadLine());
                        if (conta.Sacar(valor))
                        {
                            Console.WriteLine();
                            Console.WriteLine($"Saque de R$ {valor:F2} realizado com sucesso!");
                        }
                        LimparTela();
                    }
                    else if (opcao == "3")
                    {
                        double saldo = conta.ExibirSaldo();
                        Console.WriteLine($"Seu saldo atual é de R$ {saldo:F2}");
                        LimparTela();
                    }
                    else 
                    {
                        Console.WriteLine("Opção inválida. Pressione ENTER para continuar...");
                        Console.ReadLine();
                        Console.Clear();
                    }
                }
            }
        }

        private static void LimparTela()
        {
            Console.WriteLine();
            Console.WriteLine("Pressione ENTER para continuar...");
            Console.ReadLine();
            Console.Clear();
        }
    }
}
