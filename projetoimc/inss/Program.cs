using System;
class Program
{
    static void Main()
    {
        Console.Write("Digite o salário bruto: R$ ");
        double salario = double.Parse(Console.ReadLine());

        double aliquota = 0;
        double parcelaDeduzir = 0;

        if (salario <= 1100.00)
        {
            aliquota = 0.075;
            parcelaDeduzir = 0;
        }
        else if (salario <= 2203.48)
        {
            aliquota = 0.09;
            parcelaDeduzir = 16.50;
        }
        else if (salario <= 3305.22)
        {
            aliquota = 0.12;
            parcelaDeduzir = 82.604;
        }
        else if (salario <= 6433.57)
        {
            aliquota = 0.14;
            parcelaDeduzir = 148.708;
        }
        else
        {
            // teto máximo de contribuição
            Console.WriteLine("Desconto máximo (teto): R$ 751,97");
            return;
        }

        double desconto = salario * aliquota - parcelaDeduzir;

        Console.WriteLine($"\nAliquota aplicada: {aliquota * 100}%");
        Console.WriteLine($"Parcela a deduzir: R$ {parcelaDeduzir:F2}");
        Console.WriteLine($"Desconto do INSS: R$ {desconto:F2}");
    }
}

