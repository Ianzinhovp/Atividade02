using System;

class Program
{
    static void Main()
    {
        int opcao;

        do
        {
            Console.WriteLine("\n=== Lista de Exercícios – Sintaxe Básica em C# ===");
            Console.WriteLine("1 - Média de 3 notas");
            Console.WriteLine("2 - Conversão de Celsius para Fahrenheit");
            Console.WriteLine("3 - Área do Quadrado");
            Console.WriteLine("4 - Área do Triângulo");
            Console.WriteLine("5 - Área do Círculo");
            Console.WriteLine("6 - Perímetro do Retângulo");
            Console.WriteLine("0 - Sair");
            Console.Write("Escolha uma opção: ");

            opcao = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine();

            switch (opcao)
            {
                case 1:
                    // Média de 3 notas
                    Console.WriteLine("Digite a primeira nota:");
                    double n1 = Convert.ToDouble(Console.ReadLine());

                    Console.WriteLine("Digite a segunda nota:");
                    double n2 = Convert.ToDouble(Console.ReadLine());

                    Console.WriteLine("Digite a terceira nota:");
                    double n3 = Convert.ToDouble(Console.ReadLine());

                    double media = (n1 + n2 + n3) / 3;
                    Console.WriteLine($"A média das 3 notas é: {media}\n");
                    break;

                case 2:
                    // Celsius -> Fahrenheit
                    Console.WriteLine("Digite a temperatura em Celsius:");
                    double celsius = Convert.ToDouble(Console.ReadLine());

                    double fahrenheit = (celsius * 9 / 5) + 32;
                    Console.WriteLine($"{celsius}°C equivalem a {fahrenheit}°F\n");
                    break;

                case 3:
                    // Área do Quadrado
                    Console.WriteLine("Digite o lado do quadrado:");
                    double lado = Convert.ToDouble(Console.ReadLine());

                    double areaQuadrado = lado * lado;
                    Console.WriteLine($"A área do quadrado é: {areaQuadrado}\n");
                    break;

                case 4:
                    // Área do Triângulo
                    Console.WriteLine("Digite a base do triângulo:");
                    double baset = Convert.ToDouble(Console.ReadLine());

                    Console.WriteLine("Digite a altura do triângulo:");
                    double alturat = Convert.ToDouble(Console.ReadLine());

                    double areaTriangulo = (baset * alturat) / 2;
                    Console.WriteLine($"A área do triângulo é: {areaTriangulo}\n");
                    break;

                case 5:
                    // Área do Círculo
                    const double PI = 3.14159;
                    Console.WriteLine("Digite o raio do círculo:");
                    double raio = Convert.ToDouble(Console.ReadLine());

                    double areaCirculo = PI * raio * raio;
                    Console.WriteLine($"A área do círculo é: {areaCirculo}\n");
                    break;

                case 6:
                    // Perímetro do Retângulo
                    Console.WriteLine("Digite a largura do retângulo:");
                    double largura = Convert.ToDouble(Console.ReadLine());

                    Console.WriteLine("Digite a altura do retângulo:");
                    double altura = Convert.ToDouble(Console.ReadLine());

                    double perimetro = 2 * (largura + altura);
                    Console.WriteLine($"O perímetro do retângulo é: {perimetro}\n");
                    break;

                case 0:
                    Console.WriteLine("Saindo... Até mais!");
                    break;

                default:
                    Console.WriteLine("Opção inválida! Tente novamente.\n");
                    break;
            }

        } while (opcao != 0);
    }
}
