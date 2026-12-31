using static System.Console;

class JogoCasa10

{
    public int TentativasRestantes {get; private set;}
    public string Nome {get; private set;} = "";
    public int PosiçãoJogador {get; private set;}
    public int CasaVencedora {get; private set;}
    public int CasaBonus {get; private set;}
    public int CasaPenalidade {get; private set;}




    public JogoCasa10(string nome)
    {
        Nome = nome;
        PosiçãoJogador = 0;
        TentativasRestantes = 5;
        CasaVencedora = Random.Shared.Next(1,11);
        CasaBonus = Random.Shared.Next(1,9);
        while (CasaBonus == CasaVencedora)
        {
            CasaBonus = Random.Shared.Next(1,9);
        }
        CasaPenalidade = Random.Shared.Next(3,11);
        while (CasaPenalidade == CasaVencedora || CasaPenalidade == CasaBonus)
        {
            CasaPenalidade = Random.Shared.Next (3,11);   
        }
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
        if (PartidaAtiva())
        {
            Movimentar(casas);
            ConsumirTentativas();
            if (CasaPremiada())
            {
                AplicarBonus();
            }
            else if (CasaPenalizada())
            {
                AplicarPenalidade();
            }
        }
    }


    public bool JogadorVenceu()
    {
        if (PosiçãoJogador == CasaVencedora)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    public void ExibirResultado()
    {
        
        if (JogadorVenceu())
        {
            WriteLine("Parabéns, você venceu!");
        }
        else if (UltrapassouLimite())
        {
            WriteLine("Você ultrapassou o limite e perdeu!");
        }
        else if (TentativasEsgotadas())
        {
            WriteLine("Suas tentativas acabaram. Você perdeu!");
        }
    }


    public bool PartidaAtiva()
    {
        if (TentativasRestantes > 0 && UltrapassouLimite() == false && JogadorVenceu() == false)
        {
            return true;
        }
        else
        {
            return false;
        }
    }




    public bool CasaPremiada ()
    {
        if (PosiçãoJogador == CasaBonus)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    public void AplicarBonus()
    {
        if (CasaPremiada() == true && JogadorVenceu() == false)
        {   
            Movimentar(2);
            WriteLine("Bônus: Avance duas casas");
        }
    }

    public bool CasaPenalizada()
    {
        if (PosiçãoJogador == CasaPenalidade)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    public void AplicarPenalidade()
    {
        if (CasaPenalizada() == true && JogadorVenceu() == false)
        {
            Movimentar(-2);   
            WriteLine("Penalidade: Volte duas casas!");
        }
    }
}




class Program

{
    static void Main()
    {
        JogoCasa10 jogoCasa10 = new JogoCasa10 ("Erick");
        {   
            // WriteLine($"Bônus: {jogoCasa10.CasaBonus}");
            // WriteLine($"Penalidade: {jogoCasa10.CasaPenalidade}");
            // WriteLine($"Casa vencedora: {jogoCasa10.CasaVencedora}");
            
            while (jogoCasa10.PartidaAtiva())
            {
                WriteLine("Quantas casas deseja avançar: ");
                string avanço = Console.ReadLine()??"";
                bool converteu = int.TryParse(avanço, out int valor);



                if (converteu)
                {
                    jogoCasa10.RealizarJogada(valor);

                    if (jogoCasa10.PartidaAtiva())
                    {
                        jogoCasa10.ExibirTentativas();
                    }
                    
                    jogoCasa10.ExibirInformações();
                    jogoCasa10.ExibirResultado();
                }
                else
                {
                    WriteLine("Apenas números inteiros!");
                }
            }
        }
    }
}
