using System;
using System.Collections.Generic;

public class Biblioteca
{
    public List<Livro> Livros { get; set; } = new List<Livro>();
    public List<Pessoa> Pessoa { get; set; } = new List<Pessoa>();
    
    public Biblioteca()
    {
        Livro aCabecaDoSanto = new Livro(1, "A Cabeca do Santo");
        Livro it = new Livro(2, "IT: A Coisa");
        
        CadastrarLivro(aCabecaDoSanto);
        CadastrarLivro(it);
    }
    
    public void CadastrarLivro(Livro livro)
    {
        Livros.Add(livro);
    }
    
    public void CadastrarUsuario(Pessoa usuario)
    {
        Pessoa.Add(usuario);
    }
    
    public void EmprestarLivros(Livro livro, Pessoa pessoa)
    {
        livro.Emprestar(pessoa.Nome);
        pessoa.PegarLivro(livro);
    }
    
    public void ListarLivros()
    {
        foreach (Livro livro in Livros)
        {
            Console.WriteLine($"ID: {livro.Id} - Titulo: {livro.Titulo} - Status: {livro.Status}");
        }
    }
    
    public Livro BuscarLivro(int id)
    {
        foreach (Livro livro in Livros)
        {
            if (livro.Id == id)
            {
                return livro;
            }
        }
        return null;
    }
    
    public Pessoa BuscarPessoa(string nome)
    {
        foreach (Pessoa pessoa in Pessoa)
        {
            if (pessoa.Nome == nome)
            {
                return pessoa;
            }
        }
        return null;
    }
}