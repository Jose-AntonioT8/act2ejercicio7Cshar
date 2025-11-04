using System;

public class TransmisionEventArgs : EventArgs
{
    public string Titulo { get; set; }
    public double Duracion { get; set; }
}

public class ControlTransmision
{
    public event EventHandler<TransmisionEventArgs> TransmisionFinalizada;

    public void FinalizarTransmision(string titulo, double duracion)
    {
        TransmisionFinalizada?.Invoke(this, new TransmisionEventArgs { Titulo = titulo, Duracion = duracion });
    }
}

public class ServicioNotificacionUsuario
{
    public void EnviarNotificacion(object sender, TransmisionEventArgs e)
    {
        Console.WriteLine($"'{e.Titulo}' ha finalizado. Duración: {e.Duracion} minutos");
    }
}

public class ServicioRegistroEventos
{
    public void RegistrarEvento(object sender, TransmisionEventArgs e)
    {
        Console.WriteLine($"Registro: '{e.Titulo}' finalizada y registrada ");
    }
}

class Program
{
    static void Main()
    {
        var control = new ControlTransmision();
        var notificacion = new ServicioNotificacionUsuario();
        var registro = new ServicioRegistroEventos();

        control.TransmisionFinalizada += notificacion.EnviarNotificacion;
        control.TransmisionFinalizada += registro.RegistrarEvento;

        control.FinalizarTransmision("directito en twich", 120);
    }
}
