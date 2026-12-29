using System;

namespace MiApi.Model;

public class Pedido
{
    public int Id { get; set; }
    public int clienteId { get; set; }
    public int numero { get; set; }
    public DateTime fecha { get; set; }
    public string estado { get; set; }
    public decimal subtotal { get; set; }
    public decimal impuesto { get; set; }
    public decimal total { get; set; }


}
