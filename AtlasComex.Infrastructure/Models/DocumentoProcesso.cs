using System;
using System.Collections.Generic;

namespace AtlasComex.Infrastructure.Models;

public partial class DocumentoProcesso
{
    public int IdDocumento { get; set; }

    public long IdProcesso { get; set; }

    public string TipoDocumento { get; set; } = null!;

    public string NomeArquivo { get; set; } = null!;

    public string? ContentType { get; set; }

    public long TamanhoBytes { get; set; }

    public string CaminhoArmazenamento { get; set; } = null!;

    public bool IncluirNaDuimp { get; set; }

    public DateTime DataUpload { get; set; }

    public string StatusConferencia { get; set; } = null!;

    public string? Identificacao { get; set; }

    public bool HabilitarAoParceiro { get; set; }

    public virtual Processo IdProcessoNavigation { get; set; } = null!;
}
