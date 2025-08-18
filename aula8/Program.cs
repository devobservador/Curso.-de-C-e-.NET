namespace  aula8;

public class Program
{
    public static void Main()
    {

        // lista em .NET   
        // 1. Declaração com inicialização de valores

        List<String> carrosPopulares = new List<string>();

        // 2. Adicionando itens na lista
        carrosPopulares.Add("Celta");
        carrosPopulares.Add("Palio");
        carrosPopulares.Add("Uno");

        Console.WriteLine("---------------------------");

        foreach (String listCarro in carrosPopulares)
        {
            Console.WriteLine("lista de carros:" + listCarro);
        }


        // 3. Removendo itens de uma lista


        carrosPopulares.Remove("Uno");

        Console.WriteLine("---------------------------");

        foreach (String listCarro in carrosPopulares)
        {
            Console.WriteLine("lista de carros:" + listCarro);
        }


        // 4 . Acessando valores especificos"
        Console.WriteLine(carrosPopulares[0]);


        // 5. Contagem de elementos dentro de uma lista

        Console.WriteLine("Quantidade de carros dentro da lista:" + carrosPopulares.Count);

        // 6. Limpando a lista

        Console.WriteLine("Limpando  a lista");
        carrosPopulares.Clear();
        foreach (String listCarros in carrosPopulares)
        {
            Console.WriteLine("-" + listCarros);
        }
        {
            
        }


    }
}