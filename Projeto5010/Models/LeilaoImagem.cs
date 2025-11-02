using System;
using System.Collections.Generic;

namespace Projeto5010.Models;

public partial class LeilaoImagem
{
    public int ImagemId { get; set; }

    public string? Path { get; set; }

    public int? LeilaoId { get; set; }

    public virtual Leilao? Leilao { get; set; }
}
