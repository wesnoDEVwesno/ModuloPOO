#region Livro • Exibição e verificação de páginas
// 💻 Aula 3 — Métodos dentro de classes

// 🎯 Etapa 1 — Criando um método na classe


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

//     public void ExibirInformações()
//     {
//         Console.WriteLine($"Título: {Titulo}");   
//         Console.WriteLine($"Autor: {Autor}");   
//         Console.WriteLine($"Páginas: {Paginas}");  

//     }

//         // Aula 3 — Etapa 3: Um pequeno desafio

//     public void VerificarLivroLongo()
//     {
//         if (Paginas > 500)
//         {
//             Console.WriteLine("Livro longo!");
//         }
//         else
//         {
//             Console.WriteLine("Livro curto ou médio!");
//         }
//     }



// }

// class Program
// {
//     static void Main()
//     {
//         Livro livro1 = new Livro ("A Metamorfose", "Franz Kafka", 96);
//         livro1.ExibirInformações();
//         /////////////////////////////////////////////
//         Console.WriteLine();
//         ////////////////////////////////////////////
//         Livro livro2 = new Livro ("Crime e Castigo", "Fiódor Dostoievski", 592);
//         Console.WriteLine($"Título: {livro2.Titulo}");
//         Console.WriteLine($"Autor: {livro2.Autor}");
//         Console.WriteLine($"Páginas: {livro2.Paginas}");
//         livro2.VerificarLivroLongo();
//     }
// }


// // 📚 Aula 3 — Etapa concluída!
#endregion

#region Livro • Retorno booleano
// 📚 Aula 3 — Etapa 4: Métodos com retorno


// class Livro
// {
//     public string Titulo {get; set;} = "";
//     public string Autor {get; set;} = "";
//     public int Paginas {get; set;} = 96;

//     public Livro (string titulo, string autor, int paginas)
//     {
//         Titulo = titulo;
//         Autor = autor;
//         Paginas = paginas;
//     }    

//     public void ExibirInformações()
//     {
//         Console.WriteLine($"Titulo: {Titulo}");
//         Console.WriteLine($"Autor: {Autor}");
//         Console.WriteLine($"Páginas: {Paginas}");
//     }

//     public void VerificarLivroLongo()
//     {
//         if (Paginas > 500)
//         {
//             Console.WriteLine("Livro longo!");
//         }
//         else
//         {
//             Console.WriteLine("Livro curto ou médio!");
//         }
//     }

//     public bool EhLivroLongo()
//     {
//         return Paginas > 500;
//     }
// }

// class Program
// {
//     static void Main()
//     {   
//         Livro livro1 = new Livro ("A Metamorfose", "Franz Kafka", 96);
//         livro1.ExibirInformações();
//         bool resultado1 = livro1.EhLivroLongo();
//         Console.WriteLine($"A Metamorfose: {resultado1}");
//         //////////////////////////
//         Console.WriteLine();
//         /////////////////////////;
//         Livro livro2 = new Livro ("Crime e Castigo", "Fiódor Dostoievski", 592);
//         Console.WriteLine($"Título: {livro2.Titulo}");
//         Console.WriteLine($"Autor: {livro2.Autor}");
//         Console.WriteLine($"Páginas: {livro2.Paginas}");
//         livro2.VerificarLivroLongo();
//         bool resultado2 = livro2.EhLivroLongo();
//         Console.WriteLine($"Crime e Castigo: {resultado2}");
//         //////////////////////////

//     }
// }
#endregion

#region Funcionário • Avaliação do salário
// class Funcionario
// {
//     public string Nome {get; set;} = "";
//     public string Cargo {get; set;} = "";
//     public double Salario {get; set;}

//     public Funcionario (string nome, string cargo, double salario)
//     {
//         Nome = nome;
//         Cargo = cargo;
//         Salario = salario;
//     }

//     public void ExibirInformações ()
//     {
//         Console.WriteLine($"Nome: {Nome}");
//         Console.WriteLine($"Cargo: {Cargo}");
//         Console.WriteLine($"Salário: {Salario:C2}");
//     }

//     public bool RecebeSalarioAlto()
//     {
//         return Salario > 3000;
//     }
// }

// class Program
// {
//     static void Main()
//     {
//         Funcionario funcionario1 = new Funcionario ("Erick", "Desenvolvedor", 5400);
//         funcionario1.ExibirInformações();

//         bool resultado1 = funcionario1.RecebeSalarioAlto();
//         Console.WriteLine($"Recebe salário alto > {resultado1}");

//         Console.WriteLine();

//         Funcionario funcionario2 = new Funcionario ("Letícia", "Secretária", 1200);
//         funcionario2.ExibirInformações();
//         bool resultado2 = funcionario2.RecebeSalarioAlto();
//         Console.WriteLine($"Recebe salário alto > {resultado2}");

//         Console.WriteLine();

//         Funcionario funcionario3 = new Funcionario ("Erika", "Organizadora", 2900);
//         funcionario3.ExibirInformações();
//         bool resultado3 = funcionario3.RecebeSalarioAlto();
//         Console.WriteLine($"Recebe salário alto > {resultado3}");
//     }
// }
#endregion

#region Conta bancária • Depósito e saque
// 📚 Módulo POO — Aula 3
// 🏦 Sistema Bancário

// class ContaBancaria

// {
//     public string Titular {get; set;} = "";
//     public int NumeroConta {get; set;}
//     public double Saldo {get; set;}

//     public ContaBancaria (string titular, int numeroconta, double saldo)
//     {
//         Titular = titular;
//         NumeroConta = numeroconta;
//         Saldo = saldo;
//     }


//     public void ExibirInformações ()
//     {
//         Console.WriteLine($"Titular da conta: {Titular}");
//         Console.WriteLine($"Número da conta: {NumeroConta}");
//         Console.WriteLine($"Saldo em conta: {Saldo:C2}");
//     }

//     public void Depositar(double valor)
//     {
//         if (valor > 0)
//         {
//             Saldo+=valor;
//         }
//         else
//         {
//             Console.WriteLine("Valor de depósito inválido!");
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
//             Console.WriteLine("Valor de saque inválido!");
//         }
//     }
// }


// class Program

// {
//     static void Main()
//     {
//         ContaBancaria contaBancaria1 = new ContaBancaria("Erick", 45263359, 4561);
//         Console.WriteLine();
//         contaBancaria1.ExibirInformações();
//         Console.WriteLine();
//         /////////////////////////////
//         contaBancaria1.Depositar(500);
//         Console.WriteLine();
//         contaBancaria1.ExibirInformações();
//         /////////////////////////////
//         contaBancaria1.Sacar(1000);
//         Console.WriteLine();
//         contaBancaria1.ExibirInformações();
//         ////////////////////////////
//         contaBancaria1.Sacar(10000);
//         Console.WriteLine();
//         contaBancaria1.ExibirInformações();
//         ////////////////////////////
//         contaBancaria1.Sacar(-500);
//         Console.WriteLine();
//         contaBancaria1.ExibirInformações();

//     }
// }
#endregion
