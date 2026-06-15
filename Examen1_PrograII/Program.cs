// ===========================================================
// PARTE 1 - Biblioteca Solidarista
// ===========================================================
using System;

class Program
{
    static void Main()
    {
        // ===========================================================
        // VECTOR PRINCIPAL (CATALOGO)
        // Cada posicion guarda un libro con su autor.
        // Es un vector de 5 elementos (string), indices 0 al 4.
        // Es homogeneo (todo string), finito (5 posiciones) y ordenado (tiene indice).
        // ===========================================================
        string[] catalogo = {
            "Harry Potter - J.K. Rowling",
            "El Hobbit - J.R.R. Tolkien",
            "Cronicas de Narnia - C.S. Lewis",
            "Percy Jackson - Rick Riordan",
            "El Senor de los Anillos - J.R.R. Tolkien"
        };

        // ===========================================================
        // MATRIZ DE TRANSACCIONES (PRESTAMOS)
        // 20 filas = hasta 20 prestamos. 3 columnas:
        //   Columna 0 -> indice del libro en el catalogo
        //   Columna 1 -> cantidad (dias de prestamo)
        //   Columna 2 -> estado (0 = cancelado, 1 = activo, 2 = finalizado)
        // Se usa int porque son valores enteros (indices, dias, codigos de estado),
        // no se necesitan decimales aqui.
        // ===========================================================
        int[,] prestamos = new int[20, 3];

        // Contador de cuantos prestamos llevamos registrados (filas usadas en la matriz)
        int contador = 0;

        int opcion = 0;

        // do-while: el menu siempre se muestra al menos una vez,
        // luego se evalua si el usuario quiere salir
        do
        {
            Console.WriteLine("\n===== Biblioteca Solidarista =====");
            Console.WriteLine("1. Mostrar catalogo de libros");
            Console.WriteLine("2. Registrar prestamo");
            Console.WriteLine("3. Mostrar registros de prestamos");
            Console.WriteLine("4. Salir");
            Console.Write("Elija una opcion: ");

            // TryParse evita que el programa se caiga si el usuario digita texto
            int.TryParse(Console.ReadLine(), out opcion);

            // switch para decidir que funcion ejecutar segun la opcion
            switch (opcion)
            {
                case 1:
                    MostrarCatalogo(catalogo);
                    break;
                case 2:
                    RegistrarPrestamo(prestamos, catalogo, ref contador);
                    break;
                case 3:
                    MostrarPrestamos(prestamos, catalogo, contador);
                    break;
                case 4:
                    Console.WriteLine("Saliendo del sistema...");
                    break;
                default:
                    Console.WriteLine("Opcion no valida, intente de nuevo.");
                    break;
            }

        } while (opcion != 4);
    }

    // ===========================================================
    // FUNCION: Mostrar el catalogo de libros
    // Recorre el vector con un for, usando catalogo.Length
    // para que funcione sin importar cuantos libros haya.
    // ===========================================================
    static void MostrarCatalogo(string[] catalogo)
    {
        Console.WriteLine("\n--- Catalogo de libros ---");
        for (int i = 0; i < catalogo.Length; i++)
        {
            Console.WriteLine(i + ". " + catalogo[i]);
        }
    }

    // ===========================================================
    // FUNCION: Registrar un nuevo prestamo
    // Pide al usuario el indice del libro y los dias de prestamo,
    // y guarda esa informacion en la matriz de prestamos.
    // Se usa "ref contador" porque contador++ debe modificar
    // la variable original de Main, no una copia local.
    // ===========================================================
    static void RegistrarPrestamo(int[,] matriz, string[] catalogo, ref int contador)
    {
        // Validamos que todavia haya espacio en la matriz (20 filas maximo)
        if (contador >= matriz.GetLength(0))
        {
            Console.WriteLine("Ya no hay espacio para mas prestamos.");
            return;
        }

        MostrarCatalogo(catalogo);

        int indice = -1;

        // do-while: vuelve a pedir el indice hasta que sea uno valido del catalogo
        do
        {
            Console.Write("Ingrese el numero del libro a prestar: ");
            int.TryParse(Console.ReadLine(), out indice);

            if (indice < 0 || indice >= catalogo.Length)
            {
                Console.WriteLine("Indice no valido, debe estar entre 0 y " + (catalogo.Length - 1));
            }

        } while (indice < 0 || indice >= catalogo.Length);

        // Pedimos la cantidad de dias del prestamo
        Console.Write("Ingrese la cantidad de dias del prestamo: ");
        int dias;
        int.TryParse(Console.ReadLine(), out dias);

        // Guardamos los datos en la matriz, en la fila "contador"
        matriz[contador, 0] = indice; // que libro es (relacion con el vector catalogo)
        matriz[contador, 1] = dias;   // cuantos dias
        matriz[contador, 2] = 1;      // estado inicial: 1 = activo

        contador++; // avanzamos a la siguiente fila disponible

        Console.WriteLine("Prestamo registrado con exito.");
    }

    // ===========================================================
    // FUNCION: Mostrar todos los prestamos registrados
    // Recorre la matriz fila por fila (solo hasta "contador",
    // que son las filas realmente usadas) y usa el indice
    // guardado en la columna 0 para buscar el nombre del libro
    // en el vector catalogo.
    // ===========================================================
    static void MostrarPrestamos(int[,] matriz, string[] catalogo, int contador)
    {
        if (contador == 0)
        {
            Console.WriteLine("\nNo hay prestamos registrados todavia.");
            return;
        }

        Console.WriteLine("\n--- Registro de prestamos ---");
        for (int i = 0; i < contador; i++)
        {
            int indiceLibro = matriz[i, 0];
            int dias = matriz[i, 1];
            int estado = matriz[i, 2];

            string textoEstado;
            switch (estado)
            {
                case 0: textoEstado = "Cancelado"; break;
                case 1: textoEstado = "Activo"; break;
                case 2: textoEstado = "Finalizado"; break;
                default: textoEstado = "Desconocido"; break;
            }

            Console.WriteLine("Prestamo " + i + ": " + catalogo[indiceLibro] +
                               " | Dias: " + dias + " | Estado: " + textoEstado);
        }
    }
}