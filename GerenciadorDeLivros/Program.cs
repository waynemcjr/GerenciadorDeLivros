using System.Net.WebSockets;
using GerenciadorDeLivros;

string filePath = "livros.txt";
string directoryPath = "C:\\Biblioteca\\";
var fullPath = Path.Combine(directoryPath, filePath);
int opcao;
List<Livro> livros = new List<Livro>();

try
{
    if (!Directory.Exists(directoryPath))
    {
        Directory.CreateDirectory(directoryPath);
    }
}
catch (Exception e)
{
    Console.WriteLine(e.Message);
}

try
{
    if (!File.Exists(fullPath))
    {
        File.Create(fullPath).Close();
    }
}
catch (Exception e)
{
    Console.WriteLine(e.Message);
}

FileInfo info = new FileInfo(fullPath);

if (info.Length == 0)
{
    Console.WriteLine("Prateleiras de livros vazia!\n");
}
else
{
    Console.WriteLine("Livros já cadastrados: ");

    StreamReader reader = new StreamReader(fullPath);
    using (reader)
    {
        string content = reader.ReadToEnd();
        Console.Write(content);
        reader.Close();
    }

    StreamReader reader2 = new StreamReader(fullPath);
    string linha;
    while ((linha = reader2.ReadLine()) != null)
    {
        var dados = linha.Split(',');
        Livro livro = new Livro();

        string titulo = dados[0];
        string autor = dados[1];
        string categoria = dados[2];

        livro.setTitulo(titulo);
        livro.setAutor(autor);
        livro.setCategoria(categoria);

        livros.Add(livro);
    }
    reader2.Close();
}


do
{
    Console.WriteLine("1 - Adicionar livro");
    Console.WriteLine("2 - Listar livro");
    Console.WriteLine("3 - Remover livro");
    Console.WriteLine("4 - Editar livro");
    Console.WriteLine("5 - Sair");
    opcao = Convert.ToInt32(Console.ReadLine());

    switch (opcao)
    {
        case 1:
            Livro livro = new Livro();

            Console.WriteLine("Informe o nome do livro: ");
            livro.setTitulo(Console.ReadLine()!);
            Console.WriteLine("Informe o autor do livro: ");
            livro.setAutor(Console.ReadLine()!);
            Console.WriteLine("Informe a categoria do livro: ");
            livro.setCategoria(Console.ReadLine()!);

            livros.Add(livro);
            break;
        case 2:
            if (livros.Count == 0)
            {
                Console.WriteLine("Nenhum livro cadastrado!");
            }
            else
            {
                foreach (Livro lv in livros)
                {
                    Console.Write("-----------------------------------------\n");
                    Console.WriteLine($"Titulo: {lv.getTitulo()}, Autor: {lv.getAutor()}, Categoria: {lv.getCategoria()}");
                    Console.Write("-----------------------------------------\n");
                }
            }
            break;
        case 3:
            if (livros.Count == 0)
            {
                Console.WriteLine("Nenhum livro para remover!");
            }
            else
            {
                Console.WriteLine("Digite o título do livro para remover do estoque: ");
                string tituloRemover = Console.ReadLine()!;

                var livroRemover = livros.Find(l => l.getTitulo() == tituloRemover);
                if (livroRemover != null)
                {
                    livros.Remove(livroRemover);
                    Console.WriteLine("Livro removido com sucesso!");
                }
                else
                {
                    Console.WriteLine("Livro não encontrado.");
                }
            }
            break;
        case 4:
            if (livros.Count == 0)
            {
                Console.WriteLine("Nenhum livro para editar!");
            }
            else
            {
                Console.WriteLine("Digite o título do livro para alterar o nome: ");
                string tituloAlterar = Console.ReadLine()!;

                var livroAlterar = livros.Find(l => l.getTitulo() == tituloAlterar);
                if (livroAlterar != null)
                {
                    Console.Write("Digite o novo título: ");
                    string novoTitulo = Console.ReadLine()!;

                    livroAlterar.setTitulo(novoTitulo);
                    Console.WriteLine("Título alterado com sucesso!\n");
                }
                else
                {
                    Console.WriteLine("Livro não encontrado!\n");
                }
            }
            break;
        case 5:
            Console.WriteLine("Salvando e saindo...");
            break;
        default:
            Console.WriteLine("Escolha uma opção entre 1 e 5");
            break;
    }
} while (opcao != 5);

StreamWriter writer = new StreamWriter(fullPath);
foreach (Livro l in livros)
{
    writer.WriteLine($"{l.getTitulo()},{l.getAutor()},{l.getCategoria()}");
}
writer.Close();