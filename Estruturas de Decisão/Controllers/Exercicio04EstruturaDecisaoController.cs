using Microsoft.AspNetCore.Mvc;

namespace Estruturas_de_Decisão.Controllers
{
    public class Exercicio04EstruturaDecisaoController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        [HttpGet("Exercicio01")]
        public string Exercicio01maiordeidade(int idadeUsuario)
        {
            string resultado;
            if (idadeUsuario >= 18)
            {
                resultado = $"O usuário tem {idadeUsuario} anos e é maior de idade.";
            }
            else
            {
                resultado = $"O usuário tem {idadeUsuario} anos e é menor de idade.";
            }
            return resultado;
        }


        [HttpGet("Exercicio02classificarimc")]
        public string Exercicio02imc(double pesoUsuario, double alturaUsuario)
        {
            double imc = pesoUsuario / Math.Pow(alturaUsuario, 2);
            string resultado;
            if (imc < 18.5)
            {
                resultado = $"O IMC do usuário é {imc:F2} e ele está abaixo do peso.";
            }
            else if (imc >= 18.5 && imc < 25)
            {
                resultado = $"O IMC do usuário é {imc:F2} e ele está com peso normal.";
            }
            else if (imc >= 25 && imc < 30)
            {
                resultado = $"O IMC do usuário é {imc:F2} e ele está com sobrepeso.";
            }
            else
            {
                resultado = $"O IMC do usuário é {imc:F2} e ele está com obesidade.";
            }
            return resultado;
        }

        [HttpGet("Exercício03notafinal")]
        public string Exercicio03notafinal(int notafinal)
        {
            string resultadofinal;
            if (notafinal >= 6)
            {
                resultadofinal = $"Parabéns sua nota foi {notafinal} e vc foi Aprovado.";
            }
            else
            {
                resultadofinal = $"Que pena sua nota foi {notafinal} e vc foi Reprovado.";
            }
            return resultadofinal;
        }

        [HttpGet("Exercício04nleiadoisnumeros")]
        public string Exercicio04leiadoisnumeros(int numero1, int numero2)
        {
            string resultadofinal;
            Console.WriteLine($"Digite o primeiro número: {numero1}");
            Console.WriteLine($"Digite o segundo número: {numero2}");
            int maiorNumero = (numero1 > numero2) ? numero1 : numero2;
            string resultadoNumeros = $"O maior número entre {numero1} e {numero2} é: {maiorNumero}.";
            return resultadoNumeros; 
            
        }

        [HttpGet("Exercício05nPositivoouNegativo")]
        public string Exercicio05nPositivoouNegativo(int numero1)
        {
            Console.WriteLine($"Digite um número: {numero1}");
            string resultado;
            if (numero1 > 0)
            {
                resultado = $"O número {numero1} é positivo.";
            }
            else if (numero1 < 0)
            {
                resultado = $"O número {numero1} é negativo.";
            }
            else
            {
                resultado = $"O número {numero1} é zero.";
            } 
            return resultado;

        }
        [HttpGet("Exercício06EstacoesdoAno")]
        public string Exercício06EstacoesdoAno(int numero)
        {
            string resultado;

            switch (numero){
                case 1:
                    resultado = "A estação do ano é: Primavera.";
                    break;
                case 2:
                    resultado = "A estação do ano é: Verão.";
                    break;
                case 3:
                    resultado = "A estação do ano é: Outono.";
                    break;
                case 4:
                    resultado = "A estação do ano é: Inverno.";
                    break;
                default:
                    resultado = "Número inválido. Por favor, digite um número de 1 a 4.";
                    break;
            }
            return resultado;
        }
    }
}



