namespace aula15;

public class BancoOperacao
{

    public double saldoAtual = 500;
    public string nomeCliente;

    public double sacarSaldo(double valor)
    {
        string mensagem = "";
        if (valor > saldoAtual)
        {
            mensagem = "saldo insuficiente para transação";
            return saldoAtual;
        }
        else if (valor <= saldoAtual)
        {
            saldoAtual -= valor;
            mensagem = "saldo retirado no valor de R$ " + saldoAtual + "Reais";
            return saldoAtual;
        }
        return saldoAtual;


    }

    public double tranferirSaldo(double valorTransferencia)
    {

            string mensagem = "";
        if (valorTransferencia > saldoAtual)
        {
            mensagem = "saldo insuficiente para transação";
            return saldoAtual;
        }
        else if (valorTransferencia <= saldoAtual)
        {
            saldoAtual -= valorTransferencia;
            mensagem = "saldo retirado no valor de R$ " + saldoAtual + "Reais";
            return saldoAtual;
        }
        return saldoAtual;



    }


    public void exibirDadosConta()
    {
        Console.WriteLine("Nome:" + nomeCliente);
        Console.WriteLine("Saldo atual:" + saldoAtual);
    }




}
