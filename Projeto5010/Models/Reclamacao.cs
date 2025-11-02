using System;
using System.Collections.Generic;

namespace Projeto5010.Models;

public partial class Reclamacao
{
    public int ReclamacaoId { get; set; }

    public string Titulo { get; set; } = null!;

    public string Descricao { get; set; } = null!;

    public DateOnly Data { get; set; }

    public int UtilizadorId { get; set; }

    public int? TicketsId { get; set; }

    public virtual Tickets? Tickets { get; set; }

    public virtual Utilizador Utilizador { get; set; } = null!;
}

public partial class ReclamacaoCreateDTO
{
    public string Titulo { get; set; } = null!;
    public string Descricao { get; set; } = null!;
    public int UtilizadorId { get; set; }
}

public partial class ReclamacaoListDTO
{
    public int ReclamacaoId { get; set; }
    public string Titulo { get; set; } = null!;

    public string Descricao { get; set; } = null!;

    public DateOnly Data { get; set; }
    public string Estado { get; set; } = null!;
    public int UtilizadorId { get; set; }
    public int? TicketsId { get; set; }
}