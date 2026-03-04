using Equ2Grau.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Equ2Grau.Controllers
{
    public class HomeController : Controller
    {
        /// <summary>
        /// Calcula das raízes de uma eq. 2º Grau
        /// </summary>
        /// <param name="A">Parâmetro do x^2</param>
        /// <param name="B">Parâmetro do x</param>
        /// <param name="C">Parâmetro independente</param>
        /// <returns>visto</returns>
        public IActionResult Index( string A, string B, string C){
            /* 
            * Algoritmo:
            * 1 - Ler os parâmetros A, B, C;
            * 2 - Verificação do parâmetros se são validos; 
            *   2.1 - A, B e C são números 
            *   2.2 - A!=0
            * 3 - Se tudo estiver bem, posso fazer o cálculo;
            *   3.1 - Calcular a DELTA;
            *   3.2 - Se DELTA >= 0, raízes reias;
            *       3.2.1 - Calcular raízes reias
            *   3.3 - Se DELTA <0, Raízes complexas conjugadas;
            *       3.3.1 - Calcular as raízes complexas;
            *   3.4 - Informar o utilizador das raízes calculadas
            *   Senão, notificar o utilizador de como corrigir o problema;
            */

            // 2.1 
            if (!float.TryParse(A, out float a))
            {
                // A Não é número
                // falta ainda gerar a mensagem de erro, para ajudar o utilizador a corrigir o problema

                return View();
            }

            if (!float.TryParse(B, out float b))
            {
                // A Não é número
                // falta ainda gerar a mensagem de erro, para ajudar o utilizador a corrigir o problema

                return View();
            }

            if (!float.TryParse(C, out float c))
            {
                // A Não é número
                // falta ainda gerar a mensagem de erro, para ajudar o utilizador a corrigir o problema

                return View();
            }

            //falta validar se A é zero

            if( a == 0)
            {
                return View();
            }
            

            float delta = b * b - 4 * a * c;

            if(delta>=0){
                float x1 = (- b + MathF.Sqrt(delta)) / (2 * a);
                float x2 = (- b - MathF.Sqrt(delta)) / (2 * a);

                ViewBag.x1 = x1; @*Importar os dados*@
                ViewBag.x2 = x2; @*Importar os dados*@
            }



        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
