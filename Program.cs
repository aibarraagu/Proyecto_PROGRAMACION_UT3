
class Program
{
    #region 1. Main: estructuras y bucle del menu

    static void Main()
    {
        // catalogos con arrays paralelos, la misma posicion es el mismo producto, extra o entrega
        string[] productos = { "Kimono (gi)", "Rashguard", "Shorts no-gi" };
        double[] preciosProductos = { 85, 35, 30 };

        string[] extras = { "Parche bordado", "Cinturón a juego", "Kit antihongos" };
        double[] preciosExtras = { 8, 12, 9 };

        string[] entregas = { "Recogida en tienda", "Envío a casa" };
        double[] costesEntregas = { 0, 6 };

        // historial con listas paralelas, la misma posicion es la misma venta
        List<int> numerosPedido = new List<int>();
        List<string> clientes = new List<string>();
        List<double> totales = new List<double>();

        // cada ticket guardado con su numero de pedido
        Dictionary<int, string> tickets = new Dictionary<int, string>();

        // filas = productos, columnas = formas de entrega
        int[,] actividad = new int[productos.Length, entregas.Length];

        bool tiendaAbierta = true;

        while (tiendaAbierta == true)
        {
            MostrarMenu();
            int opcionMenu = LeerOpcion("Selecciona una opción: ", 0, 4);

            if (opcionMenu == 1)
            {
                NuevaVenta(productos, preciosProductos, extras, preciosExtras, entregas, costesEntregas,
                    numerosPedido, clientes, totales, tickets, actividad);
            }
            else if (opcionMenu == 2)
            {
                MostrarResumen(clientes, totales);
            }
            else if (opcionMenu == 3)
            {
                MostrarHistorial(numerosPedido, clientes, totales, tickets);
            }
            else if (opcionMenu == 4)
            {
                MostrarInforme(productos, entregas, actividad);
            }
            else
            {
                MostrarDespedida(totales);
                tiendaAbierta = false;
            }
        }
    }

    #endregion

#region 2. Menu y lectura de datos
#endregion
