using Microsoft.AspNetCore.Mvc;

namespace ProgramasFacpya.Api.Controllers;

//Realizar un programa que determine si un numero es mayor a 0, menor o igual a 0
//2. Realizar un programa que genere el promedio de 5 materias ue el usuario ingrese. 
// *Nota: Si el promedio esta entre 60 y 00, debera indicar que el estudiante APROBO el semestre, 
// de lo contrario indicar que NO APROBO
//3. Realizar un programa que permita leer tres valores y almacenarlosen las variables NUM1, NUM2, NUM3
//El programa debe imprimir cual es mayor. Recuerda constatar que los tres valores introducidos por el teclado son valores distintos
//4 Ingresar por teclado 3 numeros enteros y mostrar el menor de los 3 numeros ingresados
//. Realizar un programa que le pida un valor 
//6. Realiza un programa que determine si una letra ingresada es vocal o no

[ApiController]
[Route("api/[controller]")]
public class Ejercicios2 : ControllerBase
{
    [HttpGet("NumerosMayor/{Numero:double}")]
    public IActionResult NumerosMayor (double Numero)
    {if (Numero>0)
         {
            return Ok(
                new
                {
                Code= "00",
                Values="",
                Msg="El numero es mayor a 0"
                });
        }

        else if(Numero==0)
        {
            return Ok(
                new
                {
                Code= "00",
                Values="",
                Msg="El numero es igual a 0"
                });
        }

        else
        {
            return Ok(new
            {
                code="00",
                values="",
                msg="El numero es menor a 0"
                });
        }
    }

    [HttpGet("Promedio5/{Mat1:int}/{Mat2:int}/{Mat3:int}/{Mat4:int}/{Mat5:int}")]
    public IActionResult Promedio5 (double Mat1, double Mat2, double Mat3, double Mat4, double Mat5)
    {
        double PromedioF=(Mat1+Mat2+Mat3+Mat4+Mat5)/5;
        if (PromedioF>60)
         {
            return Ok(
                new
                {
                Code= "00",
                Values="",
                Msg="El estudiante APROBO el semestre"
                });
        }

        else
        {
            return Ok(new
            {
                code="00",
                values="",
                msg="El estudiante NO APROBO el semestre"
                });
        }
    }

    [HttpGet("PromedioC")]
    public IActionResult PromedioC ([FromQuery] List <decimal> calif)
    {
        if (calif == null || calif.Count!=5)
        {
            return BadRequest("Error. no hay suficientes calif");
            
        }

        decimal promedioF=calif.Average();
        if (promedioF>=60)
        {
            return Ok("Aprobado");
        }
        else
        {
            return Ok("No aprobado");
        }
    }

//EXAMEN EJ1 ver si un valor ingresado es vocal o no
    [HttpGet("IndVocal/{letra}")]
    public IActionResult IndVocal(char letra)
    {
        char c=char.ToUpper(letra);
        if ("A,E,I,O,U".Contains(c))
        {
            return Ok($"La letra {letra} es vocal");
        }
        else
        {
            return Ok($"La letra {letra} no es vocal");
        }
    }

  
    [HttpGet("EvaluarCadena/{cadenat}")]
    public IActionResult EvaluarCadena(string cadenat)
    {
        if (cadenat.Contains("*") || cadenat.Contains(",") || cadenat.Contains("/") || cadenat.Contains("-"))
        {
            return Ok("la cadena tiene valores invalidos");
        }
        else
        {
            return Ok("Ok");
        }
    }
    
    //de 7 valores hacer resumen en formato json de que numeros son mayores o menores a 0, usar procedimientos
    [HttpGet("MayorMenor")]
    public IActionResult MayorMenor([FromQuery] List<double> valores)
    {
        if (valores == null || valores.Count!=7)
        {
            return BadRequest("Debes enviar exactamente 7 valores.");
        }

        List<double> mayoresA0 = new();
        List<double> menoresA0 = new();
        List<double> igualesA0 = new();

        foreach (double valor in valores)
        {
            ClasificarValor(valor, mayoresA0, menoresA0, igualesA0);
        }

        return Ok(new
        {
            MayoresA0 = mayoresA0,
            MenoresA0 = menoresA0,
            IgualesA0 = igualesA0
        });
    }

    private static void ClasificarValor(
        double valor,
        List<double> mayoresA0,
        List<double> menoresA0,
        List<double> igualesA0)
    {
        if (valor > 0)
        {
            mayoresA0.Add(valor);
        }   
        else if (valor < 0)
        {
            menoresA0.Add(valor);
        }
        else
        {
            igualesA0.Add(valor);
        }
    }
}

