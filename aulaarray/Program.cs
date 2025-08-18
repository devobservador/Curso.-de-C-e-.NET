namespace aulaarray;

public class Program
{
    public static void Main()
    {


        int[] array_Um = { 1, 2, 3, 5, 7 };
        int[] array_Dois = { 1, 2, 3, 17, 20 };

        int auxiliarUm = 0;
        int auxiliarDois = 0;

        for (int i = 0; i < array_Um.Length; i++)
        {
            for (int j = 0; j < array_Dois.Length; i++)
            {
                if (array_Um[i] == array_Dois[j])
                {
                    auxiliarUm = array_Um[i];
                    auxiliarDois = array_Dois[j];
                    int[] novoArray = { auxiliarUm, auxiliarDois };
                    for (int k = 0; k < novoArray.Length; k++)
                    {
                        Console.WriteLine("Números iguais:" + novoArray[k]);
                    }
                }
               








            }
        }
    }
}
        

