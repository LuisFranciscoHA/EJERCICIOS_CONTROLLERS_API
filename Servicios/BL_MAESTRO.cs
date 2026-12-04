namespace ProgramasFacpya.Api.Servicios;

public class BL_MAESTRO
{
        public static List<string> Validaciones(string P_Nombre, string P_APaterno, string P_AMaterno)
    {
        List<string> lstErrores=[];
        if(P_Nombre.Replace(" ","").Length<3)
        lstErrores.Add("El nombre debe tener al menos 3 caracteres");

        if (ValidaTexto(P_Nombre))
        lstErrores.Add("El nombre no puede contener numeroos ni caracteres especiales");

        if(P_APaterno.Replace(" ","").Length<3)
        lstErrores.Add("El Apellido paterno debe tener al menos 3 caracteres");

        if (ValidaTexto(P_APaterno))
        lstErrores.Add("El apellido paterno no puede contener numeroos ni caracteres especiales");

        if(P_AMaterno.Replace(" ","").Length<3)
        lstErrores.Add("El apellido materno debe tener al menos 3 caracteres");

        if (ValidaTexto(P_AMaterno))
        lstErrores.Add("El apellido materno no puede contener numeroos ni caracteres especiales");        
        return lstErrores;

    }
     //el metodo no va a ser consultado ni llamado, solo puede ser llamado de su propio ambito
     //los metodos privados son para darle apoyo entre metodos no solo los publicos y este no es accesible porque no es necesario para el usuario

    private static bool ValidaTexto(string P_Texto)
    {
        bool IsActivo = false;
        foreach (char letra in P_Texto)
        {
            if (!char.IsLetter(letra))
            {
                IsActivo=true;
                break;
            }
        }
        return IsActivo;
        
    }
}
