// DisneyjitsuStore - UT3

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

    static void MostrarMenu()
    {
        Console.WriteLine();
        Console.WriteLine("========================================");
        Console.WriteLine("             DisneyjitsuStore");
        Console.WriteLine("========================================");
        Console.WriteLine("1. Nueva venta");
        Console.WriteLine("2. Resumen de la sesión");
        Console.WriteLine("3. Historial");
        Console.WriteLine("4. Informe de actividad");
        Console.WriteLine("0. Salir");
    }

    // pide un texto y lo vuelve a pedir si está vacío
    static string LeerTextoObligatorio(string mensaje)
    {
        Console.Write(mensaje);
        string texto = Console.ReadLine() ?? "";

        while (texto.Trim() == "")
        {
            Console.WriteLine("No puede quedar vacío.");
            Console.Write(mensaje);
            texto = Console.ReadLine() ?? "";
        }

        return texto;
    }

    // pide un número y lo vuelve a pedir si no está entre min y max
    static int LeerOpcion(string mensaje, int min, int max)
    {
        Console.Write(mensaje);
        int opcion = int.Parse(Console.ReadLine()!);

        while (opcion < min || opcion > max)
        {
            Console.Write("Opción no válida, elige de " + min + " a " + max + ": ");
            opcion = int.Parse(Console.ReadLine()!);
        }

        return opcion;
    }

    #endregion

    #region 3. Elegir producto, extras y entrega

    // enseña un catalogo y devuelve la posicion elegida (la opcion 1 es la posicion 0)
    // sirve para los productos, los extras y la entrega
    static int ElegirDelCatalogo(string titulo, string[] nombres, double[] precios)
    {
        Console.WriteLine(" ");
        Console.WriteLine(titulo);

        for (int i = 0; i < nombres.Length; i++)
        {
            Console.WriteLine((i + 1) + " " + nombres[i] + " - " + precios[i] + " €");
        }

        return LeerOpcion("Selecciona una opción: ", 1, nombres.Length) - 1;
    }

    // deja añadir y quitar extras hasta que se pulsa 0, la lista puede quedar vacía
    static List<string> ElegirExtras(string[] extras, double[] preciosExtras, double precioProducto)
    {
        // se crea aquí para que cada venta empiece sin extras
        List<string> elegidos = new List<string>();
        int opcion = -1;

        while (opcion != 0)
        {
            double provisional = precioProducto + CalcularPrecioExtras(elegidos, extras, preciosExtras);

            Console.WriteLine(" ");
            Console.WriteLine("Extras (llevas " + elegidos.Count + ", provisional " + provisional.ToString("F2") + " €)");
            for (int i = 0; i < elegidos.Count; i++)
            {
                Console.WriteLine(" + " + elegidos[i]);
            }
            Console.WriteLine("1 Añadir un extra");
            Console.WriteLine("2 Quitar un extra");
            Console.WriteLine("0 Ya está, no quiero más");
            opcion = LeerOpcion("Selecciona una opción: ", 0, 2);

            if (opcion == 1)
            {
                string extra = extras[ElegirDelCatalogo("¿Qué extra añades?", extras, preciosExtras)];

                //si ya lo tiene, se avisa y no se suma
                if (elegidos.Contains(extra))
                {
                    Console.WriteLine(extra + " ya está en tu pedido.");
                }
                else
                {
                    elegidos.Add(extra);
                }
            }
            else if (opcion == 2)
            {
                if (elegidos.Count == 0)
                {
                    Console.WriteLine("No llevas ningún extra.");
                }
                else
                {
                    string extra = extras[ElegirDelCatalogo("¿Qué extra quitas?", extras, preciosExtras)];

                    if (elegidos.Contains(extra))
                    {
                        elegidos.Remove(extra);
                    }
                    else
                    {
                        Console.WriteLine(extra + " no está en tu pedido.");
                    }
                }
            }
        }

        return elegidos;
    }

    #endregion

    #region 4. Calculo y cobro

    // suma el precio de los extras que estén en la lista de elegidos
    static double CalcularPrecioExtras(List<string> elegidos, string[] extras, double[] preciosExtras)
    {
        double suma = 0;

        for (int i = 0; i < extras.Length; i++)
        {
            if (elegidos.Contains(extras[i]))
            {
                suma = suma + preciosExtras[i];
            }
        }

        return suma;
    }

    // 5 euros si el producto con los extras pasa de 100, el envío no cuenta
    static double CalcularDescuento(double subtotal)
    {
        double descuento = 0;

        if (subtotal > 100)
        {
            descuento = 5;
        }

        return descuento;
    }

    // total = producto + extras - descuento + envío
    static double CalcularTotal(double precioProducto, double precioExtras, double descuento, double costeEnvio)
    {
        double total = precioProducto + precioExtras - descuento + costeEnvio;

        // esto es para que no salga negativo
        if (total < 0)
        {
            total = 0;
        }

        return total;
    }

    // el resumen antes de cobrar al cliente
    static void MostrarDesglose(double precioProducto, double precioExtras, double descuento, double costeEnvio, double total)
    {
        Console.WriteLine(" ");
        Console.WriteLine("Producto: " + precioProducto.ToString("F2") + " €");
        Console.WriteLine("Extras: " + precioExtras.ToString("F2") + " €");
        Console.WriteLine("Descuento: -" + descuento.ToString("F2") + " €");
        Console.WriteLine("Envío: " + costeEnvio.ToString("F2") + " €");
        Console.WriteLine("A PAGAR: " + total.ToString("F2") + " €");
    }

    // pide el dinero hasta que llegue y devuelve lo entregado
    static double Cobrar(double total)
    {
        Console.Write("Dinero entregado: ");
        double dineroEntregado = double.Parse(Console.ReadLine()!);

        while (dineroEntregado < total)
        {
            Console.Write("No es el dinero suficiente. Introduce de nuevo el dinero entregado: ");
            dineroEntregado = double.Parse(Console.ReadLine()!);
        }

        return dineroEntregado;
    }

    #endregion

    #region 5. Ticket

    // devuelve el texto en vez de escribirlo, para poder guardarlo en el diccionario
    static string PrepararTicket(int numPedido, string cliente, string producto, string talla, List<string> elegidos,
        string entrega, string direccion, double precioProducto, double precioExtras, double descuento,
        double costeEnvio, double total, double dineroEntregado)
    {
        double cambio = dineroEntregado - total;

        string ticket = " \n";
        ticket = ticket + "=========== TICKET DISNEYJITSUSTORE ===========\n";
        ticket = ticket + "pedido nº " + numPedido + " - " + cliente + "\n";
        ticket = ticket + producto + ", talla " + talla + "\n";

        if (elegidos.Count == 0)
        {
            ticket = ticket + "Sin extras\n";
        }
        else
        {
            ticket = ticket + "Extras:\n";
            for (int i = 0; i < elegidos.Count; i++)
            {
                ticket = ticket + " + " + elegidos[i] + "\n";
            }
        }

        ticket = ticket + entrega + "\n";

        // solo hay direccion si es envío
        if (direccion != "")
        {
            ticket = ticket + "Dirección: " + direccion + "\n";
        }

        ticket = ticket + "-----------------------------------------------\n";
        ticket = ticket + "Producto: " + precioProducto.ToString("F2") + " €\n";
        ticket = ticket + "Extras: " + precioExtras.ToString("F2") + " €\n";
        ticket = ticket + "Descuento: -" + descuento.ToString("F2") + " €\n";
        ticket = ticket + "Envío: " + costeEnvio.ToString("F2") + " €\n";
        ticket = ticket + "TOTAL: " + total.ToString("F2") + " €\n";
        ticket = ticket + "Entregado: " + dineroEntregado.ToString("F2") + " €\n";
        ticket = ticket + "Cambio: " + cambio.ToString("F2") + " €\n";
        ticket = ticket + "===============================================";

        return ticket;
    }

    #endregion

    #region 6. Nueva venta

    static void NuevaVenta(string[] productos, double[] preciosProductos, string[] extras, double[] preciosExtras,
        string[] entregas, double[] costesEntregas, List<int> numerosPedido, List<string> clientes,
        List<double> totales, Dictionary<int, string> tickets, int[,] actividad)
    {
        //el producto y la talla
        int producto = ElegirDelCatalogo("¿Qué se lleva?", productos, preciosProductos);
        string talla = LeerTextoObligatorio("Escribe la talla que desees | Talla A0 = XS | A1 = S | A2 = M | A3 = L | A4 = XL | A5 = XXL : ");

        //los extras
        List<string> elegidos = ElegirExtras(extras, preciosExtras, preciosProductos[producto]);

        //la entrega, la direccion solamente se pide si es envío (posicion 1)
        int entrega = ElegirDelCatalogo("¿Cómo quieres adquirirlo?", entregas, costesEntregas);
        string direccion = "";
        if (entrega == 1)
        {
            direccion = LeerTextoObligatorio("Dirección de envío: ");
        }

        string cliente = LeerTextoObligatorio("Nombre del cliente: ");

        //el calculo y el cobro
        double precioProducto = preciosProductos[producto];
        double precioExtras = CalcularPrecioExtras(elegidos, extras, preciosExtras);
        double costeEnvio = costesEntregas[entrega];
        double descuento = CalcularDescuento(precioProducto + precioExtras);
        double total = CalcularTotal(precioProducto, precioExtras, descuento, costeEnvio);

        MostrarDesglose(precioProducto, precioExtras, descuento, costeEnvio, total);
        double dineroEntregado = Cobrar(total);

        // aquí ya está pagado, así que se registra una sola vez en todas las estructuras
        int numPedido = numerosPedido.Count + 1;
        string ticket = PrepararTicket(numPedido, cliente, productos[producto], talla, elegidos, entregas[entrega],
            direccion, precioProducto, precioExtras, descuento, costeEnvio, total, dineroEntregado);

        numerosPedido.Add(numPedido);
        clientes.Add(cliente);
        totales.Add(total);
        tickets.Add(numPedido, ticket);
        actividad[producto, entrega]++;

        Console.WriteLine(ticket);
    }

    #endregion

    #region 7. Resumen de la sesion y salida

    static double SumarTotales(List<double> totales)
    {
        double suma = 0;

        for (int i = 0; i < totales.Count; i++)
        {
            suma = suma + totales[i];
        }

        return suma;
    }

    static void MostrarResumen(List<string> clientes, List<double> totales)
    {
        Console.WriteLine(" ");
        Console.WriteLine("---RESUMEN DE LA SESIÓN---");

        //si no hay ninguna venta no se divide porque daría error
        if (totales.Count == 0)
        {
            Console.WriteLine("Aún no hay ventas cobradas");
        }
        else
        {
            double recaudado = SumarTotales(totales);
            double media = recaudado / totales.Count;

            // se guarda la posicion de la más cara, con > para que si hay empate se quede la primera
            int posicionMayor = 0;
            for (int i = 1; i < totales.Count; i++)
            {
                if (totales[i] > totales[posicionMayor])
                {
                    posicionMayor = i;
                }
            }

            Console.WriteLine("Ventas: " + totales.Count);
            Console.WriteLine("Recaudado: " + recaudado.ToString("F2") + " €");
            Console.WriteLine("Media por venta: " + media.ToString("F2") + " €");
            Console.WriteLine("Venta más cara: " + totales[posicionMayor].ToString("F2") + " € (" + clientes[posicionMayor] + ")");
        }
    }

    static void MostrarDespedida(List<double> totales)
    {
        Console.WriteLine(" ");
        Console.WriteLine("Cerramos por hoy. Ventas: " + totales.Count
            + " | Ingresos: " + SumarTotales(totales).ToString("F2") + " €");
        Console.WriteLine("¡Hasta la próxima, oss!");
    }

    #endregion

    #region 8. Historial

    static void MostrarHistorial(List<int> numerosPedido, List<string> clientes, List<double> totales, Dictionary<int, string> tickets)
    {
        Console.WriteLine(" ");
        Console.WriteLine("---HISTORIAL---");

        if (numerosPedido.Count == 0)
        {
            Console.WriteLine("Aún no hay ventas cobradas");
        }
        else
        {
            // las listas ya están de más antigua a más nueva
            for (int i = 0; i < numerosPedido.Count; i++)
            {
                Console.WriteLine("nº " + numerosPedido[i] + " - " + clientes[i] + " - " + totales[i].ToString("F2") + " €");
            }

            int numero = -1;

            while (numero != 0)
            {
                Console.WriteLine(" ");
                numero = LeerOpcion("Nº de pedido para ver su ticket (0 para volver al menú): ", 0, 9999);

                // se comprueba que existe antes de consultarlo
                if (tickets.ContainsKey(numero))
                {
                    Console.WriteLine(tickets[numero]);
                }
                else if (numero != 0)
                {
                    Console.WriteLine("No existe ningún pedido con ese número.");
                }
            }
        }
    }

    #endregion

    #region 9. Informe de actividad

    static void MostrarInforme(string[] productos, string[] entregas, int[,] actividad)
    {
        int[] totalesEntrega = new int[actividad.GetLength(1)];
        int totalGeneral = 0;

        Console.WriteLine(" ");
        Console.WriteLine("---INFORME DE ACTIVIDAD---");

        // el primer for va por productos (filas) y el segundo por entregas (columnas)
        for (int i = 0; i < actividad.GetLength(0); i++)
        {
            int totalProducto = 0;
            Console.WriteLine(productos[i]);

            for (int j = 0; j < actividad.GetLength(1); j++)
            {
                Console.WriteLine("   " + entregas[j] + ": " + actividad[i, j]);
                totalProducto = totalProducto + actividad[i, j];
                totalesEntrega[j] = totalesEntrega[j] + actividad[i, j];
            }

            Console.WriteLine("   Total: " + totalProducto);
            totalGeneral = totalGeneral + totalProducto;
        }

        Console.WriteLine("----------------------------------------");
        for (int j = 0; j < actividad.GetLength(1); j++)
        {
            Console.WriteLine("Total " + entregas[j] + ": " + totalesEntrega[j]);
        }
        Console.WriteLine("TOTAL DE VENTAS: " + totalGeneral);
    }

    #endregion
}