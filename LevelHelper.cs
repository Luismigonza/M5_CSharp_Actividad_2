namespace SistemaDeEvaluacion;

public class LevelHelper
{
    // Nivel 1: Manipulación Numérica Básica
    public static void SumaNumerica()
    {
        int num1 = 0;
        int num2 = 0;

        Console.WriteLine("===== Calculadora de dos numeros enteros =====\n");

        // Validar el primer numero
        while (true)
        {
            Console.WriteLine("Ingrese el primer numero entero: ");

            string inputNum1 = Console.ReadLine()!;

            int.TryParse(inputNum1, out num1);

            if (!int.TryParse(inputNum1, out num1) || num1 < 0)
            {
                Console.WriteLine(@"El primer numero ingresado no es valido.

Vuelva a ingresar el primer numero: 
");
                continue;
            }

            break;
        }

        // validar el segundo numero
        while (true)
        {
            Console.WriteLine("Ingrese el segundo numero entero: ");

            string inputNum2 = Console.ReadLine()!;

            int.TryParse(inputNum2, out num2);

            if (!int.TryParse(inputNum2, out num2) || num2 < 0)
            {
                Console.WriteLine(@"El segundo numero ingresado no es valido.

Vuelva a ingresar el segundo numero: 
");
                continue;
            }

            break;
        }

        int sumNumeros = num1 + num2;

        Console.WriteLine($"La suma de los numeros ingresados es: {sumNumeros}\n");
    }

    // Nivel 2: Cálculo y Condicionales
    public static void CalculoNotas()
    {
        double nota1 = 0;
        double nota2 = 0;
        double nota3 = 0;
        double notas = 3;

        Console.WriteLine("===== Calculadora de promedios de calificacion =====\n");

        Console.WriteLine("Acontinuacion ingresaras 3 calificaciones para la entrega de tus resultados.\n");


        while (true) // Validar nota #1
        {
            // Nota #1
            Console.WriteLine("Nota #1: ");

            string inputNota1 = Console.ReadLine()!;

            double.TryParse(inputNota1, out nota1);

            if (!double.TryParse(inputNota1, out nota1) || nota1 < 0.9 || nota1 > 5.0)
            {
                Console.WriteLine(@"La nota ingresada no es valida.

Vuelva a ingresar la Nota #1
");
                continue;
            }

            break;
        }

        while (true) // Validar nota #2
        {
            // Nota #2
            Console.WriteLine("Nota #2: ");

            string inputNota2 = Console.ReadLine()!;

            double.TryParse(inputNota2, out nota2);

            if (!double.TryParse(inputNota2, out nota2) || nota2 < 0.9 || nota2 > 5.0)
            {
                Console.WriteLine(@"La nota ingresada no es valida.

Vuelva a ingresar la Nota #2
");
                continue;
            }

            break;
        }

        while (true) // Validar nota #3
        {
            // Nota #3
            Console.WriteLine("Nota #3: ");

            string inputNota3 = Console.ReadLine()!;

            double.TryParse(inputNota3, out nota3);

            if (!double.TryParse(inputNota3, out nota3) || nota3 < 0.9 || nota3 > 5.0)
            {
                Console.WriteLine(@"La nota ingresada no es valida.

Vuelva a ingresar la Nota #1
");
                continue;
            }

            break;
        }

        double sumNotas = nota1 + nota2 + nota3;

        double promNotas = sumNotas / notas;

        if (promNotas < 3.0)
        {
            Console.WriteLine(@$"Segun sus calificaciones
Usted a Reprobado.
Con un promedio de: {promNotas}");
        }
        else
        {
            Console.WriteLine(@$"Segun sus calificaciones
Usted esta Aprobado.
Con un promedio de: {promNotas}");
        }
    }

    // Nivel 3: Manipulación de Cadenas
    public static void ManipulacionCadenas()
    {
        Console.WriteLine("===== Peticion de Nombre y Apellido =====\n");

        string nom = "";
        string apell = "";

        // Validar Nombre
        while (true)
        {
            Console.WriteLine("Ingrese su primer Nombre: ");

            nom = Console.ReadLine()!;

            string.IsNullOrWhiteSpace(nom);

            if (string.IsNullOrWhiteSpace(nom) || nom is not string)
            {
                Console.WriteLine(@"El nombre ingresado no es valido.
Vuelva a ingresar su nombre: ");
                continue;
            }

            break;
        }

        // Validar Apellido
        while (true)
        {
            Console.WriteLine("Ingrese su primer Apellido: ");

            apell = Console.ReadLine()!;

            string.IsNullOrWhiteSpace(apell);

            if (string.IsNullOrWhiteSpace(apell) || apell is not string)
            {
                Console.WriteLine(@"El nombre ingresado no es valido.
Vuelva a ingresar su nombre: ");
                continue;
            }

            break;
        }

        nom = nom.Trim();
        apell = apell.Trim();

        Console.WriteLine(@$"Hola {nom} {apell}.
Es un gusto para nosotros que estes utilizando nuestro sistema, ¡Gracias!
");
    }

    // Nivel 4: Operaciones Lógicas y Control de Flujo
    public static void OperacionesLogicas()
    {
        double num1 = 0;
        double num2 = 0;
        string opcion = "";

        Console.WriteLine("===== Calculadora Multiple =====");

        // Validar el primer numero
        while (true)
        {
            Console.WriteLine("Ingrese el primer numero para el calculo: ");

            string inputNum1 = Console.ReadLine()!;

            double.TryParse(inputNum1, out num1);

            if (!double.TryParse(inputNum1, out num1) || num1 < 0)
            {
                Console.WriteLine(@"El primer numero ingresado no es valido.

Vuelva a ingresar el primer numero: 
");
                continue;
            }

            break;
        }

        // validar el segundo numero
        while (true)
        {
            Console.WriteLine("Ingrese el segundo numero para el calculo: ");

            string inputNum2 = Console.ReadLine()!;

            double.TryParse(inputNum2, out num2);

            if (!double.TryParse(inputNum2, out num2) || num2 < 0)
            {
                Console.WriteLine(@"El segundo numero ingresado no es valido.

Vuelva a ingresar el segundo numero: 
");
                continue;
            }

            break;
        }

        bool final = false;

        while (!final)
        {
            Console.WriteLine("Ingrese la operacion que desea realizar (+, -, *, /): ");

            opcion = Console.ReadLine()!;

            switch (opcion)
            {
                case "+":
                    double resultadoSum = num1 + num2;
                    Console.WriteLine($"El resultado de la suma es: {resultadoSum}\n");
                    final = true;
                    break;

                case "-":
                    double resultadoRes = num1 + num2;
                    Console.WriteLine($"El resultado de la suma es: {resultadoRes}\n");
                    final = true;
                    break;
                case "*":
                    double resultadoMul = num1 * num2;
                    Console.WriteLine($"El resultado de la multiplicacion es: {resultadoMul}\n");
                    final = true;
                    break;
                case "/":
                    if (num1 == 0 || num2 == 0)
                    {
                        Console.WriteLine("Un dato no es dividible por 0");
                    }
                    else
                    {
                        double resultadoDiv = num1 / num2;
                        Console.WriteLine($"El resultado de la divicion es: {resultadoDiv}\n");
                        final = true;
                    }

                    break;
                default:
                    Console.WriteLine("Dato invalido, Vuelva a ingresar\n");
                    final = false;
                    break;
            }
        }
    }

    // Nivel 5: Análisis Numérico (List<int>)
    public static void AnalisisListNum()
    {
        List<int> numeros = new List<int> ();

        while (true)
        {
            int option = 0;

            Console.WriteLine("===== Guardar y analizar numeros =====\n");
            Console.WriteLine(@"1. Ingresar numeros.
2. Ver Resultados
3. Regresar al menú.");

            string inputOption = Console.ReadLine()!;
            // Control de errores
            int.TryParse(inputOption, out option);

            if (!int.TryParse(inputOption, out option) || option < 1 || option > 3)
            {
                Console.WriteLine(@"Opcion no valida.
Por favor ingreselo nuevamente");
                continue;
            }

            switch (option)
            {
                case 1:

                    numeros.Clear();

                    Console.WriteLine("----- Ingresa 5 numeros de tu preferencia -----\n");

                    for (int i = 0; i < 5; i++)
                    {
                        Console.WriteLine($"Numero #{i + 1}");

                        string inputnum = Console.ReadLine()!;
                        int numero;

                        if (!int.TryParse(inputnum, out numero) || numero < 0) 
                        {
                            Console.WriteLine(@"Numero no valido.
Vuelva a intentarlo: ");
                            i--;
                        }
                        else
                        {
                            numeros.Add(numero);
                        }
                    }

                    continue;
                case 2:
                    if (numeros.Count == 0)
                    {
                        Console.WriteLine("No hay datos ingresados,\n");
                        continue;
                    }

                    int suma = 0;
                    int mayor = numeros[0];
                    int menor = numeros[0];

                    foreach (int num in numeros)
                    {
                        suma += num;
                        if (num < menor) menor = num;
                        if (num > mayor) mayor = num;
                    }
                    Console.WriteLine($"La suma es: {suma}");
                    Console.WriteLine($"El numero mayor es: {mayor}");
                    Console.WriteLine($"El numero menor es: {menor}");
                    continue;
                case 3:
                    return;
            }

            break;
        }
    }
    
    // Nivel 6: Gestión de Tareas (List<string>)
    public static void GestionTareas()
    {
        List<string> tareas = new List<string>();

        while (true)
        {
            Console.WriteLine("\n----- GESTIÓN DE TAREAS -----");
            Console.WriteLine(@"1. Agregar tarea
    2. Ver tareas
    3. Eliminar tarea
    4. Salir");

            string input = Console.ReadLine()!;
            int opcion;

            if (!int.TryParse(input, out opcion) || opcion < 1 || opcion > 4)
            {
                Console.WriteLine("Opción inválida.");
                continue;
            }

            switch (opcion)
            {
                case 1:
                    Console.WriteLine("Escribe la tarea:");
                    string tarea = Console.ReadLine()!;

                    if (!string.IsNullOrWhiteSpace(tarea))
                    {
                        tareas.Add(tarea);
                        Console.WriteLine("Tarea agregada.");
                    }
                    else
                    {
                        Console.WriteLine("Tarea vacía no válida.");
                    }
                    break;

                case 2:
                    if (tareas.Count == 0)
                    {
                        Console.WriteLine("No hay tareas.");
                        break;
                    }

                    Console.WriteLine("\n--- Lista de tareas ---");

                    for (int i = 0; i < tareas.Count; i++)
                    {
                        Console.WriteLine($"{i}. {tareas[i]}");
                    }
                    break;

                case 3:
                    if (tareas.Count == 0)
                    {
                        Console.WriteLine("No hay tareas para eliminar.");
                        break;
                    }

                    Console.WriteLine("\n--- Tareas ---");

                    for (int i = 0; i < tareas.Count; i++)
                    {
                        Console.WriteLine($"{i}. {tareas[i]}");
                    }

                    Console.WriteLine("Ingrese el índice de la tarea a eliminar:");
                    string inputIndex = Console.ReadLine()!;
                    int index;

                    if (int.TryParse(inputIndex, out index) && index >= 0 && index < tareas.Count)
                    {
                        tareas.RemoveAt(index);
                        Console.WriteLine("Tarea eliminada.");
                    }
                    else
                    {
                        Console.WriteLine("Índice inválido.");
                    }
                    break;

                case 4:
                    return;
            }
        }
    }
    
    // Nivel 7: Arreglos y Búsqueda
    public static void ArreglosBusquedas()
    {
        List<string> ciudades = new List<string> { "Bogota", "Medellin", "Cali", "Barranquilla", "Cartagena" };

        Console.WriteLine("¿Qué ciudad deseas buscar?");
        string buscar = Console.ReadLine()!;

        bool encontrado = false;

        foreach (string tarea in ciudades)
        {
            if (tarea.ToLower() == buscar.ToLower())
            {
                Console.WriteLine("Ciudad encontrada ");
                encontrado = true;
                break;
            }
        }

        if (!encontrado)
        {
            Console.WriteLine("No se encontró");
        }
    }
    
    // Clase estudiantes para nivel 8
    class Estudiante
    {
        public string Nombre { get; set; }
        public int Edad { get; set; }

        public Estudiante(string nombre, int edad)
        {
            Nombre = nombre;
            Edad = edad;
        }
    }
    
    public static void GestionEstudiantes()
    {
        List<Estudiante> estudiantes = new List<Estudiante>();

        while (true)
        {
            Console.WriteLine("\n----- GESTIÓN DE ESTUDIANTES -----");
            Console.WriteLine(@"1. Registrar estudiante
    2. Mostrar estudiantes
    3. Eliminar estudiante
    4. Salir");

            string input = Console.ReadLine()!;
            int opcion;

            if (!int.TryParse(input, out opcion) || opcion < 1 || opcion > 4)
            {
                Console.WriteLine("Opción inválida.");
                continue;
            }

            switch (opcion)
            {
                case 1:
                    Console.WriteLine("Nombre del estudiante:");
                    string nombre = Console.ReadLine()!;

                    if (string.IsNullOrWhiteSpace(nombre))
                    {
                        Console.WriteLine("Nombre inválido.");
                        break;
                    }

                    Console.WriteLine("Edad del estudiante:");
                    string inputEdad = Console.ReadLine()!;
                    int edad;

                    if (!int.TryParse(inputEdad, out edad) || edad <= 0)
                    {
                        Console.WriteLine("Edad inválida.");
                        break;
                    }

                    Estudiante nuevo = new Estudiante(nombre, edad);
                    estudiantes.Add(nuevo);

                    Console.WriteLine("Estudiante registrado.");
                    break;

                case 2:
                    if (estudiantes.Count == 0)
                    {
                        Console.WriteLine("No hay estudiantes registrados.");
                        break;
                    }

                    Console.WriteLine("\n--- Lista de estudiantes ---");

                    for (int i = 0; i < estudiantes.Count; i++)
                    {
                        Console.WriteLine($"{i}. Nombre: {estudiantes[i].Nombre}, Edad: {estudiantes[i].Edad}");
                    }
                    break;

                case 3:
                    if (estudiantes.Count == 0)
                    {
                        Console.WriteLine("No hay estudiantes para eliminar.");
                        break;
                    }

                    Console.WriteLine("\n--- Estudiantes ---");

                    for (int i = 0; i < estudiantes.Count; i++)
                    {
                        Console.WriteLine($"{i}. Nombre: {estudiantes[i].Nombre}, Edad: {estudiantes[i].Edad}");
                    }

                    Console.WriteLine("Ingrese el índice del estudiante a eliminar:");
                    string inputIndex = Console.ReadLine()!;
                    int index;

                    if (int.TryParse(inputIndex, out index) && index >= 0 && index < estudiantes.Count)
                    {
                        estudiantes.RemoveAt(index);
                        Console.WriteLine("Estudiante eliminado.");
                    }
                    else
                    {
                        Console.WriteLine("Índice inválido.");
                    }
                    break;

                case 4:
                    return;
            }
        }
    }
}