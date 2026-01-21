using System;

public class Livro
{
    public int Id { get; set; }
    public string Titulo { get; set; }
    public string Status { get; set; }
    public string Locatario { get; set; }
    
    public Livro(int id, string titulo)
    {
        Id = id;
        Titulo = titulo;
        Status = "Disponivel";
        Locatario = "";
    }
    
    public void Emprestar(string nomeLocatario)
    {
        Status = "Emprestado";
        Locatario = nomeLocatario;
    }
    
    public void Devolver()
    {
        Status = "Disponivel";
        Locatario = "";
    }
}