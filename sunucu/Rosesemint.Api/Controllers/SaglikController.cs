using Microsoft.AspNetCore.Mvc;

namespace Rosesemint.Api.Controllers;

public record SaglikYaniti(string Durum, DateTimeOffset Zaman);

[ApiController]
[Route("api/saglik")]
public class SaglikController : ControllerBase
{
    [HttpGet]
    public SaglikYaniti Getir() => new("çalışıyor", DateTimeOffset.UtcNow);
}
