namespace DesafioRpg;

internal class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Digite o nome do seu herói");
        string nomeHeroi = Console.ReadLine();

        Console.WriteLine($"Escolha a classe de {nomeHeroi} ");
        Console.WriteLine("1 - Guerreiro \n2 - Mago \n3 - Arqueiro");
        int escolhaClasse = int.Parse(Console.ReadLine());

        TipoClasse classeEscolhida = (TipoClasse)(escolhaClasse - 1);
        Heroi heroi = new Heroi(nomeHeroi, classeEscolhida, 100, 15);

        Monstro monstro = new Monstro("Orc", 80, 10);
        Console.WriteLine("Vai começar a batalha!!");


        while (heroi.PontosDeVida > 0 && monstro.PontosDeVida > 0)
        {
            Console.WriteLine($"Herói: {heroi.Nome} ({heroi.PontosDeVida} PV) | Monstro: {monstro.Nome} ({monstro.PontosDeVida} PV)");
            Console.WriteLine("O que você faz?");
            Console.WriteLine("1. Atacar");
            Console.WriteLine("2. Usar Poção");
            int acao = int.Parse(Console.ReadLine());

            if (acao == 1)
            {
                heroi.Atacar(monstro);
            }
            else if (acao == 2)
            {
                heroi.UsarPocao();
            }

            if (monstro.PontosDeVida > 0)
            {
                monstro.Atacar(heroi);
            }
        }
        Console.WriteLine("--- FIM DA BATALHA ---");
        if (heroi.PontosDeVida > 0)
        {
            Console.WriteLine("Você venceu! Parabéns!");
        }
        else
        {
            Console.WriteLine("Você foi derrotado. Tente novamente.");
        }
    }
}
