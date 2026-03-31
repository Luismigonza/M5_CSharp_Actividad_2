using SistemaDeEvaluacion;

Console.WriteLine(@"============================================================
Sistema de Evaluación de Lógica y Estructuras de Datos (C#)
============================================================");

Console.WriteLine("\n");

while (true)
{
    Console.WriteLine("--- Centro de Entrenamiento Técnico ---\n");
    // Menu
    Console.WriteLine(@"1. Nivel 1: Suma y validación numérica
2. Nivel 2: Cálculo y condicionales
3. Nivel 3: Manipulación de Cadenas
4. Nivel 4: Operaciones Lógicas (Calculadora)
5. Nivel 5: Análisis Numérico (Listas de enteros)
6. Nivel 6: Gestión de Tareas (Listas de cadenas)
7. Nivel 7: Arreglos y Búsqueda
8. Nivel 8: Programación Orientada a Objetos (Clases)
9. Nivel 9: CRUD de Objetos (Listas de objetos)
10. Salir");
    Console.WriteLine("\n");
    
    Console.WriteLine("Ingrese la opcion deseada:");
    
    // Manejo de errores sobre la opcion ingresada por el usuario
    
    int option = 0;

    string inputOption = Console.ReadLine()!;

    int.TryParse(inputOption, out option);

    if (!int.TryParse(inputOption, out option) || option <= 0 || option > 10)
    {
        Console.WriteLine(@"Opcion no valida o esta fuera de los parametros.
Vuelva a ingresar una opcion: ");
        continue;
    }

    switch (option)
    {
        case 1:
            LevelHelper.SumaNumerica();
            continue;
        case 2:
            LevelHelper.CalculoNotas();
            continue;
        case 3:
            LevelHelper.ManipulacionCadenas();
            continue;
        case 4:
            LevelHelper.OperacionesLogicas();
            continue;
        case 5:
            LevelHelper.AnalisisListNum();
            continue;
        case 6:
            LevelHelper.GestionTareas();
            continue;
        case 7:
            LevelHelper.ArreglosBusquedas();
            continue;
        case 8:
            continue;
        case 9:
            continue;
        case 10:
            Console.WriteLine("¡Gracias por usar nuestra plataforma! hasta la proxima.");
            break;
    }
    
    break;
}
