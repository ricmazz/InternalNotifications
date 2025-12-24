using Microsoft.AspNetCore.Mvc;

namespace InternalNotifications.Controllers;

[ApiController]
[Route("[controller]")]
public class UsersController : ControllerBase
{
    private readonly ILogger<UsersController> _logger;
    
    public UsersController(ILogger<UsersController> logger)
    {
        _logger = logger;
    }
    
    //TODO: Método POST para Criar Usuários
    //TODO: Método GET para Listar Notificações Não Lidas
    //TODO: Método PATCH para Marcar Todas as Notificações como Lidas
    
    [HttpGet]
    public ActionResult<string> Get()
    {
        return Ok("OK");
    }
}