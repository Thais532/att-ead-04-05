namespace HelloWorld
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("fale sua idade: ");

            int idade = int.Parse(Console.ReadLine());

            if (idade >= 0 && idade <= 11)

            {
                Console.WriteLine("Você é uma criança");
            }

            else if (idade >= 12 && idade <= 18)

            {
                Console.WriteLine("Você é um(a) adolescente");
            }

            else if (idade >= 19 && idade <= 60)

            {
                Console.WriteLine("Você é um(a) adulto");
            }

            else

            {
                Console.WriteLine("Você é uma pessoa idosa");
            }

        }
    }
}
