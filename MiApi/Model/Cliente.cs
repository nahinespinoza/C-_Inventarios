using System;

namespace MiApi.Model;

public class Cliente
{
    public int Id { get; set; }
    public string Identificacion { get; set; }
    public string Nombre { get; set; }
    public string Correo { get; set; }
    public string estado { get; set; }   
}
