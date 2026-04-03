using BhutanStay.Utility.Base;
using Microsoft.AspNetCore.Mvc;

namespace BhutanStay.Utility.Controller;

[ApiController]
public class BaseController(Token token) : ControllerBase
{
    public Token Token { get; private init; } = token;
}