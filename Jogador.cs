namespace ProjetoFinal
{
    // Representa um jogador de basquete
    public class Jogador
    {
        private int id;
        private string nome;
        private int idade;
        private string time;
        private int camisa;

        public int Id { get => id; set => id = value; }
        public string Nome { get => nome; set => nome = value; }
        public int Idade { get => idade; set => idade = value; }
        public string Time { get => time; set => time = value; }
        public int Camisa { get => camisa; set => camisa = value; }
    }
}
