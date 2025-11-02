using System;
using System.Collections.Generic;

namespace Projeto5010.Models;

public partial class Leilao
{
    public int LeilaoId { get; set; }

    public string Titulo { get; set; } = null!;

    public string? Descricao { get; set; }

    public int Valor { get; set; }

    public int? MaiorLance { get; set; }

    public DateOnly DataInicio { get; set; }

    public string Estado { get; set; } = null!;

    public int Duracao { get; set; }

    public int UtilizadorId { get; set; }

    public virtual ICollection<LeilaoImagem> LeilaoImagem { get; set; } = new List<LeilaoImagem>();

    public virtual ICollection<Licitacao> Licitacao { get; set; } = new List<Licitacao>();

    public virtual Utilizador Utilizador { get; set; } = null!;
}

public class LeilaoDTO
{
    public int LeilaoID { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public int ValorInicial { get; set; }
    public int ValorAtual { get; set; }
    public string Estado { get; set; } = string.Empty;
    public DateOnly DataInicio { get; set; }
    public int Duracao { get; set; }
    public virtual ICollection<LeilaoImagem>? LeilaoImagem { get; set; }
}

public class LeilaoFullDTO
{
    public int LeilaoId { get; set; }

    public string Titulo { get; set; } = null!;
    public string? Descricao { get; set; }

    public int Valor { get; set; }

    public int? MaiorLance { get; set; }

    public DateOnly DataInicio { get; set; }

    public string? Estado { get; set; } = null!;

    public int Duracao { get; set; }

    public int UtilizadorId { get; set; }
    public virtual ICollection<LeilaoImagem>? LeilaoImagem { get; set; }
}