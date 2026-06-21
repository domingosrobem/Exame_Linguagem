using System;

namespace SistemaSeguros.Models
{
   
    public class Utilizador
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Email { get; set; }
        public string Senha { get; set; }

       
        public Utilizador() { }

        public Utilizador(string nome, string email, string senha)
        {
            Nome = nome;
            Email = email;
            Senha = senha;
        }

        public override string ToString()
            => $"[{Id}] {Nome} <{Email}>";
    }
}