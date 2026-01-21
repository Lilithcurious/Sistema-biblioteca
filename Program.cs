using System;

class Program
{
    static void Main()
    {
        Biblioteca biblioteca = new Biblioteca();
        
        int opcao = 0;
        
        while (opcao != 3)
        {
            Console.WriteLine("\nBem vindo a Biblioteca Ponei!");
            Console.WriteLine("Escolha uma opcao:");
            Console.WriteLine("1 - Listar todos os livros");
            Console.WriteLine("2 - Emprestar livro");
            Console.WriteLine("3 - Sair");
            
            opcao = int.Parse(Console.ReadLine());
            
            if (opcao == 1)
            {
                biblioteca.ListarLivros();
            }
            else if (opcao == 2)
            {
                Console.Write("Por favor, registre o locatario: ");
                string nomeLocatario = Console.ReadLine();
                
                Pessoa pessoa = biblioteca.BuscarPessoa(nomeLocatario);
                if (pessoa == null)
                {
                    pessoa = new Pessoa(biblioteca.Pessoa.Count + 1, nomeLocatario);
                    biblioteca.CadastrarUsuario(pessoa);
                }
                
                Console.Write("Digite o nome do locatario: ");
                string confirmaLocatario = Console.ReadLine();
                
                biblioteca.ListarLivros();
                
                Console.Write("Por favor, escolha o livro desejado pelo ID: ");
                int idLivro = int.Parse(Console.ReadLine());
                
                Livro livro = biblioteca.BuscarLivro(idLivro);
                
                if (livro != null)
                {
                    biblioteca.EmprestarLivros(livro, pessoa);
                }
                else
                {
                    Console.WriteLine("Livro nao encontrado");
                }
            }
            else if (opcao == 3)
            {
                Console.WriteLine("Saindo do sistema");
            }
            else
            {
                Console.WriteLine("Opcao invalida");
            }
        }
    }
}