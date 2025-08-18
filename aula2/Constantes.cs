namespace aula2;

public class Constantes
{

    public static void Main()
    {

        // const para deixar o valor da variavel imútavel !
        // var não conseguimos trocar  o tipo da varivel
        // dynamic podemos trocar o tipo da variavel



        // declarando const e usando da forma correta 
        const int number = 10;
        Console.writeLine("Const -" + number);

        // o que não podemos fazer com a const    
        number = 15;
        number = "a";


        // declarando var e usando da forma correta

        var nome = "samuel";
        Console.writeLine("Const -" + nome);


        // o que não podemos fazer com o var 

        nome = 1;
        nome = true;


        //  declarando dynamic e usando da forma correta

        dynamic numeros = 10;
        numeros = "10";
        Console.writeLine("Const -" + numeros);

         

    }

}