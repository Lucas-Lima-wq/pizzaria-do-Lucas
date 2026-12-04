using System;
using System.Collections.Generic;

namespace pizzariaLucas
{
    public abstract class Produto
    {
        public string Nome { get; set; }
        public double Preco { get; set; }

        public Produto(string nome, double preco)
        {
            Nome = nome;
            Preco = preco;
        }

        public virtual string ExibirDetalhes()
        {
            return $"{Nome} - R$ {Preco:F2}";
        }
    }

    public class Pizza : Produto
    {
        public string Tamanho { get; set; }

        public Pizza(string sabor, string tamanho, double preco) : base(sabor, preco)
        {
            Tamanho = tamanho;
        }

        public override string ExibirDetalhes()
        {
            return $"Pizza {Nome} [{Tamanho}] => R$ {Preco:F2}";
        }
    }

    public class Bebida : Produto
    {
        public string Volume { get; set; }

        public Bebida(string nome, string volume, double preco) : base(nome, preco)
        {
            Volume = volume;
        }

        public override string ExibirDetalhes()
        {
            return $"{Nome} [{Volume}] => R$ {Preco:F2}";
        }
    }

    public class ItemPedido
    {
        public Produto Item { get; set; }
        public int Quantidade { get; set; }

        public ItemPedido(Produto item, int quantidade)
        {
            Item = item;
            Quantidade = quantidade;
        }

