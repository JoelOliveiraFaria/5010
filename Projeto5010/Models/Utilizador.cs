using System;
using System.Collections.Generic;

namespace Projeto5010.Models;

public partial class Utilizador
{
    public int UtilizadorId { get; set; }

    public string Nome { get; set; } = null!;

    public int Idade { get; set; }

    public string Contato { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string Password { get; set; } = null!;

    public string Morada { get; set; } = null!;

    public string CodigoPostal { get; set; } = null!;

    public bool IsSupport { get; set; }

    public virtual ICollection<Angariacao> Angariacao { get; set; } = new List<Angariacao>();

    public virtual CodigoPostal CodigoPostalNavigation { get; set; } = null!;

    public virtual ICollection<Doacao> Doacao { get; set; } = new List<Doacao>();

    public virtual ICollection<Leilao> Leilao { get; set; } = new List<Leilao>();

    public virtual ICollection<Licitacao> Licitacao { get; set; } = new List<Licitacao>();

    public virtual ICollection<Reclamacao> Reclamacao { get; set; } = new List<Reclamacao>();

    public virtual ICollection<Tickets> Tickets { get; set; } = new List<Tickets>();
}

public class UtilizadorDTO
{
    public string Nome { get; set; } = string.Empty;
    public int Idade { get; set; }
    public string Contato { get; set; } = null!;
    public string Email { get; set; } = string.Empty;
    public string? Password { get; set; } = string.Empty;
    public string Morada { get; set; } = string.Empty;
    public string CodigoPostal { get; set; } = string.Empty;
}
