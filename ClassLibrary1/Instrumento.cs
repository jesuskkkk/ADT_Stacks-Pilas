namespace ClassLibrary1
{
    public class Instrumento
    {
        public string Modelo { get; set; }
        public string Num_serie { get; set; }

       public void ToString()
        {
            Console.WriteLine($"Modelo: {Modelo}, Numero de serie: {Num_serie}");
        }
    }

  

}
