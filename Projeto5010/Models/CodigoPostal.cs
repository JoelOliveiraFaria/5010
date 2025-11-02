using System;
using System.Collections.Generic;

namespace Projeto5010.Models;

public partial class CodigoPostal
{
    public string CodigoPostal1 { get; set; } = null!;

    public int? LocalidadeId { get; set; }

    public virtual Localidade? Localidade { get; set; }

    public virtual ICollection<Tickets> Tickets { get; set; } = new List<Tickets>();

    public virtual ICollection<Utilizador> Utilizador { get; set; } = new List<Utilizador>();
}
