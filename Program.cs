using System.Text;
using hospedagem.Models;



Console.OutputEncoding = Encoding.UTF8;

// Lista para guardar hóspedes
List<Pessoa> hospedes = new List<Pessoa>();

// Suíte que será usada na reserva
Suite suite = null;

// Reserva que será criada
Reserva reserva = null;

bool continua = true;

while (continua)
{
    Console.Clear();
    Console.WriteLine("Seja bem-vindo ao sistema de reservas de hotel!");
    Console.WriteLine("1 - Cadastrar nova reserva");
    Console.WriteLine("2 - Cadastrar nova suíte");
    Console.WriteLine("3 - Ver quantidade de hóspedes");
    Console.WriteLine("4 - Sair");
    Console.Write("Escolha uma opção: ");
    string opcao = Console.ReadLine();

    switch (opcao)
    {
        case "1":
            if (suite == null)
            {
                Console.WriteLine("⚠ Nenhuma suíte cadastrada! Cadastre primeiro.");
                Console.ReadKey();
                break;
            }

            hospedes.Clear();
            Console.Write("Quantos hóspedes deseja cadastrar? ");
            int qtd = int.Parse(Console.ReadLine());

            for (int i = 0; i < qtd; i++)
            {
                Console.Write($"Digite o nome do hóspede {i + 1}: ");
                string nome = Console.ReadLine();
                Console.Write($"Digite o sobrenome do hóspede {i + 1}: ");
                string sobrenome = Console.ReadLine();
                hospedes.Add(new Pessoa(nome, sobrenome));
            }

            Console.Write("Quantos dias reservados? ");
            int dias = int.Parse(Console.ReadLine());

            reserva = new Reserva(diasReservados: dias);
            reserva.CadastrarSuite(suite);
            reserva.CadastrarHospedes(hospedes);

            Console.WriteLine("✅ Reserva cadastrada com sucesso!");
            Console.ReadKey();
            break;

        case "2":
            Console.Write("Digite o tipo da suíte: ");
            string tipo = Console.ReadLine();
            Console.Write("Digite a capacidade da suíte: ");
            int capacidade = int.Parse(Console.ReadLine());
            Console.Write("Digite o valor da diária: ");
            decimal valor = decimal.Parse(Console.ReadLine());

            suite = new Suite(tipoSuite: tipo, capacidade: capacidade, valorDiaria: valor);
            Console.WriteLine("✅ Suíte cadastrada com sucesso!");
            Console.ReadKey();
            break;

        case "3":
            if (reserva == null)
            {
                Console.WriteLine("⚠ Nenhuma reserva encontrada!");
            }
            else
            {
                Console.WriteLine($"Hóspedes: {reserva.ObterQuantidadeHospedes()}");
                Console.WriteLine($"Valor total da diária: {reserva.CalcularValorDiaria():C}");
            }
            Console.ReadKey();
            break;

        case "4":
            continua = false;
            break;

        default:
            Console.WriteLine("⚠ Opção inválida!");
            Console.ReadKey();
            break;
    }
}
