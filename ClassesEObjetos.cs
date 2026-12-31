#region Livro • Definição da classe
// 📚 Módulo POO — Aula 1: Classes e Objetos
// 📚 Aula 1 — O que são Classes e Objetos?



// /* class Livro
// {

// } */
#endregion

#region Livro • Atributos
// // 📚 Aula 1 — Etapa 2: Atributos

// /* class Livro
// {
//     public string Titulo = "";
//     public string Autor = "";
//     public int Paginas = 0;
// }
//  */
#endregion

#region Livro • Primeiro objeto
// // 📚 Aula 1 — Etapa 3: Criando um objeto


/* class Livro
{
    public string Titulo = "";
    public string Autor = "";
    public int Paginas = 0;
}


class Program
{
    
    static void Main()
    {
        Livro livro1 = new Livro();
    }

} */
#endregion

#region Livro • Atribuições
// 📚 Aula 1 — Etapa 4: Preenchendo o objeto


/* 
class Livro
{
    public string Titulo = "";
    public string Autor = "";
    public int Paginas = 0;
}

class Program
{
    static void Main()
    {
        
    Livro livro1 = new Livro();
    livro1.Titulo = "Dom Casmurro";
    livro1.Autor = "Machado de Assis";
    livro1.Paginas = 256;
    }

} */
#endregion

#region Livro • Exibição
// 💻 Aula 1 — Etapa 5: Exibindo os dados

/* class Livro
{
    public string Titulo = "";
    public string Autor = "";
    public int Paginas = 0;
}

class Program
{
    static void Main()
    {
        Livro livro1 = new Livro();
        livro1.Titulo = "Dom Casmurro";
        livro1.Autor = "Machado de Assis";
        livro1.Paginas = 256;

        Console.WriteLine($"Título: {livro1.Titulo}");
        Console.WriteLine($"Autor: {livro1.Autor}");
        Console.WriteLine($"Páginas: {livro1.Paginas}");
    }
} */
#endregion

#region Livro • Segundo objeto
// 📚 Aula 1 — Etapa 6: Criando um segundo objeto


/* class Livro
{
    public string Titulo = "";
    public string Autor = "";
    public int Paginas = 0 ;
}


class Program
{
    static void Main()
    {
        Livro livro1 = new Livro();
        livro1.Titulo = "Dom Casmurro";
        livro1.Autor = "Machado de Assis";
        livro1.Paginas = 256;
        ///////////////////
        Console.WriteLine($"Título: {livro1.Titulo}");
        Console.WriteLine($"Autor: {livro1.Autor}");
        Console.WriteLine($"Páginas: {livro1.Paginas}");
        ///////////////////
        Console.WriteLine();
        ///////////////////
        Livro livro2 = new Livro();
        livro2.Titulo = "A Metamorfose";
        livro2.Autor = "Franz Kafka";
        livro2.Paginas = 96;
        ///////////////////
        Console.WriteLine($"Título: {livro2.Titulo}");
        Console.WriteLine($"Autor: {livro2.Autor}");
        Console.WriteLine($"Páginas: {livro2.Paginas}");
    }
} */
#endregion
