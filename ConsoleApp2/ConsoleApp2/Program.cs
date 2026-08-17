class Program
{

    static void Main(string[] args)
    {
        Console.WriteLine("Digite um numero: ");
        string numero = Console.ReadLine();
        Console.WriteLine("Digite outro numero:");
        string numero2 = Console.ReadLine();

        Console.WriteLine("Digite sua Nota: ");
        string nota = Console.ReadLine();
        Console.WriteLine("Digite sua Nota:");
        string nota2 = Console.ReadLine();
        Console.WriteLine("Digite sua Nota :");
        string nota3 = Console.ReadLine();


      

        int soma = int.Parse(numero) + int.Parse(numero2);
        int subtracao = int.Parse(numero) - int.Parse(numero2);
        int multiplicacao = int.Parse(numero) * int.Parse(numero2);
        int divisao = int.Parse(numero) / int.Parse(numero2);
        int a = int.Parse(numero);
        int b = int.Parse(numero2);

        int notaFinal = (int.Parse(nota) + int.Parse(nota2) + int.Parse(nota3)) / 3;

        int? numroValido = null;
        int valor = numroValido ?? 0;


        double valorOriginal = 15.78;
        int valorTruncado = (int)valorOriginal;







        if (int.TryParse(numero, out a) && int.TryParse(numero2, out b))
        {
            Console.WriteLine("Os números digitados são válidos.");
        }
        else
        {
            Console.WriteLine("Os números digitados não são válidos.");
        }

        Console.WriteLine("Resultado da soma é esta: " + soma);
        Console.WriteLine("Resultado da subtração é esta: " + subtracao);
        Console.WriteLine("Resultado da multiplicação é esta: " + multiplicacao);
        Console.WriteLine("Resultado da divisão é esta: " + divisao);
        Console.WriteLine("Resultado da média das notas é esta: " + notaFinal);

        

        if (notaFinal >= 6)
        {
            Console.WriteLine("Aprovado");
        }
        else
        {
            Console.WriteLine("Reprovado");
        }



        Console.ReadLine();
    }
}