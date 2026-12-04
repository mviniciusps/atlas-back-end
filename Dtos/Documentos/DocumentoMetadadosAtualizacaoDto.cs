using System.ComponentModel.DataAnnotations;

namespace atlas_back_end.Dtos.Documentos
{
    public class DocumentoMetadadosAtualizacaoDto
    {
        [StringLength(200)]
        public string? Identificacao { get; set; }

        public bool HabilitarAoParceiro { get; set; }
    }
}
