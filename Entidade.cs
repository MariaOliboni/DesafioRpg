namespace DesafioRpg
{
    public abstract class Entidade : ICombate
    {
        public string Nome { get; protected set; }
        public int PontosDeVida { get; protected set; }

        public abstract void Atacar(ICombate alvo);

        public void ReceberDano(int dano)
        {
            PontosDeVida -= dano;
            if (PontosDeVida < 0)
            {
                PontosDeVida = 0;
            }
            Console.WriteLine($"{Nome} recebeu {dano} de dano!! \nVida restante: {PontosDeVida}");
        }
    }
}
