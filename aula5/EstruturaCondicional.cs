namespace aula5;

public class EstruturaCondicional
{
    public static void Main()
    {

        Console.WriteLine(" ------------ Verificador de Números Pares ou Impares ------------------");
        Console.WriteLine("digite um número");
        int number = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("O número digitado é ................");
        if (number % 2 == 0)
        {
            Console.WriteLine("Par:" + number);
        }
        else
        {
            Console.WriteLine("Impar:" + number);

        }
        
      
    }
}