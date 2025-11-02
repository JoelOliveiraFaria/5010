using System;
using System.Collections.Generic;

namespace Projeto5010.Models;

public partial class AngariacaoImagem
{
    public int ImagemId { get; set; }

    public string? Path { get; set; }

    public int? AngariacaoId { get; set; }

    public virtual Angariacao? Angariacao { get; set; }
}
