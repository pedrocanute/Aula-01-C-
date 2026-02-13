Random random = new Random();

Console.WriteLine("Digite quantas vezes quer jogar o dado: ");
int qtdJogadas = Int32.Parse(Console.ReadLine());

int[] jogadas = new int[qtdJogadas];
int[] contadorFaces = new int[6];

for (int i = 0;  i < qtdJogadas; i++)
{
    int numeroSorteado = random.Next(1, 7);
    jogadas[i] = numeroSorteado;
    contadorFaces[numeroSorteado - 1]++;
}

for (int i = 0; i < 6; i++)
{
    Console.WriteLine($"Face {i + 1}: caiu {contadorFaces[i]} vezes");
}

Console.WriteLine("Dados Sorteados: ");
for (int i = 0; i < qtdJogadas; i++)
{
    Console.Write(jogadas[i] + " | ");
}