using System.Security.Cryptography;

namespace aula15;

public class main
{
    public static void Main()
    {

        Console.WriteLine(" -------------- BANCO SAMUEL REALIZE SUAS OPERAÇÕES FINANCEIRA --------------");
        BancoOperacao bancoOperacao = new BancoOperacao();
        bancoOperacao.nomeCliente = "Samuel Campos";
        Boolean iniciar = true;
        string resposta = "";

        while (iniciar)
        {
            Console.WriteLine(" --------- DIGITE 1 PARA SACAR SALDO: ------");
            Console.WriteLine(" --------- DIGITE 2 PARA TRANSFERI O SALDO SALDO: ------");
            Console.WriteLine(" --------- DIGITE 3 PARA INFORMAÇÕES DA CONTA  ------");
            Console.WriteLine(" --------- DIGITE 4 PARA SAIR  ------");


            String opcao = Console.ReadLine();
            if (opcao.Equals("1"))
            {
                Console.WriteLine("Me informe o valor que deseja sacar");
                double valorSaque = Int32.Parse(Console.ReadLine());
                double sacar = bancoOperacao.sacarSaldo(valorSaque);
                Console.WriteLine(sacar);

                Console.Write("Deseja continuar a operação ? s ou n");
                resposta = Console.ReadLine();

                if (resposta.Equals("n"))
                {
                    iniciar = false;
                }
                else
                {
                    iniciar = true;
                }

            }
            else if (opcao.Equals("2"))
            {
                Console.WriteLine("Me informe o valor que deseja sacar");
                double valorTranferir = Int32.Parse(Console.ReadLine());
                double transferir = bancoOperacao.tranferirSaldo(valorTranferir);
                Console.WriteLine(transferir);

                Console.Write("Deseja continuar a operação ? s ou n");
                resposta = Console.ReadLine();
                if (resposta.Equals("n"))
                {
                    iniciar = false;
                }
                else
                {
                    iniciar = true;
                }

            }
            else if (opcao.Equals("3"))
            {
                bancoOperacao.exibirDadosConta();
                Console.Write("Deseja continuar a operação ? s ou n");
                resposta = Console.ReadLine();
                if (resposta.Equals("n"))
                {
                    iniciar = false;

                }
                else
                {
                    iniciar = true;
                }


            }
            else
            {
                iniciar = false;
            }





        }

        Console.WriteLine("AGRADECEMOSA SUA PARTICAPAÇÃO CLIENTE" + bancoOperacao.nomeCliente);

    }
}