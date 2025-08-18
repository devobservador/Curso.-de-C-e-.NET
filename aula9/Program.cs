namespace  aula9;

using System.IO;
public class Program
{
    public static void Main()
    {


        /* 1.  Criar um Arquivo
        String content = "hello Word";
        File.WriteAllText("file.txt", content);
        Console.WriteLine("Arquivo criado com sucesso");

        */

        //2 . Criar um arquivo em local específico


        String path = @"C:\Users\samue\OneDrive\Área de Trabalho\CursoDotNet\aula9\";
        String fileTxt = "Arquivo.txt";
        String pathArquivo = path + fileTxt;
        String conteudo = "oi lixos ambulantes";
        File.WriteAllText(pathArquivo, conteudo);




        //3 . modificar um arquivo  

        // 4 . Ler o arquivo

        String lerArquivo = File.ReadAllText(pathArquivo);
        Console.WriteLine("Trabalhando com arquivo" + lerArquivo);








    }
}
