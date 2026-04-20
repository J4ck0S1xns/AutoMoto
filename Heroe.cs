using System;

// CLASE CON MALA ARQUITECTURA (Todo es público y desprotegido)
public class Heroe 
{
    public string nombre; // Campo público: Peligroso [cite: 16, 41]

    //cambiando de public -> private
    private int puntosVida; // Campo público: Peligroso [cite: 16, 41]

    public string Nombre
    {
        get{return nombre;}
        set{nombre = value;}
    }

    public int PuntosVida
    {
        get{return puntosVida;}
        set{puntosVida = value >= 0 ? value: 0;}
    }
}
//recordatorio que cada apunte sobre el lenguaje C# lo vale para todos los demás lenguajes de programación orientada a objetos, como Java, C++, Python, etc.
class Program 
{
    static void Main() // Punto de entrada obligatorio 
    {
        Heroe miHeroe = new Heroe(); // Instanciación [cite: 10]
        
        miHeroe.nombre = "Arturo";

        //get {return miHeroe.puntosVida};

        miHeroe.PuntosVida = -500; // ¡ERROR LÓGICO! La salud no debería ser negativa.

        Console.WriteLine("Héroe: "+miHeroe.nombre+", Vida: "+miHeroe.PuntosVida);
    }
}