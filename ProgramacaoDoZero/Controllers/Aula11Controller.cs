using Microsoft.AspNetCore.Mvc;
using ProgramacaoDoZero.Models;

namespace ProgramacaoDoZero.Controllers
{
    [Route("api/aula11")]
    [ApiController]
    public class Aula11Controller : ControllerBase
    {
        [Route("obterVeiculo")]
        [HttpGet]
        public Veiculo obterVeiculo()
        {
            var meuVeiculo = new Veiculo();

            meuVeiculo.Cor = "Vermelho";
            meuVeiculo.Marca = "Honda";
            meuVeiculo.Modelo = "Civic";
            meuVeiculo.Placa = "DEX-3358";

            meuVeiculo.Acelerar();
            meuVeiculo.Acelerar();
            meuVeiculo.Acelerar();

            return meuVeiculo;
        }

        [Route("obterCarro")]
        [HttpGet]
        public Carro obterCarro()
        {
            var meuCarro = new Carro();

            meuCarro.Marca = "Honda";
            meuCarro.Modelo = "Civic";
            meuCarro.Placa = "DRT-2532";
            meuCarro.Cor = "Vermelho";

            meuCarro.Acelerar();

            return meuCarro;

        }

        [Route("obterMoto")]
        [HttpGet]
        public Moto obterMoto()
        {
            var minhaMoto = new Moto();

            minhaMoto.Marca = "Yamaha";
            minhaMoto.Modelo = "Fazer 250";
            minhaMoto.Cor = "Azul";
            minhaMoto.Placa = "EED-3523";

            minhaMoto.Acelerar();

            return minhaMoto;
        }
    }
}
