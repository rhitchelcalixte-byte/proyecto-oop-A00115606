
using System;
using System.Globalization;
using Npgsql;

class Program
{
    // Conexion con PostgreSQL
    private static readonly string connectionString =
        "Host=localhost;Port=5432;Database=restaurante_db;Username=postgres;Password=Calixte#09;";

    static void Main(string[] args)
    {
        int opcion;

        do
        {
            Console.Clear();
            Console.WriteLine("======================================");
            Console.WriteLine("   SISTEMA DE GESTION DE RESTAURANTE");
            Console.WriteLine("======================================");
            Console.WriteLine("1. Listar platos");
            Console.WriteLine("2. Buscar plato por nombre");
            Console.WriteLine("3. Consultar pedidos y sus platos");
            Console.WriteLine("4. Estadisticas por categoria");
            Console.WriteLine("5. Agregar plato");
            Console.WriteLine("6. Actualizar plato");
            Console.WriteLine("7. Eliminar plato");
            Console.WriteLine("0. Salir");
            Console.WriteLine("======================================");

            opcion = LeerEntero("Seleccione una opcion: ");

            try
            {
                switch (opcion)
                {
                    case 1:
                        ListarPlatos();
                        break;

                    case 2:
                        BuscarPlato();
                        break;

                    case 3:
                        ConsultarPedidos();
                        break;

                    case 4:
                        MostrarEstadisticas();
                        break;

                    case 5:
                        AgregarPlato();
                        break;

                    case 6:
                        ActualizarPlato();
                        break;

                    case 7:
                        EliminarPlato();
                        break;

                    case 0:
                        Console.WriteLine("Gracias por utilizar el sistema.");
                        break;

                    default:
                        Console.WriteLine("Opcion invalida.");
                        break;
                }
            }
            catch (PostgresException ex)
            {
                Console.WriteLine("Error de PostgreSQL: " + ex.MessageText);
            }
            catch (NpgsqlException ex)
            {
                Console.WriteLine("Error de conexion: " + ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ha ocurrido un error: " + ex.Message);
            }

            if (opcion != 0)
            {
                Console.WriteLine();
                Console.WriteLine("Presione ENTER para continuar...");
                Console.ReadLine();
            }

        } while (opcion != 0);
    }

    // Lee numeros enteros positivos
    static int LeerEntero(string mensaje)
    {
        int numero;

        while (true)
        {
            Console.Write(mensaje);
            string entrada = Console.ReadLine() ?? "";

            if (int.TryParse(entrada, out numero))
            {
                return numero;
            }

            Console.WriteLine("Debe introducir un numero valido.");
        }
    }

    // Lee valores decimales positivos
    static decimal LeerDecimal(string mensaje)
    {
        decimal numero;

        while (true)
        {
            Console.Write(mensaje);
            string entrada = Console.ReadLine() ?? "";

            if (decimal.TryParse(
                entrada,
                NumberStyles.Number,
                CultureInfo.CurrentCulture,
                out numero) && numero > 0)
            {
                return numero;
            }

            Console.WriteLine("Introduzca un precio mayor que cero.");
        }
    }

    // Lee textos obligatorios
    static string LeerTexto(string mensaje)
    {
        while (true)
        {
            Console.Write(mensaje);
            string texto = (Console.ReadLine() ?? "").Trim();

            if (!string.IsNullOrWhiteSpace(texto))
            {
                return texto;
            }

            Console.WriteLine("Este campo no puede quedar vacio.");
        }
    }

    // 1. Listar todos los platos
    static void ListarPlatos()
    {
        using var conexion = new NpgsqlConnection(connectionString);
        conexion.Open();

        string sql = @"
            SELECT p.id_plato, p.nombre, p.precio,
                   p.disponibilidad, c.nombre AS categoria
            FROM platos p
            INNER JOIN categorias c
            ON p.id_categoria = c.id_categoria
            ORDER BY p.id_plato";

        using var comando = new NpgsqlCommand(sql, conexion);
        using var lector = comando.ExecuteReader();

        Console.WriteLine("\n===== LISTA DE PLATOS =====");

        while (lector.Read())
        {
            Console.WriteLine(
                $"ID: {lector["id_plato"]} | " +
                $"Nombre: {lector["nombre"]} | " +
                $"Precio: {lector["precio"]} | " +
                $"Disponible: {lector["disponibilidad"]} | " +
                $"Categoria: {lector["categoria"]}");
        }
    }

    // 2. Buscar plato por nombre
    static void BuscarPlato()
    {
        string nombre = LeerTexto("Introduzca el nombre del plato: ");

        using var conexion = new NpgsqlConnection(connectionString);
        conexion.Open();

        string sql = @"
            SELECT id_plato, nombre, precio, disponibilidad
            FROM platos
            WHERE nombre ILIKE @nombre
            ORDER BY nombre";

        using var comando = new NpgsqlCommand(sql, conexion);
        comando.Parameters.AddWithValue("@nombre", "%" + nombre + "%");

        using var lector = comando.ExecuteReader();

        Console.WriteLine("\n===== RESULTADO DE BUSQUEDA =====");

        bool encontrado = false;

        while (lector.Read())
        {
            encontrado = true;

            Console.WriteLine(
                $"ID: {lector["id_plato"]} | " +
                $"Plato: {lector["nombre"]} | " +
                $"Precio: {lector["precio"]} | " +
                $"Disponible: {lector["disponibilidad"]}");
        }

        if (!encontrado)
        {
            Console.WriteLine("No se encontraron platos.");
        }
    }

    // 3. Consultar pedidos mediante JOIN
    static void ConsultarPedidos()
    {
        using var conexion = new NpgsqlConnection(connectionString);
        conexion.Open();

        string sql = @"
            SELECT pe.id_pedido, m.numero AS mesa,
                   pe.estado, pl.nombre AS plato,
                   dp.cantidad,
                   dp.precio_unitario,
                   (dp.cantidad * dp.precio_unitario) AS subtotal
            FROM pedidos pe
            INNER JOIN mesas m
                ON pe.id_mesa = m.id_mesa
            INNER JOIN detalle_pedido dp
                ON pe.id_pedido = dp.id_pedido
            INNER JOIN platos pl
                ON dp.id_plato = pl.id_plato
            ORDER BY pe.id_pedido";

        using var comando = new NpgsqlCommand(sql, conexion);
        using var lector = comando.ExecuteReader();

        Console.WriteLine("\n===== PEDIDOS DEL RESTAURANTE =====");

        while (lector.Read())
        {
            Console.WriteLine(
                $"Pedido: {lector["id_pedido"]} | " +
                $"Mesa: {lector["mesa"]} | " +
                $"Estado: {lector["estado"]} | " +
                $"Plato: {lector["plato"]} | " +
                $"Cantidad: {lector["cantidad"]} | " +
                $"Subtotal: {lector["subtotal"]}");
        }
    }

    // 4. Estadisticas agrupadas por categoria
    static void MostrarEstadisticas()
    {
        using var conexion = new NpgsqlConnection(connectionString);
        conexion.Open();

        string sql = @"
            SELECT c.nombre AS categoria,
                   COUNT(p.id_plato) AS total_platos,
                   COALESCE(SUM(p.precio), 0) AS suma_precios,
                   COALESCE(AVG(p.precio), 0) AS promedio
            FROM categorias c
            LEFT JOIN platos p
                ON c.id_categoria = p.id_categoria
            GROUP BY c.id_categoria, c.nombre
            ORDER BY c.nombre";

        using var comando = new NpgsqlCommand(sql, conexion);
        using var lector = comando.ExecuteReader();

        Console.WriteLine("\n===== ESTADISTICAS POR CATEGORIA =====");

        while (lector.Read())
        {
            Console.WriteLine(
                $"Categoria: {lector["categoria"]} | " +
                $"Platos: {lector["total_platos"]} | " +
                $"Suma de precios: {lector["suma_precios"]} | " +
                $"Promedio: {lector["promedio"]}");
        }
    }

    // 5. Agregar un nuevo plato
    static void AgregarPlato()
    {
        string nombre = LeerTexto("Nombre del plato: ");
        decimal precio = LeerDecimal("Precio del plato: ");
        int categoria = LeerEntero("ID de la categoria: ");

        using var conexion = new NpgsqlConnection(connectionString);
        conexion.Open();

        string sql = @"
            INSERT INTO platos
                (nombre, precio, disponibilidad, id_categoria)
            VALUES
                (@nombre, @precio, TRUE, @categoria)";

        using var comando = new NpgsqlCommand(sql, conexion);

        comando.Parameters.AddWithValue("@nombre", nombre);
        comando.Parameters.AddWithValue("@precio", precio);
        comando.Parameters.AddWithValue("@categoria", categoria);

        int resultado = comando.ExecuteNonQuery();

        if (resultado > 0)
        {
            Console.WriteLine("Plato agregado correctamente.");
        }
    }

    // 6. Actualizar el precio de un plato
    static void ActualizarPlato()
    {
        int id = LeerEntero("ID del plato que desea actualizar: ");
        decimal precio = LeerDecimal("Nuevo precio: ");

        using var conexion = new NpgsqlConnection(connectionString);
        conexion.Open();

        string sql = @"
            UPDATE platos
            SET precio = @precio
            WHERE id_plato = @id";

        using var comando = new NpgsqlCommand(sql, conexion);

        comando.Parameters.AddWithValue("@precio", precio);
        comando.Parameters.AddWithValue("@id", id);

        int resultado = comando.ExecuteNonQuery();

        if (resultado > 0)
        {
            Console.WriteLine("Plato actualizado correctamente.");
        }
        else
        {
            Console.WriteLine("No existe un plato con ese ID.");
        }
    }

    // 7. Eliminar plato con confirmacion
    static void EliminarPlato()
    {
        int id = LeerEntero("ID del plato que desea eliminar: ");

        Console.Write("¿Esta seguro de eliminarlo? (S/N): ");
        string confirmacion = (Console.ReadLine() ?? "").Trim();

        if (!confirmacion.Equals("S", StringComparison.OrdinalIgnoreCase))
        {
            Console.WriteLine("Eliminacion cancelada.");
            return;
        }

        using var conexion = new NpgsqlConnection(connectionString);
        conexion.Open();

        string sql = @"
            DELETE FROM platos
            WHERE id_plato = @id";

        using var comando = new NpgsqlCommand(sql, conexion);
        comando.Parameters.AddWithValue("@id", id);

        int resultado = comando.ExecuteNonQuery();

        if (resultado > 0)
        {
            Console.WriteLine("Plato eliminado correctamente.");
        }
        else
        {
            Console.WriteLine("No existe un plato con ese ID.");
        }
    }
}

