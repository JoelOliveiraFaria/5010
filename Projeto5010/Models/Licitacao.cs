using System;
using System.Collections.Generic;

namespace Projeto5010.Models;

public partial class Licitacao
{
    public int LicitacaoId { get; set; }

    public int Valor { get; set; }

    public int UtilizadorId { get; set; }

    public int? LeilaoId { get; set; }

    public virtual Leilao? Leilao { get; set; }

    public virtual Utilizador Utilizador { get; set; } = null!;
}
public partial class LicitacaoDTO
{
    public int Valor { get; set; }

    public int UtilizadorId { get; set; }

    public int LeilaoId { get; set; }
}
