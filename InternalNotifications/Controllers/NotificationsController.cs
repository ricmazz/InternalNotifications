using Microsoft.AspNetCore.Mvc;

namespace InternalNotifications.Controllers;

[ApiController]
[Route("[controller]")]
public class NotificationsController : ControllerBase
{
    private readonly ILogger<NotificationsController> _logger;
    
    public NotificationsController(ILogger<NotificationsController> logger)
    {
        _logger = logger;
    }
    
    //TODO: Método POST para Criar Notificação
    //TODO: Método PATCH para Ler Notificação
    [HttpGet]
    public ActionResult<string> Get()
    {
        return Ok("OK");
    }
}