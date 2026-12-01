using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Text;

namespace VitaliClinicaAPI.Autenticacion
{
    public class BasicAuthenticationAttribute : ActionFilterAttribute
    {
        private const string UsuarioPermitido = "admin_vitali";
        private const string ContrasenaPermitida = "Vitali2026*";

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            if (!context.HttpContext.Request.Headers.TryGetValue("Authorization", out var authHeader))
            {
                context.Result = new UnauthorizedObjectResult(new { mensaje = "Falta encabezado de autorización." });
                return;
            }

            string header = authHeader.ToString();
            if (!header.StartsWith("Basic ", StringComparison.OrdinalIgnoreCase))
            {
                context.Result = new UnauthorizedObjectResult(new { mensaje = "Formato de autenticación inválido." });
                return;
            }

            try
            {
                string base64Credentials = header.Substring("Basic ".Length).Trim();
                byte[] bytes = Convert.FromBase64String(base64Credentials);
                string decodedCredentials = Encoding.UTF8.GetString(bytes);
                string[] partes = decodedCredentials.Split(':', 2);

                if (partes.Length != 2 || partes[0] != UsuarioPermitido || partes[1] != ContrasenaPermitida)
                {
                    context.Result = new UnauthorizedObjectResult(new { mensaje = "Usuario o contraseña incorrectos." });
                }
            }
            catch
            {
                context.Result = new UnauthorizedObjectResult(new { mensaje = "Error al decodificar credenciales." });
            }
        }
    }
}