#region Conta bancária • Saldo e número com private set
// 📚 Módulo POO — Aula 4: Encapsulamento 🔐



// class ContaBancaria
// {
//     public string Titular = "";
//     public int NumeroConta {get; private set;}
//     public double Saldo {get; private set;}


//     public ContaBancaria (string nome, int numeroconta, double saldo)
//     {
//         Titular = nome;
//         NumeroConta = numeroconta;
//         Saldo = saldo;
//     }

//     public void ExibirInformações()
//     {
//         Console.WriteLine($"Titular: {Titular}");
//         Console.WriteLine($"Numero da conta: {NumeroConta}");
//         Console.WriteLine($"Saldo em disponível: {Saldo:C2}");
//     }

//     public void Depositar(double valor)
//     {
//         if (valor > 0)
//         {
//             Saldo+=valor;
//         }
//         else
//         {
//             Console.WriteLine("Entrada inválida...");
//         }
//     }

//     public void Sacar(double valores)
//     {
//         if (valores > 0 && valores <= Saldo)
//         {
//             Saldo-=valores; 
//         }
//         else
//         {
//             Console.WriteLine("Entrada inválida!");
//         }
//     }
// }


// class Program

// {
//     static void Main()
//     {
//         ContaBancaria contaBancaria1 = new ContaBancaria ("Erick",22326, 0);
//         Console.WriteLine();
//         contaBancaria1.ExibirInformações();
//         Console.WriteLine();
//         contaBancaria1.Depositar(50);
//         contaBancaria1.Sacar(34);
//         contaBancaria1.ExibirInformações();        
//     }

// }
#endregion

#region Livro • Páginas e validação
// 💻 Implementa sistema de biblioteca com encapsulamento e validação de livros


// class Livro

// {
//     public string Nome {get; set;} = "";
//     public string Autor {get; set;} = "";
//     public int Paginas {get; private set;}


//     public Livro (string nome, string autor, int paginas)
//     {
//         Nome = nome;
//         Autor = autor;
//         Paginas = paginas;
//     }

//     public void ExibirInformações()
//     {
//         Console.WriteLine($"Nome do livro escolhido: {Nome}");
//         Console.WriteLine($"Autor do livro escolhido: {Autor}");
//         Console.WriteLine($"Número de páginas: {Paginas}");
//     }

//     public bool LivroLongo()
//     {
//         return Paginas > 300;
//     }
// }

// class Program

// {
//     static void Main()
//     {
//         Livro livro1 = new Livro ("Crime e Castigo", "Fiódor Dostoievski", 592);

//         Console.WriteLine();
//         livro1.ExibirInformações();
//         Console.WriteLine(livro1.LivroLongo());
//         Console.WriteLine();
        
//         /////////////////////////
        
//         Livro livro2 = new Livro ("A Metamorfose", "Franz Kafka", 96);

//         livro2.ExibirInformações();
//         Console.WriteLine(livro2.LivroLongo());
//         Console.WriteLine();
//     }
// }
#endregion
