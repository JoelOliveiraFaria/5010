using System;
using System.Collections.Generic;

namespace Projeto5010.Models;

public partial class Doacao
{
    public int DoacaoId { get; set; }

    public int Valor { get; set; }

    public int UtilizadorId { get; set; }

    public int AngariacaoId { get; set; }

    public virtual Angariacao Angariacao { get; set; } = null!;

    public virtual Utilizador Utilizador { get; set; } = null!;
}

public partial class DoacaoDTO
{
    public int Valor { get; set; }

    public int UtilizadorId { get; set; }

    public int AngariacaoId { get; set; }
}