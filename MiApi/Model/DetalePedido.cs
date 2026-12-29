using System;

namespace MiApi.Model;

public class DetalePedido
{

    public int Id { get; set; }
    public int pedidoId { get; set; }
    public int productoId { get; set; }
    public int cantidad { get; set; }
    public decimal precio_unitario { get; set; }
    public decimal subtotal { get; set; }

}
