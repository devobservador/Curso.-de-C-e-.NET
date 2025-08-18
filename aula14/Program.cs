namespace aula14;

public class Pessoa
{

    public int idade;
    public string nome;


    // 1. Método com retorno

    public string verificarMaioridade()
    {
        if (idade > 17)
        {
            string maiorIdade = "18 anos";
            return maiorIdade;
        }
        else
        {
            string maiorIdade = "menor de idade";
            return maiorIdade;
        }
    }

    public bool veficarPalindromo(String palavra)
    {
        String comparar = "";
        bool verificar;
        for (int i = palavra.Length - 1; i >= 0; i--)
        {
            comparar += palavra[i];
        }

        return verificar = comparar.Equals(palavra);

    }






}