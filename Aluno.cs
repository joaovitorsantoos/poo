namespace poo
{
    public class Aluno
    {
        public int Matricula { get; set; }
        public string Nome { get; set; }
        public string Telefone { get; set; }

        public void RealizarMatricula()
        {
            Matricula = new Random().Next();
            Console.WriteLine("Matricula Realizada!");
        }
    }
}