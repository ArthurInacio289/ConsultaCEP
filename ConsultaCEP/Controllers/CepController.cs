using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsultaCEP.Controllers
{
    public class CepController
    {
        public void ConsultarCep()
        {
            // Lógica para consultar o CEP
            Console.WriteLine("Informe o cep para consulta:");
            var cep = Console.ReadLine();

            var cepService = new Services.CepService();
            var result = cepService.Getcep(cep);

            Console.WriteLine(result);
        }
    }
}