namespace DesafioRpg;

public class Heroi : Entidade
{
    public TipoClasse Classe { get; }
    private int Forca { get; }

    public Heroi(string nome, TipoClasse classe, int vida, int forca)
    {
        Nome = nome;
        Classe = classe;
        PontosDeVida = vida;
        Forca = forca;
    }

    public override void Atacar(ICombate alvo)
    {
        Console.WriteLine($"{Nome}, o {Classe}, ataca {alvo.Nome} causando {Forca} de dano!");
        alvo.ReceberDano(Forca);
    }

    public void UsarPocao()
    {
        PontosDeVida += 20;
        Console.WriteLine($"{Nome} usou uma poção e recuperou 20 pontos de vida!");
    }

    public void UsarPocao(int pontosDeCura)
    {
        PontosDeVida += pontosDeCura;
        Console.WriteLine($"{Nome} usou uma poção e recuperou {pontosDeCura} pontos de vida!");
    }
}
