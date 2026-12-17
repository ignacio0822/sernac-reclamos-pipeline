using SernacEtl;
using Xunit;

namespace SernacEtl.Tests;

public class DataCleanerTests
{
    [Theory]
    [InlineData(null, "NO INFORMADO")]
    [InlineData("", "NO INFORMADO")]
    [InlineData("   ", "NO INFORMADO")]
    [InlineData("  financieros  ", "FINANCIEROS")]
    [InlineData("Viña del Mar", "VIÑA DEL MAR")]
    public void LimpiarTexto_EstandarizaValores(string? entrada, string esperado)
    {
        var resultado = DataCleaner.LimpiarTexto(entrada);
        Assert.Equal(esperado, resultado);
    }

    [Theory]
    [InlineData("5", 5)]
    [InlineData(" 13 ", 13)]
    [InlineData(null, null)]
    [InlineData("", null)]
    [InlineData("   ", null)]
    [InlineData("NO INFORMADO", null)]
    [InlineData("abc", null)]
    public void ParsearEntero_RetornaValorONull(string? entrada, int? esperado)
    {
        var resultado = DataCleaner.ParsearEntero(entrada);
        Assert.Equal(esperado, resultado);
    }

    [Fact]
    public void ReclamoSernac_InicializaPropiedadesPorDefecto()
    {
        var reclamo = new ReclamoSernac { AnioRegistro = 2011, Resultado = "PROVEEDOR ACOGE" };
        Assert.Equal(2011, reclamo.AnioRegistro);
        Assert.Equal("PROVEEDOR ACOGE", reclamo.Resultado);
        Assert.Equal(string.Empty, reclamo.ComunaConsumidor);
    }
}