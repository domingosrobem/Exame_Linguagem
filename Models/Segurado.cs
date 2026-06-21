using System;
using System.Collections.Generic;

namespace SistemaSeguros.Models
{
    /// <summary>
    /// Representa um cliente/segurado.
    /// AGREGAÇÃO: Segurado agrega Apolice (1..*).
    /// As apólices existem como entidades independentes na base de dados
    /// (têm o seu próprio ciclo de vida); o Segurado apenas mantém uma
    /// coleção de referências às suas apólices.
    /// </summary>
    public class Segurado
    {
        public int IdSegurado { get; set; }
        public string Nome { get; set; }
        public string Nif { get; set; }
        public DateTime DataNascimento { get; set; }
        public string Morada { get; set; }
        public string Telefone { get; set; }
        public string Email { get; set; }
        public DateTime DataRegisto { get; set; }

        // Agregação: lista de apólices associadas a este segurado.
        private readonly List<Apolice> _apolices = new List<Apolice>();
        public IReadOnlyList<Apolice> Apolices => _apolices.AsReadOnly();

        public Segurado() { }

        public Segurado(string nome, string nif, DateTime dataNascimento,
                         string morada, string telefone, string email)
        {
            Nome = nome;
            Nif = nif;
            DataNascimento = dataNascimento;
            Morada = morada;
            Telefone = telefone;
            Email = email;
            DataRegisto = DateTime.Now;
        }

        public void AdicionarApolice(Apolice apolice)
        {
            if (apolice == null) throw new ArgumentNullException(nameof(apolice));
            _apolices.Add(apolice);
        }

        public void RemoverApolice(Apolice apolice)
        {
            _apolices.Remove(apolice);
        }

        public int CalcularIdade()
        {
            int idade = DateTime.Now.Year - DataNascimento.Year;
            if (DateTime.Now < DataNascimento.AddYears(idade)) idade--;
            return idade;
        }

        public override string ToString() => $"{Nome} (NIF: {Nif})";
    }
}
