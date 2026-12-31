using static System.Console;

class JogoCasa10

{
    public int TentativasRestantes {get; private set;}
    public string Nome {get; private set;} = "";
    public int PosiçãoJogador {get; private set;}


    public JogoCasa10(string nome)
    {
        Nome = nome;
        PosiçãoJogador = 0;
        TentativasRestantes = 5;
    }

    public void ExibirInformações()
    {
        WriteLine($"Jogador: {Nome}");
        WriteLine($"Posição atual: {PosiçãoJogador}");
    }

    public int Movimentar(int casas)
    {
        int Soma = PosiçãoJogador+casas;
        if (Soma >= 0)
        {
            PosiçãoJogador = Soma;
        }
    return PosiçãoJogador;
    }

    public bool UltrapassouLimite()
    {
        if (PosiçãoJogador > 10)
        {
            return true;
            
        }
        
        else
        {
            return false;
        }
    }

    public void ExibirSituação ()
    {
        if (UltrapassouLimite() == true)
        {
            WriteLine("Você ultrapassou o limite, perdeu!");
        }
        
        else
        {
            WriteLine($"Sua posição atual {PosiçãoJogador}. Continue jogando...");
        }
    }

    public void ConsumirTentativas()
    {
        if (TentativasRestantes > 0)
        {
            TentativasRestantes -=1;
        }
    }

    public bool TentativasEsgotadas()
    {
        if (TentativasRestantes == 0)
        {
            return true;
        }
        
        else
        {
            return false;
        }
    }

    public void ExibirTentativas()
    {
        if (TentativasEsgotadas())
        {
            WriteLine("Suas tentativas esgotaram!");
        }

        else
        {
            WriteLine($"Você ainda tem: {TentativasRestantes}");
        }
    }


    public void RealizarJogada(int casas)
    {
        if (TentativasRestantes > 0 && UltrapassouLimite() == false)
        {
            Movimentar(casas);
            ConsumirTentativas();    
        }
    }
}




class Program

{
    static void Main()
    {
        JogoCasa10 jogoCasa10 = new JogoCasa10 ("Erick");
        {
            WriteLine();
            jogoCasa10.ExibirInformações();
            jogoCasa10.RealizarJogada(3);
            jogoCasa10.ExibirSituação();
            jogoCasa10.ExibirTentativas();
            jogoCasa10.RealizarJogada(9);
            jogoCasa10.ExibirSituação();
            jogoCasa10.ExibirTentativas();
            WriteLine();
            jogoCasa10.RealizarJogada(2);
            jogoCasa10.ExibirSituação();
            jogoCasa10.ExibirTentativas();
        }
    }
}
