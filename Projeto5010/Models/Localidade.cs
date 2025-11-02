using System;
using System.Collections.Generic;

namespace Projeto5010.Models;

public partial class Localidade
{
    public int LocalidadeId { get; set; }

    public string Nome { get; set; } = null!;

    public int? DistritoId { get; set; }

    public virtual ICollection<CodigoPostal> CodigoPostal { get; set; } = new List<CodigoPostal>();

    public virtual Distrito? Distrito { get; set; }
}
