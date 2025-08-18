namespace aula12;

public class main()
{


    public static void Main()
    {


        Pessoa pessoa = new Pessoa("samuel", 20, true);
        Pessoa pessoa1 = new Pessoa("Gustavo", 25, false);
        Pessoa pessoa2 = new Pessoa("Isabel", 22, false);
        

        String namorando = pessoa.statusSolteiro();
        Console.WriteLine(" namorando ?" + namorando);
        pessoa.informacaoPessoa();

        List<Pessoa> pessoaList = new List<Pessoa>();
        pessoaList.Add(pessoa);
        pessoaList.Add(pessoa1);
        pessoaList.Add(pessoa2);

        foreach (Pessoa plist in pessoaList)
        {
            Console.WriteLine("Nome:" + pessoaList);
        
        }


    }
    
    
}