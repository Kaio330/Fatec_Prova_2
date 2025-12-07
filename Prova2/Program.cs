//respostas prguntas prova 
/*
    1- Uma lista é um local para guardar valores do mesmo tipo e com acesso para conferi-los; um dicionário é um local para armazenar vári os valores com determinadas chaves que podem ser chamadas para exibirem o valor. Tupla é uma lista de valores fixos que não podem ser alterados.
    2- Os operadores lógicos são símbolos que modificam expressões para produzir um resultado falso ou verdadeiro. Eles são: ||, &&, !.
    3- A estrutura de repetição for serve para quando sabemos quantas vezes será necessária a repetição; a repetição while serve para quando não sabemos a quantidade de repetição. Por exemplo: sabemos quantas vezes o laço precisa rodar para fazermos uma tabuada, mas não sabemos quantas vezes o usuário pode clicar em uma condição.
    4- Variáveis globais podem ser chamadas em quaisquer lugares do código; variáveis locais, como o nome já diz, podem ser chamadas apenas dentro do bloco de código onde foram criadas
 */

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Prova
{
    public static class Prova_2
    {
        public static void Main()
        {

            void MenuOpcoes()
            {
                Console.WriteLine("Seja Bem Vindo!!\n");

                Console.WriteLine("1 - Atividade_1");
                Console.WriteLine("2 - Atividade_2");
                Console.WriteLine("3 - Atividade_3");
                Console.WriteLine("4 - Atividade_4");
                Console.WriteLine("5 - Atividade_5");
                Console.WriteLine("6 - Atividade_6");
                Console.WriteLine("7 - Sair");

                String OpcaoEscolhida = Console.ReadLine();
                int OpcaoDigitada = int.Parse(OpcaoEscolhida);

                switch (OpcaoDigitada)
                {
                    case 1:
                        Console.Clear();
                        Atividade_1();
                        break;

                    case 2:
                        Console.Clear();
                        Atividade_2();
                        break;

                    case 3:
                        Console.Clear();
                        Atividade_3();
                        break;

                    case 4:
                        Console.Clear();
                        Atividade_4();
                        break;

                    case 5:
                        Console.Clear();
                        Atividade_5();
                        break;

                    case 6:
                        Console.Clear();
                        Atividade_6();
                        break;

                    case 7:
                        Console.WriteLine("Obrigado por Utilizar meu sistema!");
                        break;

                    default:
                        Console.WriteLine("Opção Inválida!!");
                        break;
                }
                Console.Clear();
            }
            MenuOpcoes();



            void Atividade_1()
            {
                List<int> numeros = new List<int>();
                int repetidor = 0;
                List<int> primos = new List<int>();


                Console.Write("Quantos números inteiros você deseja inserir? ");
                repetidor = Convert.ToInt32(Console.ReadLine()!);

                for (int i = 0; i < repetidor; i++)
                {
                    Console.Write("Digite um número inteiro: ");
                    int numero = Convert.ToInt32(Console.ReadLine()!);
                    numeros.Add(numero);



                    if (numeros[i] == 2)
                    {
                        Console.WriteLine($"Numero primo");
                        primos.Add(numeros[i]);
                        continue;
                    }
                    if (numeros[i] / 1 == numeros[i] && numeros[i] / numeros[i] == 1 && !(numeros[i] % 2 == 0))
                    {
                        Console.WriteLine($"Numero primo");
                        primos.Add(numeros[i]);
                    }
                    else
                    {
                        Console.WriteLine($"Numero não primo");
                    }
                }



                Console.WriteLine("Números primos inseridos: ");
                primos.ForEach(Console.WriteLine);

            }

            void Atividade_2()
            {
                Dictionary<string, List<float>> Produtos = new Dictionary<string, List<float>>();
                int escolha = 0;
                int cont = 0;

                while (cont == 0)
                {
                    Console.Clear();
                    Console.WriteLine("Menu de opções:");
                    Console.WriteLine("1 - Adicionar produto");
                    Console.WriteLine("2 - Remover produto");
                    Console.WriteLine("3 - Consultar produto");
                    Console.WriteLine("4 - Listar produtos");
                    Console.WriteLine("5 - Sair");
                    escolha = int.Parse(Console.ReadLine()!);

                    switch (escolha)
                    {
                        case 1:
                            Console.Clear();
                            Console.WriteLine("Opção 1 selecionada");
                            Console.WriteLine("Adicionar produto");

                            Console.WriteLine("Digite o nome do produto:");
                            string nomeProduto = Console.ReadLine()!;
                            Console.WriteLine("Digite o preço do produto:");
                            float precoProduto = float.Parse(Console.ReadLine()!);
                            Console.WriteLine("Digite a quantidade do produto:");
                            float quantidadeProduto = float.Parse(Console.ReadLine()!);

                            if (Produtos.ContainsKey(nomeProduto))
                            {
                                Produtos[nomeProduto].Add(precoProduto);
                            }
                            else
                            {
                                Produtos[nomeProduto] = new List<float> { precoProduto, quantidadeProduto };
                            }
                            break;

                        case 2:
                            Console.Clear();
                            Console.WriteLine("Opção 2 selecionada");
                            Console.WriteLine("Remover produto");
                            Console.WriteLine("Digite o nome do produto a ser removido:");
                            string nomeRemover = Console.ReadLine()!;
                            if (Produtos.ContainsKey(nomeRemover))
                            {
                                Produtos.Remove(nomeRemover);
                                Console.WriteLine("Produto removido com sucesso.");
                            }
                            else
                            {
                                Console.WriteLine("Produto não encontrado.");
                            }
                            break;

                        case 3:
                            Console.Clear();
                            Console.WriteLine("Opção 3 selecionada");
                            Console.WriteLine("Consultar produto");
                            Console.WriteLine("Digite o nome do produto a ser consultado:");
                            string nomeConsultar = Console.ReadLine()!;
                            if (Produtos.ContainsKey(nomeConsultar))
                            {
                                List<float> detalhes = Produtos[nomeConsultar];
                                Console.WriteLine($"Produto: {nomeConsultar}, Preço: {detalhes[0]}, Quantidade: {detalhes[1]}");
                            }
                            else
                            {
                                Console.WriteLine("Produto não encontrado.");
                            }
                            Console.WriteLine("Aperte qualquer botão para retornar");
                            Console.ReadKey();
                            break;

                        case 4:
                            Console.Clear();
                            Console.WriteLine("Opção 4 selecionada");
                            Console.WriteLine("Listar produtos");
                            foreach (var produto in Produtos)
                            {
                                Console.WriteLine($"Produto: {produto.Key}, Preço: {produto.Value[0]}, Quantidade: {produto.Value[1]}");
                            }
                            Console.WriteLine("Aperte qualquer botão para retornar");
                            Console.ReadKey();
                            break;

                        case 5:
                            Console.WriteLine("Opção 5 selecionada");
                            Console.WriteLine("Saindo do programa.");
                            cont = 1;
                            break;
                    }
                }

                Console.WriteLine("Aperte qualquer tecla...");
                Console.ReadKey();
                Console.Clear();
                MenuOpcoes();
            }

            void Atividade_3()
            {

                List<string> palavras = new List<string>();
                List<string> palavrasUtilizadas = new List<string>();

                Console.WriteLine("Bem vindo ao jogo da forca");

                palavras.Add("programacao");
                palavras.Add("computador");
                palavras.Add("desenvolvedor");
                palavras.Add("linguagem");

                Random random = new Random();
                int index = random.Next(palavras.Count);
                string palavraEscolhida = palavras[index];
                char[] letrasDescobertas = new string('_', palavraEscolhida.Length).ToCharArray();
                int tentativasRestantes = 6;
                bool palavraCompleta = false;
                while (tentativasRestantes > 0 && !palavraCompleta)
                {
                    Console.WriteLine($"\nPalavra: {new string(letrasDescobertas)}");
                    Console.WriteLine($"Tentativas restantes: {tentativasRestantes}");
                    Console.Write("Digite uma letra: ");
                    char letraDigitada = Console.ReadLine()[0];
                    if (palavrasUtilizadas.Contains(letraDigitada.ToString()))
                    {
                        Console.WriteLine("Você já utilizou essa letra. Tente outra.");
                        continue;
                    }
                    palavrasUtilizadas.Add(letraDigitada.ToString());
                    if (palavraEscolhida.Contains(letraDigitada))
                    {
                        for (int i = 0; i < palavraEscolhida.Length; i++)
                        {
                            if (palavraEscolhida[i] == letraDigitada)
                            {
                                letrasDescobertas[i] = letraDigitada;
                            }
                        }
                    }
                    else
                    {
                        tentativasRestantes--;
                        Console.WriteLine("Letra incorreta!");
                    }
                    palavraCompleta = !letrasDescobertas.Contains('_');
                }

                if (palavraCompleta)
                {
                    Console.WriteLine($"\nParabéns! Você descobriu a palavra: {palavraEscolhida}");
                }
                else
                {
                    Console.WriteLine($"\nVocê perdeu! A palavra era: {palavraEscolhida}");
                }

                Console.WriteLine("Aperte qualquer tecla...");
                Console.ReadKey();
                Console.Clear();
                MenuOpcoes();
            }

            void Atividade_4()
            {
                List<int> lista1 = new List<int> { 1, 2, 6, 4, 5 };
                List<int> lista2 = new List<int> { 4, 5, 6, 7, 8 };

                static List<int> listasConferidas(List<int> ints, List<int> ints1)
                {
                    List<int> comuns = new List<int>();

                    for (int i = 0; i < ints.Count; i++)
                    {
                        if (ints1.Contains(ints[i]))
                        {
                            comuns.Add(ints[i]);
                        }
                    }

                    return comuns;
                }

                Console.WriteLine("Números em comum entre as duas listas:");
                listasConferidas(lista1, lista2).ForEach(Console.WriteLine);

                Console.WriteLine("Digite um valor");
                int valor = int.Parse(Console.ReadLine()!);

                Console.WriteLine("Digite outro valor");
                int valor2 = int.Parse(Console.ReadLine()!);

                int[,] matriz = new int[valor, valor2];

                int comparador = 0;

                Console.WriteLine($"Preencha a matriz com {valor * valor2} valores:");

                for (int i = 0; i < valor; i++)
                {
                    for (int j = 0; j < valor2; j++)
                    {
                        Console.WriteLine($"Digite o valor para a posição [{i},{j}]:");
                        matriz[i, j] = int.Parse(Console.ReadLine()!);

                        if (matriz[i, j] > comparador)
                        {
                            comparador = matriz[i, j];
                        }
                    }
                }

                Console.WriteLine($"O maior valor na matriz é: {comparador}");


                Console.WriteLine("Aperte qualquer tecla...");
                Console.ReadKey();
                Console.Clear();
                MenuOpcoes();
            }

            void Atividade_5()
            {
                int[,] zeros = new int[3, 3];
                int[,] aleatorias = new int[4, 4];
                int comparador2 = 0;
                string posicao = "";
                Random rand = new Random();


                for (int i = 0; i < 3; i++)
                {
                    for (int j = 0; j < 3; j++)
                    {
                        zeros[i, j] = 0;
                        Console.Write(zeros[i, j] + " ");
                    }
                    Console.WriteLine();
                }

                for (int i = 0; i < 4; i++)
                {
                    for (int j = 0; j < 4; j++)
                    {
                        aleatorias[i, j] = rand.Next(1, 101);
                        Console.Write(aleatorias[i, j] + " ");
                        if (aleatorias[i, j] > comparador2)
                        {
                            comparador2 = aleatorias[i, j];
                            posicao = $"Linha: {i} Coluna: {j}";
                        }
                    }
                    Console.WriteLine();
                }

                Console.WriteLine($"O maior valor na matriz aleatória é: {comparador2} na posição {posicao}");

                Console.WriteLine("Aperte qualquer tecla...");
                Console.ReadKey();
                Console.Clear();
                MenuOpcoes();
            }

            void Atividade_6()
            {
                Dictionary<string, List<string>> tarefas = new Dictionary<string, List<string>>();
                int opcao = 0;
                int opcao2 = 0;



                while (opcao2 == 0)
                {
                    Console.Clear();
                    Console.WriteLine("Menu de Tarefas:");
                    Console.WriteLine("1. Adicionar uma nova tarefa");
                    Console.WriteLine("2. Marcar tarefas como concluidas");
                    Console.WriteLine("3. Listar todas as tarefas");
                    Console.WriteLine("4. Listar tarefas por prazo");
                    Console.WriteLine("5. Editar uma tarefa existente");
                    Console.WriteLine("6. Sair");
                    opcao = Convert.ToInt32(Console.ReadLine());


                    switch (opcao)
                    {

                        case 1:
                            Console.Clear();
                            Console.WriteLine("Adicionar uma nova tarefa:");
                            Console.WriteLine("Digite o nome da tarefa:");
                            string nomeTarefa = Console.ReadLine()!;

                            Console.WriteLine("Digite a Descrição da Tarefa:");
                            string descricao = Console.ReadLine()!;

                            Console.WriteLine("Digite o prazo para essa tarefa em dias:");
                            string prazo = Console.ReadLine()!;

                            if (tarefas.ContainsKey(nomeTarefa))
                            {
                                tarefas[nomeTarefa].Add(descricao);
                            }
                            else
                            {
                                tarefas[nomeTarefa] = new List<string>() { descricao, prazo, "Pendente" };
                            }
                            Console.WriteLine("Tarefa adicionada com sucesso.");
                            Console.WriteLine("Pressione qualquer tecla para continuar...");
                            Console.ReadKey();
                            break;

                        case 2:
                            Console.Clear();
                            Console.WriteLine("Marcar tarefas como concluidas");
                            Console.WriteLine("Digite o nome da tarefa a ser maracada como concluida:");

                            string tarefa = Console.ReadLine()!;

                            if (tarefas.ContainsKey(tarefa))
                            {
                                foreach (var taks in tarefas)
                                {
                                    if (taks.Key == tarefa)
                                    {
                                        taks.Value[2] = "Concluido";
                                    }
                                }
                            }
                            else
                            {
                                Console.WriteLine("Tarefa não encontrada.");
                            }
                            Console.WriteLine("Pressione qualquer tecla para continuar...");
                            Console.ReadKey();
                            break;

                        case 3:
                            Console.Clear();
                            Console.WriteLine("Lista de tarefas:");

                            foreach (var t in tarefas)
                            {
                                if (t.Value[2] == "Concluido")
                                {
                                    Console.WriteLine($"Tarefas concluidas: Nome: {t.Key}, Descrição: {t.Value[0]}, Prazo: {t.Value[1]}, Status: {t.Value[2]}");
                                }
                                else
                                {
                                    Console.WriteLine($"Tarefas pendentes: Nome: {t.Key}, Descrição: {t.Value[0]}, Prazo: {t.Value[1]}, Status: {t.Value[2]}");
                                }
                            }
                            Console.WriteLine("Digite qualquer tecla para sair");
                            Console.ReadKey();
                            break;
                        case 4:
                            Console.Clear();
                            Console.WriteLine("Listar tarefas por prazo:");
                            foreach (var t in tarefas)
                            {
                                if (Convert.ToInt32(t.Value[1]) <= 10)
                                {
                                    Console.WriteLine($"Tarefas com 10 ou menos dias: {t.Key}, Descrição:  {t.Value[0]} , Prazo:  {t.Value[1]} , Status: {t.Value[2]}");
                                }
                                else if (Convert.ToInt32(t.Value[1]) > 10 && Convert.ToInt32(t.Value[1]) <= 20)
                                {
                                    Console.WriteLine($"Tarefas com 11 a 20 dias: {t.Key}, Descrição:  {t.Value[0]} , Prazo:  {t.Value[1]} , Status: {t.Value[2]}");
                                }
                                else
                                {
                                    Console.WriteLine($"Tarefas com mais de 20 dias: {t.Key}, Descrição:  {t.Value[0]} , Prazo:  {t.Value[1]} , Status: {t.Value[2]}");
                                }
                            }
                            Console.WriteLine("Digite qualquer tecla para sair");
                            Console.ReadKey();

                            break;
                        case 5:
                            Console.Clear();
                            Console.WriteLine("Editar uma tarefa existente");
                            Console.WriteLine("Digite o nome da tarefa a ser editada:");
                            string tarefaEditar = Console.ReadLine()!;

                            if (tarefas.ContainsKey(tarefaEditar))
                            {
                                Console.WriteLine("Digite a nova descrição da tarefa:");
                                string novaDescricao = Console.ReadLine()!;
                                Console.WriteLine("Digite o novo prazo para essa tarefa em dias:");
                                string novoPrazo = Console.ReadLine()!;

                                Console.WriteLine("Qual o Status da tarefa? \n Digite C ou P:");
                                string novoStatus = Console.ReadLine()!;

                                if (novoStatus.ToUpper() == "C")
                                {
                                    tarefas[tarefaEditar][2] = "Concluido";
                                }
                                else
                                {
                                    tarefas[tarefaEditar][2] = "Pendente";
                                }

                                tarefas[tarefaEditar][0] = novaDescricao;
                                tarefas[tarefaEditar][1] = novoPrazo;
                                Console.WriteLine("Tarefa atualizada com sucesso.");
                                Console.WriteLine("Pressione qualquer tecla para continuar...");
                                Console.ReadKey();
                            }
                            else
                            {
                                Console.WriteLine("Tarefa não encontrada.");
                            }
                            break;

                        case 6:
                            Console.WriteLine("Saindo do programa...");
                            opcao2 = 1;
                            break;
                    }

                }

                Console.WriteLine("Aperte qualquer tecla...");
                Console.ReadKey();
                Console.Clear();
                MenuOpcoes();
            }

        }
    }
}
