namespace PracticaGit_FrankPau_TarapePerez
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Persona persona = new Persona("Frank Tarape",20);
            Salutador salutador = new Salutador();
            salutador.Saluda(persona);
        }

    }
}
