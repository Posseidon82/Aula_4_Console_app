namespace Aula_4_Console_app
{
    public class Conversor
    {
        public double CelsiusParaFahrenheit(double celsius)
        {
            return (celsius * 9 / 5) + 32;
        }
        public double FahrenheitParaCelsius(double fahrenheit)
        {
            return (fahrenheit - 32) * 5 / 9;
        }

        public void ExibirMenu()
        {
            while (true)
            {
                Console.WriteLine("Selecione o tipo de conversão que deseja e tecle ENTER: ");
                Console.WriteLine("1 - Celsius para Fahrenheit");
                Console.WriteLine("2 - Fahrenheit para Celsius");
                Console.WriteLine("0 - Voltar ao menu principal");
                Console.WriteLine();
                Console.Write("Opção: ");
                string opcao = Console.ReadLine();

                if (opcao == "0")
                {
                    Console.Clear();
                    break;
                }
                else if (opcao != "1" && opcao != "2")
                {
                    Console.WriteLine();
                    Console.WriteLine("Opção inválida. Pressione ENTER para continuar...");
                    Console.ReadLine();
                    Console.Clear();
                }
                else
                {
                    Console.Clear();
                    Console.WriteLine($"Digite a temperatura em {(opcao == "1" ? "Celsius" : "Farenheit")} que deseja converter: ");
                    Console.WriteLine();
                    Console.Write("Temperatura: ");
                    double temperatura = Convert.ToDouble(Console.ReadLine());
                    Console.WriteLine();
                    Conversor conversor = new Conversor();
                    double resultado;

                    if (opcao == "1")
                    {
                        resultado = conversor.CelsiusParaFahrenheit(temperatura);
                        Console.WriteLine($"{temperatura:F2}°C é igual a {resultado:F2}°F");
                        LimparTela();
                    }
                    else if (opcao == "2")
                    {
                        resultado = conversor.FahrenheitParaCelsius(temperatura);
                        Console.WriteLine($"{temperatura:F2}°F é igual a {resultado:F2}°C");
                        LimparTela();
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
