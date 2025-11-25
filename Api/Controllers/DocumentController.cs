using Api.models;
using Microsoft.AspNetCore.Mvc;
using shared.models;
using Api.Services;
using System.Threading.Tasks;
namespace Api.Controllers;

[ApiController]
[Route("api/[controller]")]

public class DocumentController(RabbitMqService rabbit) : ControllerBase
{
    private readonly RabbitMqService _rabbit = rabbit;

    [HttpPost("upload")]
    public async Task<IActionResult> Upload ([FromBody] UploadDocumentRequest request)
    {
        
        if (string.IsNullOrWhiteSpace(request.FileBase64))
        {
            return BadRequest("Arquivo inválido.");
        }
        
        var message = new DocumentMessage
        {
            FileBase64 = request.FileBase64,
            FileName = request.FileName
        };

        await _rabbit.SendMessageAsync("Documento",message);
        return Ok("Documento enviado para processamento");
    }

}