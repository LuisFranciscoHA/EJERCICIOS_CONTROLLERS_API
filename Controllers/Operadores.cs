using Microsoft.AspNetCore.Mvc;

namespace ProgramasFacpya.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class Operadores : ControllerBase
{
    [HttpGet("Suma/{Numero1:int}/{Numero2:int}")]
    public IActionResult Suma (int NUmero1, int Numero2)
    {
        return Ok($"Resultado de la suma: {NUmero1 + Numero2}");
    }

        [HttpGet("Resta/{Numero1:int}/{Numero2:int}")]
    public IActionResult Resta (int NUmero1, int Numero2)
    {
        return Ok($"Resultado de la resta: {NUmero1 - Numero2}");
    }

            [HttpGet("Dividir/{Numero1:int}/{Numero2:int}")]
    public IActionResult Dividir (int NUmero1, int Numero2)
    {
        return Ok($"Resultado de la división: {NUmero1 / Numero2}");
    }

            [HttpGet("Multip/{Numero1:int}/{Numero2:int}")]
    public IActionResult Multip (int NUmero1, int Numero2)
    {
        return Ok($"Resultado de la multiplicación: {NUmero1 * Numero2}");
    }

            [HttpGet("Promedio/{Calif1:int}/{Calif2:int}/{Calif3:int}")]
    public IActionResult Promedio (int Calif1, int Calif2, int Calif3)
    {
        return Ok($"Promedio: {(Calif1 + Calif2 + Calif3) / 3}");
    }

            [HttpGet("AreaC/{lado:double}")]
    public IActionResult AreaC (double lado)
    {
        return Ok($"Área del cuadrado: {lado*lado}");
    }

               [HttpGet("CuadradoNum/{Numerox:double}")]
    public IActionResult CuadradoNum (double Numerox)
    {
        return Ok($"Cuadrado de {Numerox}: {Math.Pow(Numerox, 2)}");
    }

               [HttpGet("Perimetro/{lado:double}")]
    public IActionResult Perimetro (double lado)
    {
        return Ok($"Perímetro del cuadrado: {lado*4}");
    }

               [HttpGet("AreaCirculo/{radio:double}")]
    public IActionResult AreaCirculo (int radio)
    {
        
        return Ok($"Área del círculo: {Math.PI*(radio*radio)}");
    }

        [HttpGet("PerimetroCirculo/{Diametro:int}")]
    public IActionResult PerimetroCirculo (int Diametro)
    {
        return Ok($"Perímetro: {Diametro*Math.PI}");
    }

    
        [HttpGet("AreaRectangulo/{Base:int}/{Altura:int}")]
    public IActionResult AreaRectangulo (int Base, int Altura)
    {
        return Ok($"Área del rectángulo: {Base*Altura}");
    }

            [HttpGet("AreaTriangulo/{Base:double}/{Altura:double}")]
    public IActionResult AreaTriangulo (double Base, double Altura)
    {
        return Ok($"Área del triángulo: {Base*Altura/2}");
    }

    [HttpGet("Porc/{num:double}/{porcentaje:double}")]
    public IActionResult CalcularPorc(double num, double porcentaje)
    {
        double resultado = (num*porcentaje)/100;
        return Ok(new
        {Num =num,
        Porcentaje=porcentaje,
        Resultado=resultado
            
        });
    }


    [HttpGet("DolarPeso/{dolares:double}")]
    public IActionResult DolarPeso(double dolares)
    {
        if (dolares<0) return BadRequest("No vale negativos");

        double conver=18.64; 
        double pesos = dolares*conver;
        return Ok(new{Dolares=dolares, Pesos=pesos});
    }
    
        [HttpGet("Dolareuro/{dolares:double}")]
    public IActionResult Dolareuro(double dolares)
    {
        if (dolares<0) return BadRequest("No vale negativos");

        double conver=0.90; 
        double euros = dolares*conver;
        return Ok(new{Dolares=dolares, Euros=euros});
    }

        [HttpGet("Pesodolar/{pesos:double}")]
    public IActionResult PesoDolar(double pesos)
    {
        if (pesos<0) return BadRequest("No vale negativos");

        double conver=0.054; 
        double dolar = pesos*conver;
        return Ok(new{Pesos=pesos, Dolar=dolar});
    }

        [HttpGet("Pesoeuro/{pesos:double}")]
    public IActionResult Pesoeuro(double pesos)
    {
        if (pesos<0) return BadRequest("No vale negativos");

        double conver=0.048; 
        double euros = pesos*conver;
        return Ok(new{Pesos=pesos, Euros=euros});
    }

        [HttpGet("EuroPeso/{euros:double}")]
    public IActionResult EuroPeso(double euros)
    {
        if (euros<0) return BadRequest("No vale negativos");

        double conver=20.80; 
        double pesos = euros*conver;
        return Ok(new{Euros=euros, Pesos=pesos});
    }

        [HttpGet("EuroDolares/{euros:double}")]
    public IActionResult EuroDolares(double euros)
    {
        if (euros<0) return BadRequest("No vale negativos");

        double conver=1.12; 
        double dolares = euros*conver;
        return Ok(new{Euros=euros,Dolares=dolares});
    }

    [HttpGet("Porc2/{num:double}/{porcentaje2:double}")]
    public IActionResult CalcPorciento(double num, double porcentaje2)
    {
        double resultado= (num * porcentaje2)/100;
        return Ok($"El {porcentaje2}% de {num} es {resultado}");
    }

}