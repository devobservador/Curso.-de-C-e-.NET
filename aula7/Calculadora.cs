namespace aula7;

public class Calculadora
{
    public static void Main()
    {


        Console.WriteLine(" ---------- Calculadora Simples ------------");
        Boolean iniciar = true;
        while (iniciar)
        {
            double operacao, numero_Um, numero_Dois, resultado;
            Console.WriteLine("Me informe o primeiro número:");
            numero_Um = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Me informe o segundo número:");
            numero_Dois = Convert.ToDouble(Console.ReadLine());

            // definindo a  operação

            Console.WriteLine("Digite o número da operação :");
            Console.WriteLine("1 - Adição");
            Console.WriteLine("2 - Subtração");
            Console.WriteLine("3 - Divisão ");
            Console.WriteLine("4 - Multiplicação");
            operacao = Convert.ToInt32(Console.ReadLine());

            if (operacao == 1)
            {
                resultado = numero_Um + numero_Dois;

            }
            else if (operacao == 2)
            {
                resultado = numero_Um - numero_Dois;
            }
            else if (operacao == 3)
            {
                resultado = numero_Um / numero_Dois;
            }
            else
            {
                resultado = numero_Um * numero_Dois;
            }

            Console.WriteLine("Resultado da operação é " + resultado);
            Console.WriteLine("Deseja continuar ? S ou N");
            String resposta = Console.ReadLine();
            if (resposta.Equals("S"))
            {
                iniciar = true;
            }
            else
            {
                Console.WriteLine("Agradecemos a sua participação");
                iniciar = false;
            }
        }


       

    }
}