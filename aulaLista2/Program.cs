List<Produto> produtos = new List<Produto>();

int id = 0;
bool loop = true;
while (loop)
{
    string opcao = "";
    do
    {
        Console.Write("O que quer fazer ((C)adastrar produto | (L)ista de produtos | (B)uscar produto | (E)ditar produto | (R)emover produto | (V)alor do estoque | (S)air): ");
        opcao = Console.ReadLine().ToUpper();
    }while(!(opcao == "C" || opcao == "L" || opcao == "B" || opcao == "E" || opcao == "R" || opcao == "V" || opcao == "S"));

    switch (opcao)
    {
        case "C":
            CadastrarProduto();
            break;
        case "L":
            ListaProdutos();
            break;
        case "B":
            Busca();
            break;
        case "E":
            Editar();
            break;
        case "R":
            Remover();
            break;
        case "V":
            ValorEstoque();
            break;
         case "S":
            loop = false;
            break;

    }

    void CadastrarProduto()
    {
        string nome = "";
        do
        {
            Console.Write("Qual o nome do produto: ");
            nome = Console.ReadLine().ToUpper();
        }while(string.IsNullOrEmpty(nome));

        string precoS = "";
        decimal preco;
        do
        {
            Console.Write("Qual o preço do produto: R$ ");
            precoS = Console.ReadLine();
        }while(!decimal.TryParse(precoS, out preco));

        string quantidadeS = "";
        int quantidade;
        do
        {
            Console.Write($"Qual a quantidade de {nome} no estoque: ");
            quantidadeS = Console.ReadLine();
        } while (!int.TryParse(quantidadeS, out quantidade));

        id++;
        produtos.Add(new Produto(id, nome, preco, quantidade));
    }

    void ListaProdutos()
    {
        foreach(var produto in produtos)
        {
            Console.WriteLine($"Id: {produto.ID} | Nome: {produto.Nome} | Preço: {produto.Preco:C} | Quantidade: {produto.Quantidade}");
        }

        if(produtos.Count == 0)
        {
            Console.WriteLine("Nenhum produto cadastrado!");
        }
    }

    void Busca()
    {
        string busca = "";
        do
        {
            Console.Write("Qual o nome do produto a ser pesquisado: ");
            busca = Console.ReadLine().ToUpper();
        } while (string.IsNullOrEmpty(busca));

        List<Produto> resultados = produtos.FindAll(produtos => produtos.Nome.StartsWith(busca));

        if(resultados.Count == 0)
        {
            Console.WriteLine("Produto não encontrado!");
        }
        else
        {
            foreach (var resultado in resultados)
            {
                Console.WriteLine($"Id: {resultado.ID} | Nome: {resultado.Nome} | Preço: {resultado.Preco:C} | Quantidade: {resultado.Quantidade}");
            }
        }
    }

    void Editar()
    {
        string idS;
        int idB;
        do
        {
            Console.Write("Qual o ID do produto a ser EDITADO: ");
            idS = Console.ReadLine();
        } while (!int.TryParse(idS, out idB));

        Produto resultadoE = produtos.Find(produtos => produtos.ID == idB);

        if (resultadoE == null)
        {
            Console.WriteLine("ID não encontrado!");
        }
        else
        {
            Console.WriteLine($"ID: {resultadoE.ID} | Nome: {resultadoE.Nome} | Preço: {resultadoE.Preco:C} | Quantidade: {resultadoE.Quantidade}");

            string opcaoE;
            do
            {
                Console.Write("Digite o que quer editar ((N)ome | (P)reço | (Q)uantidade): ");
                opcaoE = Console.ReadLine().ToUpper();
            } while (string.IsNullOrEmpty(opcaoE));

            switch (opcaoE)
            {
                case "N":
                    do
                    {
                        Console.Write("Qual o novo nome: ");
                        resultadoE.Nome = Console.ReadLine().ToUpper();
                    } while (string.IsNullOrEmpty(resultadoE.Nome));

                    Console.WriteLine("Nome alterado!");
                    break;

                case "P":
                    string precoSE;
                    decimal precoE;
                    do
                    {
                        Console.Write("Qual o novo preço: R$ ");
                        precoSE = Console.ReadLine();
                    } while (!decimal.TryParse(precoSE, out precoE));

                    resultadoE.Preco = precoE;

                    Console.WriteLine("Preço alterado!");
                    break;

                case "Q":
                    string quantidadeSE;
                    int quantidadeE;
                    do
                    {
                        Console.Write("Qual a nova quantidade: ");
                        quantidadeSE = Console.ReadLine();
                    } while (!int.TryParse(quantidadeSE, out quantidadeE));

                    resultadoE.Quantidade = quantidadeE;

                    Console.WriteLine("Quantidade alterada!");
                    break;
            }

            Console.WriteLine($"ID: {resultadoE.ID} | Nome: {resultadoE.Nome} | Preço: {resultadoE.Preco:C} | Quantidade: {resultadoE.Quantidade}");
        }
    }

    void Remover()
    {
        string idSR;
        int idR;
        do
        {
            Console.Write("Qual o ID do produto a ser REMOVIDO: ");
            idSR = Console.ReadLine();
        } while (!int.TryParse(idSR, out idR));

        Produto resultadoR = produtos.Find(produtos => produtos.ID == idR);

        if(resultadoR == null)
        {
            Console.WriteLine("ID não encontrado!");
        }
        else
        {
            Console.WriteLine($"ID: {resultadoR.ID} | Nome: {resultadoR.Nome} | Preço: {resultadoR.Preco:C} | Quantidade: {resultadoR.Quantidade}");

            string veriRP;
            do
            {
                Console.Write("Deseja mesmo remover esse produto ((S)im | (N)ão): ");
                veriRP = Console.ReadLine().ToUpper();
            } while (!(veriRP == "S" || veriRP == "N"));

            if(veriRP == "S")
            {
                produtos.Remove(resultadoR);
                Console.WriteLine("Produto removido!");
            }
            else
            {
                Console.WriteLine("Produto não removido!");
            }
        }
    }

    void ValorEstoque()
    {
        decimal valorestoque = 0;
        foreach(var produto in produtos)
        {
            valorestoque = valorestoque + (produto.Preco * produto.Quantidade);
        }

        Console.WriteLine($"Valor atual do estoque: {valorestoque:C}");
    }
}

public class Produto
{
    public int ID { get; set; }
    public string Nome { get; set; }
    public decimal Preco { get; set; }
    public int Quantidade { get; set; }

    public Produto(int id, string nome, decimal preco, int quantidade)
    {
        ID = id;
        Nome = nome;
        Preco = preco;
        Quantidade = quantidade;
    }
}