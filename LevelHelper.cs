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

            if (string.IsNullOrWhiteSpace(nom)|| nom is not string)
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
        while (true)
        {
            int option = 0;
            
            Console.WriteLine("===== Guardar y analizar numeros =====\n");
            Console.WriteLine(@"1. Ingresar numeros.
2. Ver lista de numeros
3. Regresar al menú.");

            string inputOption = Console.ReadLine();
            // Control de errores
            int.TryParse(inputOption, out option);

            if (!int.TryParse(inputOption, out option) || option < 0 || option > 3)
            {
                Console.WriteLine(@"Opcion no valida.
Por favor ingreselo nuevamente");
                continue;
            }

            switch (option)
            {
                case 1: 
                    var numeros = new List<int>();

                    int i = 5;
                    
                    Console.WriteLine("----- Ingresa 5 numeros de tu preferencia -----\n");

                    while (true)
                    {
                        Console.WriteLine("#1: ");
                        
                        
                    }
                    
                    
                    
                    
                    
                    continue;
                case 2:
                    continue;
                case 3:
                    continue;
            }

            break;
        }
    }
}