namespace aula12;

public class Pessoa
{

    public string nome;
    public int idade;
    public string nacionalidade;
    public bool namorando;


    public Pessoa(string nome, int idade, bool namorando)
    {
        this.nome = nome;
        this.idade = idade;
        this.namorando = true;
    }




    public string statusSolteiro()
    {
        string status = "";
        if (namorando == true)
        {
            status = "namorando";
            return status;
        }
        else
        {


            status = "solteiro";
            return status;
        }
    }

    public void informacaoPessoa()
    {
        Console.WriteLine("------------ INFORMAÇÕES PESSOAL -------------------");

        Console.WriteLine("NOME:" + nome);
        Console.WriteLine("IDADE:" + idade);
        Console.WriteLine("Namorando" + namorando);
        Console.WriteLine("Nacionalidade:" + nacionalidade);
    }



}