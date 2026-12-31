#region Livro • Propriedades automáticas
// Aula 1 — Etapa 7: Sua primeira propriedade


/* class Livro
{
    
    public string Titulo {get; set;}= "";
    public string Autor {get; set;} = "";
    public int Paginas {get; set;} = 0;

}

class Program
{
    static void Main()
    {
        Livro livro1 = new Livro();

        livro1.Titulo = "A Metamorfose";
        livro1.Autor = "Franz Kafka";
        livro1.Paginas = 96;

        Console.WriteLine();

        Console.WriteLine($"Título: {livro1.Titulo}");
        Console.WriteLine($"Autor: {livro1.Autor}");
        Console.WriteLine($"Páginas: {livro1.Paginas}");
    }
} */
#endregion

#region Livro • Declaração do construtor
///////////////////////////////////////////////////////

// 📚 Aula 2 — Construtores


/* class Livro
{
    
    public string Titulo {get; set;} = "";
    public string Autor {get; set;} = "";
    public int Paginas {get; set;} = 0;
    public Livro (string titulo, string autor, int paginas)
    {
        Titulo = titulo;
        Autor = autor;
        Paginas = paginas;
    }
} */
#endregion

#region Livro • Chamada do construtor
// 📚 Aula 2 — Etapa 2: Utilizando o construtor


/* class Livro
{
    public string Titulo {get; set;} = "";
    public string Autor {get; set;} = "";
    public int Paginas {get; set;} = 0 ;


    public Livro (string titulo, string autor, int paginas)
    {
        Titulo = titulo;
        Autor = autor;
        Paginas = paginas;
    }
}

class Program
{
    static void Main()
    {
        Livro livro1 = new Livro ("A Metamorfose", "Franz Kafka", 96);
    }
}
 */
#endregion

#region Livro • Exibição após construção
// 📚 Aula 2 — Etapa 3: Exibindo os dados


// class Livro
// {
//     public string Titulo {get; set;} = "";
//     public string Autor {get; set;} = "";
//     public int Paginas {get; set;} = 0;


//     public Livro (string titulo, string autor, int paginas)
//     {
//         Titulo = titulo;
//         Autor = autor;
//         Paginas = paginas;
//     }
// }


// class Program
// {
//     static void Main()
//     {
//         Livro livro1 = new Livro ("A Metamorfose", "Franz Kafka", 96);
//         Console.WriteLine($"Título: {livro1.Titulo}");
//         Console.WriteLine($"Autor: {livro1.Autor}");
//         Console.WriteLine($"Páginas: {livro1.Paginas}");
//     }
// }
#endregion
