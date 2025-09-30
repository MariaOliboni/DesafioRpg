namespace DesafioRpg;

public class Monstro : Entidade
{
    private int DanoBase { get; }

    public Monstro(string nome, int vida, int dano)
    {
        Nome = nome;
        PontosDeVida = vida;
        DanoBase = dano;
    }

    public override void Atacar(ICombate alvo)
    {
        Console.WriteLine($"{Nome} ataca {alvo.Nome} causando {DanoBase} de dano");

        alvo.ReceberDano(DanoBase);
    }

}
