using System;

class CajeroAutomatico
{
    static void Main(string[] args)
    {
        string numeroCuenta = "100200300";
        string nombreCliente = "Juan Pérez";
        string pin = "2580";
        decimal saldo = 2750.50m;
        decimal limiteDiario = 1200.00m;
        decimal montoRetiradoHoy = 350.00m;

        Console.WriteLine("=========================================");
        Console.WriteLine(" BANCO TECH");
        Console.WriteLine("=========================================");

        Console.Write("Ingrese número de cuenta: ");
        string cuentaIngresada = Console.ReadLine()!;

        Console.Write("Ingrese PIN: ");
        string pinIngresado = Console.ReadLine()!;

        if (cuentaIngresada != numeroCuenta)
        {
            Console.WriteLine("Cuenta no encontrada.");
        }
        else if (pinIngresado != pin)
        {
            Console.WriteLine("PIN incorrecto.");
        }
        else
        {
            Console.WriteLine();
            Console.WriteLine($"Bienvenido {nombreCliente}");
            Menu(ref saldo, ref montoRetiradoHoy, limiteDiario, ref pin, nombreCliente, numeroCuenta);
        }

        Console.WriteLine();
        Console.WriteLine("Gracias por utilizar BancoTech.");
    }

    static void Menu(ref decimal saldo, ref decimal montoRetiradoHoy, decimal limiteDiario, ref string pin, string nombreCliente, string numeroCuenta)
    {
        Console.WriteLine();
        Console.WriteLine("=========================================");
        Console.WriteLine("Seleccione una opción");
        Console.WriteLine("1. Consultar saldo");
        Console.WriteLine("2. Retirar dinero");
        Console.WriteLine("3. Depositar dinero");
        Console.WriteLine("4. Transferir dinero");
        Console.WriteLine("5. Cambiar PIN");
        Console.WriteLine("6. Simular préstamo");
        Console.WriteLine("7. Ver resumen de cuenta");
        Console.WriteLine("8. Salir");
        Console.WriteLine("=========================================");
        Console.Write("Opción: ");

        string opcionStr = Console.ReadLine()!;
        int opcion;
        bool esNumero = int.TryParse(opcionStr, out opcion);

        if (!esNumero)
        {
            Console.WriteLine("Opción inválida.");
            Menu(ref saldo, ref montoRetiradoHoy, limiteDiario, ref pin, nombreCliente, numeroCuenta);
        }
        else
        {
            switch (opcion)
            {
                case 1: // Consultar saldo
                    decimal limiteRestante = limiteDiario - montoRetiradoHoy;
                    Console.WriteLine();
                    Console.WriteLine("----- Consulta de saldo -----");
                    Console.WriteLine($"Saldo actual: ${saldo:F2}");
                    Console.WriteLine($"Límite restante del día: ${limiteRestante:F2}");
                    Menu(ref saldo, ref montoRetiradoHoy, limiteDiario, ref pin, nombreCliente, numeroCuenta);
                    break;

                case 2: // Retirar dinero
                    Console.WriteLine();
                    Console.Write("Ingrese el monto a retirar: ");
                    string entrada = Console.ReadLine()!;
                    decimal monto;
                    bool esValido = decimal.TryParse(entrada, out monto);
                    limiteRestante = limiteDiario - montoRetiradoHoy;

                    if (!esValido)
                        Console.WriteLine("Monto inválido.");
                    else if (monto <= 0)
                        Console.WriteLine("El monto debe ser mayor que cero.");
                    else if (monto > saldo)
                        Console.WriteLine("No puede retirar más del saldo disponible.");
                    else if (monto > limiteRestante)
                        Console.WriteLine("No puede retirar más del límite diario restante.");
                    else if (monto > 500)
                        Console.WriteLine("No puede retirar más de $500 en una sola operación.");
                    else if (monto % 10 != 0)
                        Console.WriteLine("Solo se permiten múltiplos de $10.");
                    else
                    {
                        saldo -= monto;
                        montoRetiradoHoy += monto;
                        Console.WriteLine("Retiro realizado exitosamente.");
                        Console.WriteLine($"Nuevo saldo: ${saldo:F2}");
                    }
                    Menu(ref saldo, ref montoRetiradoHoy, limiteDiario, ref pin, nombreCliente, numeroCuenta);
                    break;

                case 3: // Depositar dinero
                    Console.WriteLine();
                    Console.Write("Ingrese el monto a depositar: ");
                    entrada = Console.ReadLine()!;
                    esValido = decimal.TryParse(entrada, out monto);

                    if (!esValido)
                        Console.WriteLine("Monto inválido.");
                    else if (monto <= 0)
                        Console.WriteLine("El monto debe ser mayor que cero.");
                    else if (monto > 5000)
                        Console.WriteLine("No se puede depositar más de $5,000.");
                    else if (monto % 10 != 0)
                        Console.WriteLine("Solo se permiten múltiplos de $10.");
                    else
                    {
                        saldo += monto;
                        if (monto > 2500)
                            Console.WriteLine("Depósito sujeto a revisión bancaria.");
                        Console.WriteLine($"Saldo actualizado: ${saldo:F2}");
                    }
                    Menu(ref saldo, ref montoRetiradoHoy, limiteDiario, ref pin, nombreCliente, numeroCuenta);
                    break;

                case 4: // Transferir dinero
                    Console.WriteLine();
                    Console.Write("Ingrese la cuenta destino: ");
                    string cuentaDestino = Console.ReadLine()!;
                    ulong cuentaComoNumero;
                    bool cuentaSonDigitos = ulong.TryParse(cuentaDestino, out cuentaComoNumero);

                    if (cuentaDestino == numeroCuenta)
                        Console.WriteLine("La cuenta destino no puede ser igual a la propia.");
                    else if (cuentaDestino.Length != 9 || !cuentaSonDigitos)
                        Console.WriteLine("La cuenta destino debe contener exactamente 9 dígitos.");
                    else
                    {
                        Console.Write("Ingrese el monto a transferir: ");
                        entrada = Console.ReadLine()!;
                        bool montoValido = decimal.TryParse(entrada, out monto);

                        if (!montoValido)
                            Console.WriteLine("Monto inválido.");
                        else if (monto <= 0)
                            Console.WriteLine("El monto debe ser mayor que cero.");
                        else if (monto % 10 != 0)
                            Console.WriteLine("Solo se permiten múltiplos de $10.");
                        else
                        {
                            decimal comision = (monto <= 500) ? 2 : (monto <= 1000 ? 5 : 8);
                            decimal totalDescuento = monto + comision;

                            if (totalDescuento > saldo)
                                Console.WriteLine("El monto no puede ser mayor al saldo disponible.");
                            else
                            {
                                saldo -= totalDescuento;
                                Console.WriteLine();
                                Console.WriteLine("Transferencia realizada exitosamente.");
                                Console.WriteLine($"Cuenta destino: {cuentaDestino}");
                                Console.WriteLine($"Monto: ${monto:F2}");
                                Console.WriteLine($"Comisión: ${comision:F2}");
                                Console.WriteLine($"Saldo restante: ${saldo:F2}");
                            }
                        }
                    }
                    Menu(ref saldo, ref montoRetiradoHoy, limiteDiario, ref pin, nombreCliente, numeroCuenta);
                    break;

                case 5: // Cambiar PIN
                    Console.WriteLine();
                    Console.Write("Ingrese el PIN actual: ");
                    string pinActual = Console.ReadLine()!;
                    if (pinActual != pin)
                        Console.WriteLine("El PIN actual es incorrecto.");
                    else
                    {
                        Console.Write("Ingrese el nuevo PIN: ");
                        string nuevoPin = Console.ReadLine()!;
                        int nuevoPinComoNumero;
                        bool pinSonDigitos = int.TryParse(nuevoPin, out nuevoPinComoNumero) && nuevoPinComoNumero >= 0;

                        if (nuevoPin == pin)
                            Console.WriteLine("El nuevo PIN debe ser diferente al anterior.");
                        else if (nuevoPin.Length != 4 || !pinSonDigitos)
                            Console.WriteLine("El PIN debe tener exactamente 4 dígitos.");
                        else if (nuevoPin[0] == '0')
                            Console.WriteLine("El PIN no puede iniciar con cero.");
                        else
                        {
                            Console.Write("Confirme el nuevo PIN: ");
                            string confirmacion = Console.ReadLine()!;
                            if (confirmacion != nuevoPin)
                                Console.WriteLine("La confirmación no coincide con el nuevo PIN.");
                            else
                            {
                                pin = nuevoPin;
                                Console.WriteLine("PIN actualizado correctamente.");
                            }
                        }
                    }
                    Menu(ref saldo, ref montoRetiradoHoy, limiteDiario, ref pin, nombreCliente, numeroCuenta);
                    break;

                case 6: // Simular préstamo
                    Console.WriteLine();
                    Console.Write("Ingrese el monto solicitado: ");
                    string entradaMonto = Console.ReadLine()!;
                    bool montoValido2 = decimal.TryParse(entradaMonto, out monto) && monto > 0;

                    if (!montoValido2)
                        Console.WriteLine("Monto inválido.");
                    else
                    {
                        Console.Write("Ingrese el plazo (12, 24 o 36 meses): ");
                        string plazoStr = Console.ReadLine()!;
                        int plazo;
                        bool plazoValido = int.TryParse(plazoStr, out plazo) && (plazo == 12 || plazo == 24 || plazo == 36);

                        if (!plazoValido)
                            Console.WriteLine("Plazo inválido. Debe ser 12, 24 o 36 meses.");
                        else
                        {
                            decimal tasa = (plazo == 12) ? 0.08m : (plazo == 24 ? 0.12m : 0.18m);
                            decimal interes = monto * tasa;
                            decimal totalPagar = monto + interes;
                            decimal cuotaMensual = totalPagar / plazo;

                            Console.WriteLine();
                            Console.WriteLine("----- Simulación de préstamo -----");
                            Console.WriteLine($"Interés: ${interes:F2}");
                            Console.WriteLine($"Total a pagar: ${totalPagar:F2}");
                            Console.WriteLine($"Cuota mensual: ${cuotaMensual:F2}");

                            if (monto > 15000)
                                Console.WriteLine("Requiere aprobación del gerente.");
                        }
                    }
                    Menu(ref saldo, ref montoRetiradoHoy, limiteDiario, ref pin, nombreCliente, numeroCuenta);
                    break;

                case 7: // Resumen de cuenta
                    limiteRestante = limiteDiario - montoRetiradoHoy;
                    string estado;
                    string mensaje;

                    if (saldo > 2000)
                        estado = "Cliente Oro";
                    else if (saldo >= 1000)
                        estado = "Cliente Plata";
                    else
                        estado = "Cliente Bronce";

                    if (saldo > 5000)
                        mensaje = "Excelente capacidad financiera.";
                    else if (saldo >= 2000)
                        mensaje = "Finanzas saludables.";
                    else if (saldo >= 1000)
                        mensaje = "Controle sus gastos.";
                    else
                        mensaje = "Nivel de saldo bajo.";

                    Console.WriteLine();
                    Console.WriteLine("----- Resumen de cuenta -----");
                    Console.WriteLine($"Cliente: {nombreCliente}");
                    Console.WriteLine($"Número de cuenta: {numeroCuenta}");
                    Console.WriteLine($"Saldo actual: ${saldo:F2}");
                    Console.WriteLine($"Monto retirado hoy: ${montoRetiradoHoy:F2}");
                    Console.WriteLine($"Límite restante: ${limiteRestante:F2}");
                    Console.WriteLine($"Estado de la cuenta: {estado}");
                    Console.WriteLine($"Mensaje: {mensaje}");
                    Menu(ref saldo, ref montoRetiradoHoy, limiteDiario, ref pin, nombreCliente, numeroCuenta);
                    break;

                case 8: // Salir
                    Console.WriteLine("Saliendo del sistema...");
                    break;

                default:
                    Console.WriteLine("Opción inválida.");
                    Menu(ref saldo, ref montoRetiradoHoy, limiteDiario, ref pin, nombreCliente, numeroCuenta);
                    break;
            }
        }
    }
}

