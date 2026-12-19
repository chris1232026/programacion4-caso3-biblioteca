using System;
using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
Console.OutputEncoding = System.Text.Encoding.UTF8;

// =========================================================
// 1. SALIDA ORIGINAL (Debe ser idéntica al código inicial)
// =========================================================
var ejemplar = new Ejemplar("Patrones de diseño (Gamma)");
ejemplar.Prestar("Carla");
ejemplar.Prestar("Diego");
ejemplar.Devolver();
ejemplar.EnviarAReparacion();
ejemplar.Prestar("Diego");
ejemplar.TerminarReparacion();
ejemplar.Prestar("Diego");

var multas = new CalculadoraMultas();
Console.WriteLine($"Multa estudiante, 5 días: Bs {multas.Multa(new MultaEstudiante(), 5):0.00}");
Console.WriteLine($"Multa docente, 5 días: Bs {multas.Multa(new MultaDocente(), 5):0.00}");
Console.WriteLine($"Multa externo, 5 días: Bs {multas.Multa(new MultaExterno(), 5):0.00}");

// =========================================================
// 2. PRUEBA DE LOS DOS CAMBIOS PEDIDOS
// =========================================================
Console.WriteLine("\n--- Pruebas de nuevos cambios ---");

// Cambio 1: Estado RESERVADO
var ejemplar2 = new Ejemplar("Clean Code (Martin)");
ejemplar2.Reservar("Ana");
ejemplar2.Prestar("Luis"); // No debe permitir prestar si está reservado

// Cambio 2: Tipo de lector EGRESADO (Bs 2 por día)
Console.WriteLine($"Multa egresado, 5 días: Bs {multas.Multa(new MultaEgresado(), 5):0.00}");

// =========================================================
// PATRÓN STATE (Problema 1: Estados del Ejemplar)
// =========================================================
interface IEstadoEjemplar
{
    void Prestar(Ejemplar ejemplar, string lector);
    void Devolver(Ejemplar ejemplar);
    void EnviarAReparacion(Ejemplar ejemplar);
    void TerminarReparacion(Ejemplar ejemplar);
}

class EstadoDisponible : IEstadoEjemplar
{
    public void Prestar(Ejemplar ejemplar, string lector)
    {
        ejemplar.CambiarEstado(new EstadoPrestado());
        Console.WriteLine($"Prestado a {lector}: {ejemplar.Titulo}");
    }

    public void Devolver(Ejemplar ejemplar)
    {
        Console.WriteLine("No se puede devolver: no está prestado");
    }

    public void EnviarAReparacion(Ejemplar ejemplar)
    {
        ejemplar.CambiarEstado(new EstadoEnReparacion());
        Console.WriteLine($"Enviado a reparación: {ejemplar.Titulo}");
    }

    public void TerminarReparacion(Ejemplar ejemplar)
    {
        Console.WriteLine("No estaba en reparación");
    }
}

class EstadoPrestado : IEstadoEjemplar
{
    public void Prestar(Ejemplar ejemplar, string lector)
    {
        Console.WriteLine($"No se puede prestar a {lector}: ya está prestado");
    }

    public void Devolver(Ejemplar ejemplar)
    {
        ejemplar.CambiarEstado(new EstadoDisponible());
        Console.WriteLine($"Devuelto: {ejemplar.Titulo}");
    }

    public void EnviarAReparacion(Ejemplar ejemplar)
    {
        Console.WriteLine("No se puede reparar: está prestado");
    }

    public void TerminarReparacion(Ejemplar ejemplar)
    {
        Console.WriteLine("No estaba en reparación");
    }
}

class EstadoEnReparacion : IEstadoEjemplar
{
    public void Prestar(Ejemplar ejemplar, string lector)
    {
        Console.WriteLine($"No se puede prestar a {lector}: está en reparación");
    }

    public void Devolver(Ejemplar ejemplar)
    {
        Console.WriteLine("No se puede devolver: está en reparación");
    }

    public void EnviarAReparacion(Ejemplar ejemplar)
    {
        Console.WriteLine("Ya está en reparación");
    }

    public void TerminarReparacion(Ejemplar ejemplar)
    {
        ejemplar.CambiarEstado(new EstadoDisponible());
        Console.WriteLine($"Reparado y disponible: {ejemplar.Titulo}");
    }
}

// --- CAMBIO 1: Nuevo estado RESERVADO (sin tocar los otros estados) ---
class EstadoReservado : IEstadoEjemplar
{
    private readonly string reservadoPor;
    public EstadoReservado(string lector) => reservadoPor = lector;

    public void Prestar(Ejemplar ejemplar, string lector)
    {
        Console.WriteLine($"No se puede prestar a {lector}: está reservado por {reservadoPor}");
    }

    public void Devolver(Ejemplar ejemplar)
    {
        Console.WriteLine("No se puede devolver: está reservado, no prestado");
    }

    public void EnviarAReparacion(Ejemplar ejemplar)
    {
        Console.WriteLine("No se puede reparar: está reservado");
    }

    public void TerminarReparacion(Ejemplar ejemplar)
    {
        Console.WriteLine("No estaba en reparación");
    }
}

class Ejemplar
{
    public string Titulo { get; }
    private IEstadoEjemplar estado;

    public Ejemplar(string titulo)
    {
        Titulo = titulo;
        estado = new EstadoDisponible();
    }

    public void CambiarEstado(IEstadoEjemplar nuevoEstado)
    {
        estado = nuevoEstado;
    }

    public void Prestar(string lector) => estado.Prestar(this, lector);
    public void Devolver() => estado.Devolver(this);
    public void EnviarAReparacion() => estado.EnviarAReparacion(this);
    public void TerminarReparacion() => estado.TerminarReparacion(this);

    // Método para activar el cambio 1 (solo permite reservar si está disponible)
    public void Reservar(string lector)
    {
        if (estado is EstadoDisponible)
        {
            CambiarEstado(new EstadoReservado(lector));
            Console.WriteLine($"Reservado para {lector}: {Titulo}");
        }
        else
        {
            Console.WriteLine($"No se puede reservar para {lector}: no está disponible");
        }
    }
}

// =========================================================
// PATRÓN STRATEGY (Problema 2: Cálculo de Multas)
// =========================================================
interface IEstrategiaMulta
{
    decimal Calcular(int diasDeAtraso);
}

class MultaEstudiante : IEstrategiaMulta
{
    public decimal Calcular(int diasDeAtraso) => diasDeAtraso * 1.00m;
}

class MultaDocente : IEstrategiaMulta
{
    public decimal Calcular(int diasDeAtraso) => 0m;
}

class MultaExterno : IEstrategiaMulta
{
    public decimal Calcular(int diasDeAtraso) => diasDeAtraso * 3.00m + 10m; // más Bs 10 de gastos
}

// --- CAMBIO 2: Nuevo lector EGRESADO (sin tocar CalculadoraMultas) ---
class MultaEgresado : IEstrategiaMulta
{
    public decimal Calcular(int diasDeAtraso) => diasDeAtraso * 2.00m;
}

class CalculadoraMultas
{
    public decimal Multa(IEstrategiaMulta estrategia, int diasDeAtraso)
    {
        return estrategia.Calcular(diasDeAtraso);
    }
}
