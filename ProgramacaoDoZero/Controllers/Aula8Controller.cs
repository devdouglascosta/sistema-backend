using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ProgramacaoDoZero.Controllers
{
    [Route("api/aula8")]
    [ApiController]
    public class Aula8Controller : ControllerBase
    {
        [Route("olaMundo")]
        [HttpGet]
        public string OlaMundo()
        {
            var mensagem = "Olá Mundo via API";

            return mensagem;
        }
    
        [Route("olaMundoPersonalizado")]
        [HttpGet]
        public string OlaMundoPersonalizado(string nome)
        {
            var mensagem = "Olá Mundo via API " + nome;

            return mensagem;
        }

        [Route("somar")]
        [HttpGet]
        public string Somar(int valor1, int valor2)
        {
            var soma = valor1 + valor2;

            var mensagem = "A some é " + soma;

            return mensagem;    
        }

        [Route("media")]
        [HttpGet]
        public string Media(int numero1, int numero2)
        {
            var media = (numero1 + numero2) / 2;

            var mensagem = "A média entre os Números é: " + media;

            return mensagem;
        }

        [Route("terreno")]
        [HttpGet]
        public string Terreno(int largura, int comprimento, int preco)
        {
            var area = largura * comprimento;

            var valorTerreno = area * preco;

            var mensagem = "O Valor do Terreno com: " + area + "m2 é: " + valorTerreno;

            return mensagem;
        }

        [Route("troco")]
        [HttpGet]
        public string Troco(int preco, int quantidade, int valorRecebido)
        {
            var troco = valorRecebido - (preco * quantidade);

            var mensagem = "O valor a ser dado de Troco para o Cliente é " + troco;

            return mensagem;
        }

        [Route("funcionario")]
        [HttpGet]
        public string Funcionario(string nome, int valorHora, int quantHoraTrabalhada)
        {
            var salarioFuncionario = valorHora * quantHoraTrabalhada;

            var mensagem = "O Salário do Funcionário " + nome + " é: " + salarioFuncionario;

            return mensagem;
        }

        [Route("carro")]
        [HttpGet]
        public string Carro(int distanciaPercorrida, int gastoDeCombustivel)
        {
            var consumoMedio = distanciaPercorrida / gastoDeCombustivel;

            var mensagem = "O Consumo médio do carro é: " + consumoMedio + " (KM / LT)";

            return mensagem;
        }
    }
}