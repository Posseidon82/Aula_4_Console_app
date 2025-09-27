namespace Aula_4_Console_app
{
    public class Produto
    {
        public string Nome { get; set; }
        private double preco;
        public double Preco
        {
            get { return preco; }
            set
            {
                if (value < 0)
                    throw new ArgumentException("O valor informado não pode ser negativo.");
                else
                    preco = value;

            }
        }

        public void ExibirMenu()
        {
            while (true)
            {
                Console.WriteLine("<<< Cadastro de Produtos >>>");
                Console.WriteLine();

                Produto produto = new Produto();

                bool validado = false;

                do
                {
                    Console.WriteLine("Digite um nome para o produto e tecle ENTER: ");
                    string nome = Console.ReadLine();
                    Console.WriteLine();

                    if (nome.Trim().Length < 1)
                    {
                        Console.WriteLine("O nome do produto não pode ser vazio e deve conter ao menos 1 caractere");
                        Console.WriteLine("Pressione ENTER para continuar...");
                        Console.ReadLine();
                        Console.Clear();
                    }
                    else
                    {
                        produto.Nome = nome;
                        validado = true;
                        break;
                    }
                } while (validado == false);

                validado = false;
                do
                {
                    Console.WriteLine("Digite um preço para o produto e tecle ENTER: ");
                    double preco = Convert.ToDouble(Console.ReadLine());
                    try
                    {
                        produto.Preco = preco;
                        Console.WriteLine();
                        Console.WriteLine($"Produto cadastrado: {produto.Nome} - R$ {produto.Preco:F2}");
                        Console.WriteLine();
                        Console.WriteLine("Pressione ENTER para continuar...");
                        Console.ReadLine();
                        validado = true;
                        Console.Clear();
                        return;
                    }
                    catch (ArgumentException ex)
                    {
                        Console.WriteLine(ex.Message);
                        Console.WriteLine();
                        Console.WriteLine("Pressione ENTER para continuar...");
                        Console.ReadLine();
                    }
                    Console.WriteLine();

                } while (validado == false);
            }
        }
    }
}
