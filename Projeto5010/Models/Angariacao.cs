using System;
using System.Collections.Generic;

namespace Projeto5010.Models;

public partial class Angariacao
{
    public int AngariacaoId { get; set; }

    public string Titulo { get; set; } = null!;

    public string Descricao { get; set; } = null!;

    public int ValorAtual { get; set; }

    public int ValorMeta { get; set; }

    public string Estado { get; set; } = null!;

    public DateOnly DataInicio { get; set; }

    public int Duracao { get; set; }

    public int? UtilizadorId { get; set; }

    public virtual ICollection<AngariacaoImagem> AngariacaoImagem { get; set; } = new List<AngariacaoImagem>();

    public virtual ICollection<Doacao> Doacao { get; set; } = new List<Doacao>();

    public virtual Utilizador? Utilizador { get; set; }
}
public partial class AngariacaoDTO
{
    public int AngariacaoId { get; set; }

    public string Titulo { get; set; } = null!;

    public int ValorAtual { get; set; }

    public int ValorMeta { get; set; }

    public string Estado { get; set; } = null!;

    public DateOnly DataInicio { get; set; }

    public int Duracao { get; set; }

}

public partial class AngariacaoCreateDTO
{
    public int AngariacaoId { get; set; }

    public string Titulo { get; set; } = null!;
    public string Descricao { get; set; } = null!;

    public int ValorAtual { get; set; }

    public int ValorMeta { get; set; }

    public string? Estado { get; set; }

    public DateOnly DataInicio { get; set; }

    public int Duracao { get; set; }
    public int UtilizadorId { get; set; }
}
