using System.ComponentModel.DataAnnotations;

namespace atlas_back_end.Dtos.Duimp;

//O DTO define os dados que a tela pode enviar e receber. Ele não expõe chaves e status internos do banco; o backend mantém esses valores sob seu controle.
public sealed class DuimpRascunhoDto
{

    [RegularExpression("^[FJ]$", ErrorMessage = "O tipo de pessoa deve ser F ou J.")]
    public string? TipoPessoaImportador { get; set; }

    [MaxLength(14)]
    public string? DocumentoImportador { get; set; }

    [MaxLength(200)]
    public string? NomeImportador { get; set; }

    [MaxLength(200)]
    public string? LogradouroImportador { get; set; }

    [MaxLength(30)]
    public string? NumeroEnderecoImportador { get; set; }

    [MaxLength(100)]
    public string? ComplementoEnderecoImportador { get; set; }

    [MaxLength(100)]
    public string? BairroImportador { get; set; }

    [MaxLength(10)]
    public string? CodigoMunicipioImportador { get; set; }

    [MaxLength(100)]
    public string? MunicipioImportador { get; set; }

    [MaxLength(2)]
    public string? UfImportador { get; set; }

    [MaxLength(8)]
    public string? CepImportador { get; set; }

    [MaxLength(10)]
    public string? PaisImportador { get; set; }
    public string? InformacoesComplementaresGeradas { get; set; }
    public string? InformacoesComplementaresAdicionais { get; set; }

    public CargaDuimpDto? Carga { get; set; }

    public List<ItemDuimpDto> Itens { get; set; } = [];
}

public sealed class CargaDuimpDto
{
    [RegularExpression("^(CE|RUC)$")]
    public string? TipoIdentificacaoCarga { get; set; }

    [MaxLength(32)]
    public string? IdentificacaoCarga { get; set; }

    [MaxLength(150)]
    public string? LocalEmbarque { get; set; }

    public DateOnly? DataConhecimento { get; set; }

    [RegularExpression("^[A-Za-z]{2}$")]
    public string? PaisProcedencia { get; set; }

    [Range(typeof(decimal), "0", "999999999999.999999")]
    public decimal? PesoBruto { get; set; }

    [Range(typeof(decimal), "0", "999999999999.999999")]
    public decimal? PesoLiquido { get; set; }

    [MaxLength(3)]
    public string? CodigoMoedaFrete { get; set; }

    [Range(typeof(decimal), "0", "9999999999999.999999")]
    public decimal? ValorFreteMoeda { get; set; }

    [Range(typeof(decimal), "0", "99999999999999999.99")]
    public decimal? ValorFreteReais { get; set; }

    [Range(typeof(decimal), "0", "99999999999999999.99")]
    public decimal? ValorAfrmmTum { get; set; }
    public bool? AfrmmTumPago { get; set; }

    [MaxLength(3)]
    public string? CodigoMoedaSeguro { get; set; }

    [Range(typeof(decimal), "0", "9999999999999.999999")]
    public decimal? ValorSeguroMoeda { get; set; }

    [Range(typeof(decimal), "0", "99999999999999999.99")]
    public decimal? ValorSeguroReais { get; set; }

    public List<string> UnidadesDespacho { get; set; } = [];
    public List<ComponenteFreteDuimpDto> ComponentesFrete { get; set; } = [];
    public List<EmbalagemDuimpDto> Embalagens { get; set; } = [];
}

public sealed class ComponenteFreteDuimpDto
{
    [MaxLength(50)]
    public string? Pagamento { get; set; }

    [MaxLength(100)]
    public string? Tipo { get; set; }

    [MaxLength(3)]
    public string? Moeda { get; set; }

    [Range(typeof(decimal), "0", "9999999999999.999999")]
    public decimal? ValorMoeda { get; set; }
}

public sealed class EmbalagemDuimpDto
{
    [MaxLength(50)]
    public string? Item { get; set; }

    [MaxLength(100)]
    public string? Tipo { get; set; }

    [Range(typeof(decimal), "0", "999999999999.999999")]
    public decimal? Quantidade { get; set; }
}

public sealed class ItemDuimpDto
{
    [Range(1, int.MaxValue)]
    public int NumeroItem { get; set; }

    [Range(1, int.MaxValue)]
    public int? NumeroAdicao { get; set; }

    [MaxLength(60)]
    public string? CaracterizacaoImportacao { get; set; }

    [MaxLength(200)]
    public string? NomeProduto { get; set; }

    [MaxLength(50)]
    public string? VersaoProduto { get; set; }

    [RegularExpression("^\\d{8}$")]
    public string? Ncm { get; set; }

    [MaxLength(10)]
    public string? PaisOrigem { get; set; }

    [MaxLength(100)]
    public string? CodigoFabricante { get; set; }

    [MaxLength(200)]
    public string? NomeFabricante { get; set; }

    [MaxLength(50)]
    public string? VersaoFabricante { get; set; }

    [MaxLength(500)]
    public string? EnderecoFabricante { get; set; }

    public bool? ExportadorEhFabricante { get; set; }

    [MaxLength(10)]
    public string? PaisExportador { get; set; }

    [MaxLength(100)]
    public string? CodigoExportador { get; set; }

    [MaxLength(200)]
    public string? NomeExportador { get; set; }

    [MaxLength(50)]
    public string? VersaoExportador { get; set; }

    [MaxLength(500)]
    public string? EnderecoExportador { get; set; }

    [MaxLength(2)]
    public string? UfConsumo { get; set; }

    [MaxLength(10)]
    public string? CodigoMunicipioConsumo { get; set; }

    [MaxLength(100)]
    public string? MunicipioConsumo { get; set; }

    [MaxLength(100)]
    public string? Aplicacao { get; set; }

    [MaxLength(20)]
    public string? CondicaoMercadoria { get; set; }

    [MaxLength(30)]
    public string? UnidadeMedidaEstatistica { get; set; }

    [Range(typeof(decimal), "0", "999999999999.999999")]
    public decimal? QuantidadeMedidaEstatistica { get; set; }

    [Range(typeof(decimal), "0", "999999999999.999999")]
    public decimal? PesoLiquido { get; set; }

    [MaxLength(30)]
    public string? UnidadeComercializada { get; set; }

    [Range(typeof(decimal), "0", "999999999999.999999")]
    public decimal? QuantidadeUnidadeComercializada { get; set; }

    [MaxLength(3)]
    public string? MoedaNegociada { get; set; }

    [Range(typeof(decimal), "0", "9999999999999.999999")]
    public decimal? ValorUnitarioCondicaoVenda { get; set; }

    [MaxLength(150)]
    public string? NumeroSerie { get; set; }

    public string? DetalhamentoProduto { get; set; }

    [MaxLength(100)]
    public string? MetodoValoracao { get; set; }

    [MaxLength(3)]
    public string? Incoterm { get; set; }

    [MaxLength(50)]
    public string? CoberturaCambial { get; set; }
}
