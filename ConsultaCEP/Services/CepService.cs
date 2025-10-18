using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsultaCEP.Services
{
    public class CepService
    {
        public string Getcep(string cep)
        {
            using (var http = new HttpClient())
            {
                try
                {
                    var response = http.GetAsync($"https://viacep.com.br/ws/{cep}/json/").Result;
                    if (response.IsSuccessStatusCode)
                    {
                        var conteudo = response.Content.ReadAsStringAsync().Result;
                        Console.WriteLine(conteudo);
                        return conteudo; // Return the content instead of void
                    }
                    else
                    {
                        Console.WriteLine("CEP não encontrado.");
                        return "CEP não encontrado."; // Return a meaningful message
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Erro ao buscar o CEP: {ex.Message}");
                    return $"Erro ao buscar o CEP: {ex.Message}"; // Handle exceptions gracefully
                }
            }
        }
    }
}
