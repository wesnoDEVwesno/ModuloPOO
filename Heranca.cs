// Herança • compartilhe a classe Livro e escolha um único Program por vez.

#region Livro • Classe base e primeiro exemplo
// 📚 Módulo POO — Aula 5: Herança



// class Livro

// {
//     public string  Nome {get; private set;} = "";
//     public string  Autor {get; private set;} = "";
//     public int  Paginas {get; private set;}



//     public Livro (string nome, string autor, int paginas)
//     {
//         Nome = nome;
//         Autor = autor;
//         Paginas = paginas;
//     }


//     public virtual void Informações ()
//     {
//         Console.WriteLine($"Livro escolhido: {Nome}");
//         Console.WriteLine($"Autor do livro escolhido: {Autor}");
//         Console.WriteLine($"Quantas páginas tem: {Paginas}");
//     }


//     public bool NumeroDePaginas ()
//     {   
//         return Paginas > 300;
//     }
// }

// class Program

// {
//     static void Main()
//     {
//         Livro livro1 = new Livro ("1984", "George Orwell", 328);
//         ////////////////////
//         Console.WriteLine();
//         livro1.Informações();
//         Console.WriteLine("Livro tem mais de 300 páginas: " + livro1.NumeroDePaginas());
        
//     }
// }
#endregion

#region LivroDigital • Usa a classe Livro acima e outro Main
// class LivroDigital : Livro

// {
//     public double TamanhoArquivoMB {get; private set;}
//     public void ExibirTamanhoArquivo()
//     {
//         Console.WriteLine($"Tamanho do arquivo: {TamanhoArquivoMB} MB");
//     }

// /*     public override void Informações()
//     {
//         base.Informações();
//         ExibirTamanhoArquivo();
//     } */

//         public LivroDigital (string nome, string autor, int paginas, double tamanhoArquivoMB)
//         : base(nome, autor, paginas)
//     {
//         TamanhoArquivoMB = tamanhoArquivoMB;   
//     }
// }

/* class Program

{

    static void Main()
    {
        LivroDigital livroDigital = new LivroDigital("O Hobbit", "J.R.R. Tolkien", 310, 2.5);
        Console.WriteLine();
        livroDigital.Informações();
    }
} */
#endregion

#region LivroFisico • Usa a classe Livro acima e outro Main
// class LivroFisico : Livro

// {
//     public double PesoGramas {get; private set;}
//     public void ExibirPeso()
//     {
//         Console.WriteLine($"Peso do livro: {PesoGramas}");
//     }

//     public override void Informações()
//     {
//         base.Informações();
//         ExibirPeso();
//     }

//     public LivroFisico(string nome, string autor, int paginas, double pesoGramas)
//         : base(nome, autor, paginas)
//     {
//         PesoGramas = pesoGramas;
//     }
// }


// class Program

// {   
//     static void Main()
//     {
//         LivroFisico livroFisico1 = new LivroFisico("O Senhor dos Anéis: A Sociedade do Anel","J.R.R.Tolkien", 576, 650);
//         livroFisico1.Informações();
//     }
// }
#endregion
