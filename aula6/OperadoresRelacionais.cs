namespace aula6;

public class OperadoresRelacionais
{
    public static void Main()
    {

        Console.WriteLine(" -------- Operadores Relacionais ----------- ");

        // trabalhando com operador de igualdade
        Console.WriteLine("Operador de igualdade ==");
        int numero_Um = 10;
        int numero_Dois = 10;
        String result;
        if (numero_Um == numero_Dois)
        {
            result = "São iguais";
        }
        else
        {
            result = "São diferentes";
        }

        Console.WriteLine(result);

        // trabalhando com o operador de não igual

        int numero_Tres = 15;
        int numero_Quatro = 20;

        if (numero_Tres != numero_Quatro)
        {
            result = "São diferentes !=";
        }
        else
        {
            result = "São iguais";

        }

        Console.WriteLine(result);

        // operador maior e menor >,<


        int numero_Cinco = 15;
        int numero_Sete = 20;

        if (numero_Cinco > numero_Sete)
        {
            result = "Numero cinco é maior que número sete";
        }
        else
        {
            result = "Número cinco é menor que número sete";
        }
        
         Console.WriteLine(result);


        


    }
}