        public double CalcularSubtotal()
        {
            return Item.Preco * Quantidade;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            List<Produto> cardapio = new List<Produto>
            {
                new Pizza("Frango com Catupiry", "Broto", 29.50),
                new Pizza("Frango com Catupiry", "Grande", 48.90),
                new Pizza("Quatro Queijos", "Broto", 31.00),
                new Pizza("Quatro Queijos", "Grande", 52.50),
                new Pizza("Marguerita Especial", "Grande", 46.00),
                new Pizza("Chocolate com Morango", "Broto", 33.00),
                new Bebida("Coca-Cola Zero", "Lata 350ml", 6.50),
                new Bebida("Coca-Cola Original", "2 Litros", 15.50),
                new Bebida("Suco Natural de Maracujá", "500ml", 9.80),
                new Bebida("Suco Natural de Abacaxi com Hortelã", "500ml", 10.20)
            };

            List<ItemPedido> carrinho = new List<ItemPedido>();
            int opcao = 0;

            while (opcao != 4)
            {
                Console.Clear();
                Console.WriteLine("*************************************************");
                Console.WriteLine("*            pizzariaLucas - PEDIDOS            *");
                Console.WriteLine("*************************************************");
                Console.WriteLine(" 1) Visualizar Produtos (Cardapio)");
                Console.WriteLine(" 2) Visualizar Itens do Pedido");
                Console.WriteLine(" 3) Remover Itens do Pedido");
                Console.WriteLine(" 4) Finalizar Pedido");
                Console.WriteLine("*************************************************");
                Console.Write("Digite a opcao: ");

                int opcaoLida;
                if (int.TryParse(Console.ReadLine(), out opcaoLida))
                {
                    opcao = opcaoLida;
                }
                else
                {
                    opcao = 0;
                }

                if (opcao == 1)
                {
                    Console.Clear();
                    Console.WriteLine("********** CARDAPIO - pizzariaLucas **********");
                    for (int i = 0; i < cardapio.Count; i++)
                    {
                        Console.WriteLine($" [{i + 1}] {cardapio[i].ExibirDetalhes()}");
                    }
                    Console.WriteLine(" [0] Voltar ao menu");

                    Console.Write("
Numero do item: ");
                    int escolha;
                    if (int.TryParse(Console.ReadLine(), out escolha) && escolha > 0 && escolha <= cardapio.Count)
                    {
                        Console.Write("Quantidade: ");
                        int qtd;
                        if (int.TryParse(Console.ReadLine(), out qtd) && qtd > 0)
                        {
                            Produto selecionado = cardapio[escolha - 1];
                            carrinho.Add(new ItemPedido(selecionado, qtd));
                            Console.WriteLine("
>> Adicionado ao pedido com sucesso!");
                        }
                        else
                        {
                            Console.WriteLine("
>> Quantidade invalida.");
                        }
                    }
                    else if (escolha != 0)
                    {
                        Console.WriteLine("
>> Item inexistente.");
                    }

                    Console.WriteLine("
Aperte ENTER para continuar...");
                    Console.ReadLine();
                }
                else if (opcao == 2)
                {
                    Console.Clear();
                    Console.WriteLine("********** ITENS NO PEDIDO **********");
                    if (carrinho.Count == 0)
                    {
                        Console.WriteLine("Nenhum item adicionado ate o momento.");
                    }
                    else
                    {
                        double total = 0;
                        for (int i = 0; i < carrinho.Count; i++)
                        {
                            double sub = carrinho[i].CalcularSubtotal();
                            total += sub;
                            Console.WriteLine($" [{i + 1}] {carrinho[i].Item.ExibirDetalhes()} | Quantidade: {carrinho[i].Quantidade} | Subtotal: R$ {sub:F2}");
                        }
                        Console.WriteLine("*************************************************");
                        Console.WriteLine($"TOTAL ATUAL DO PEDIDO: R$ {total:F2}");
                    }
                    Console.WriteLine("
Aperte ENTER para voltar...");
                    Console.ReadLine();
                }
                else if (opcao == 3)
                {
                    Console.Clear();
                    Console.WriteLine("********** REMOVER ITEM DO PEDIDO **********");
                    if (carrinho.Count == 0)
                    {
                        Console.WriteLine("Nao ha itens para remover.");
                    }
                    else
                    {
                        for (int i = 0; i < carrinho.Count; i++)
                        {
                            Console.WriteLine($" [{i + 1}] {carrinho[i].Item.Nome} (Qtd: {carrinho[i].Quantidade})");
                        }
                        Console.WriteLine(" [0] Cancelar");

                        Console.Write("
Qual numero deseja remover: ");
                        int remover;
                        if (int.TryParse(Console.ReadLine(), out remover) && remover > 0 && remover <= carrinho.Count)
                        {
                            carrinho.RemoveAt(remover - 1);
                            Console.WriteLine("
>> Item removido do pedido!");
                        }
                        else if (remover != 0)
                        {
                            Console.WriteLine("
>> Numero invalido.");
                        }
                    }
                    Console.WriteLine("
Aperte ENTER para voltar...");
                    Console.ReadLine();
                }
                else if (opcao == 4)
                {
                    Console.Clear();
                    Console.WriteLine("*************************************************");
                    Console.WriteLine("*        FECHAMENTO - pizzariaLucas             *");
                    Console.WriteLine("*************************************************");

                    if (carrinho.Count == 0)
                    {
                        Console.WriteLine("Pedido encerrado sem itens.");
                    }
                    else
                    {
                        double totalFinal = 0;
                        foreach (ItemPedido item in carrinho)
                        {
                            double sub = item.CalcularSubtotal();
                            totalFinal += sub;
                            Console.WriteLine($" * {item.Quantidade}x {item.Item.ExibirDetalhes()} -> R$ {sub:F2}");
                        }
                        Console.WriteLine("*************************************************");
                        Console.WriteLine($"TOTAL FINAL A PAGAR: R$ {totalFinal:F2}");
                        Console.WriteLine("*************************************************");
                        Console.WriteLine("Pedido registrado na pizzariaLucas. Bom apetite!");
                    }

                    Console.WriteLine("
Aperte ENTER para encerrar...");
                    Console.ReadLine();
                }
                else
                {
                    Console.WriteLine("
>> Opcao invalida! Aperte ENTER...");
                    Console.ReadLine();
                }
            }
        }
    }
}
