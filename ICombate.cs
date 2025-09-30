namespace DesafioRpg;

public interface ICombate
{
    string Nome { get; }
    int PontosDeVida { get; }
    void Atacar(ICombate alvo);
    void ReceberDano(int dano);
}
