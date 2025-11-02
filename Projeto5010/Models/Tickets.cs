using System;
using System.Collections.Generic;

namespace Projeto5010.Models;

public partial class Tickets
{
    public int TicketId { get; set; }

    public string Estado { get; set; } = null!;

    public string Titulo { get; set; } = null!;

    public string? Descricao { get; set; }

    public string? Detalhes { get; set; }
    public int Importancia { get; set; }
    public int SuporteId { get; set; }

    public string Local { get; set; } = null!;

    public virtual CodigoPostal LocalNavigation { get; set; } = null!;

    public virtual ICollection<Reclamacao> Reclamacao { get; set; } = new List<Reclamacao>();

    public virtual Utilizador Utilizador { get; set; } = null!;
}

public partial class TicketsDetailsDTO
{
    public int TicketId { get; set; }
    public string Estado { get; set; } = null!;
    public string Titulo { get; set; } = null!;
    public string? Descricao { get; set; }
    public string? Detalhes { get; set; }
    public int SuporteId { get; set; }
    public string Local { get; set; } = null!;
    public int Importancia { get; set; }
}

public partial class TicketsCreateDTO
{
    public string? Titulo { get; set; }
    public string? Descricao { get; set; }
    public string? Detalhes { get; set; }
    public int SupportId { get; set; }
}

public partial class TicketsUpdateDTO
{
    public int TicketId { get; set; }
    public string Titulo { get; set; } = null!;
    public string Descricao { get; set; } = null!;
    public string? Detalhes { get; set; }
}

public partial class TicketsListDTO
{
    public int TicketId { get; set; }
    public string? Estado { get; set; } = null!;
    public string? Titulo { get; set; }
    public string SupportName { get; set; } = null!;
    public int Importancia { get; set; }
}
