namespace  aula11;

using System.IO;

public class Program
{
    public static void Main()
    {
            
        // Criando um Gerenciado de lista de compras


        // 1. primeiro vamos criar o local onde vai ser salvo o arquivo e criar o nome do arquivo
        string path = @"C:\CursoDotNet\aula11\";
        string file = "listasCompras.txt";
        string pathFile = path + file;

        // 2. Vamos criar nossa lista para armazenar as compras

        List<string> listasCompras = new List<string>();

        if (File.Exists(pathFile))
        {
            listasCompras.AddRange(File.ReadAllLines(pathFile));
        }

        // 3 . iniciar um loop com while para  a gente adicionar produtos na lista

        Boolean iniciar = true;
        while (iniciar)
        {
            Console.WriteLine("\n  ========= Lista de compras ===============");
            Console.WriteLine("1. Adicionar item:");
            Console.WriteLine("2. Remover item:");
            Console.WriteLine("3. Exibir lista:");
            Console.WriteLine("4. Sair:");
            string escolha = Console.ReadLine();

            // 1 . adicionar
            if (escolha.Equals("1"))
            {
                Console.WriteLine("me informe o item que deseja adicionar: ");
                string item = Console.ReadLine();

                if (!string.IsNullOrEmpty(item))
                {
                    listasCompras.Add(item);
                    File.AppendAllText(pathFile, item);
                    Console.WriteLine("item " + item + " adiocionado com sucesso");

                }
                else
                {
                    Console.WriteLine("Não pode ser vazio");
                }
                

            }

            // 2 . Remover
            else if (escolha.Equals("2"))
            {
                Console.WriteLine("me informe o item que deseja remover:");
                string removerItem = Console.ReadLine();
                Boolean removerItens =  listasCompras.Remove(removerItem);
                if (removerItens == true)
                {
                    Console.WriteLine("Item removido com sucesso");      
                }
                else
                {
                    Console.WriteLine("Item não pode ser removido");
                }


            }

            // 3 . Exibir lista
            else if (escolha.Equals("3"))
            {
                if (listasCompras.Count == 0)
                {
                    Console.WriteLine("Sua lista está vazia");
                }
                else
                {
                    foreach (String exibirLista in listasCompras) {
                        Console.WriteLine("produtos:" + exibirLista);  
                    }
                } 
            }

            // 4 . Sair

            else
            {
                iniciar = false;
            }
            

        }
        Console.WriteLine("Obrigados pelas compras !!!");


        

    }
    
}