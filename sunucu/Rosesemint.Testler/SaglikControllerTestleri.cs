using Rosesemint.Api.Controllers;

namespace Rosesemint.Testler;

public class SaglikControllerTestleri
{
    [Fact]
    public void Getir_SunucununCalistiginiBildirir()
    {
        var yanit = new SaglikController().Getir();

        Assert.Equal("çalışıyor", yanit.Durum);
    }
}
