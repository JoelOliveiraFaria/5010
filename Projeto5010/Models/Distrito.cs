using System;
using System.Collections.Generic;

namespace Projeto5010.Models;

public partial class Distrito
{
    public int DistritoId { get; set; }

    public string Nome { get; set; } = null!;

    public virtual ICollection<Localidade> Localidade { get; set; } = new List<Localidade>();
}
