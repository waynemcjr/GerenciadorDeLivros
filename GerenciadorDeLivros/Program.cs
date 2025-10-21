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

    string[] linhas = File.ReadAllLines(fullPath);

    Livro livro;

    for (int i = 1; i < linhas.Length; i++)
    {
        livro = new Livro();
        string titulo = linhas[i];
        string autor = linhas[++i];
        string categoria = linhas[++i];

        livro.setTitulo(titulo);
        livro.setAutor(autor);
        livro.setCategoria(categoria);

        livros.Add(livro);
        i = i + 3;
    }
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
                foreach (Livro l in livros)
                {
                    Console.Write("-----------------------------------------\n");
                    l.ExibirInfo();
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

            }
                break;
        case 4:
            if (livros.Count == 0)
            {
                Console.WriteLine("Nenhum livro para editar!");
            }
            else
            {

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

StreamWriter writer = new StreamWriter(fullPath, append: true);
foreach (Livro l in livros)
{
    writer.WriteLine("-----------------------------------------");
    writer.WriteLine(l.getTitulo());
    writer.WriteLine(l.getAutor());
    writer.WriteLine(l.getCategoria());
    writer.WriteLine("-----------------------------------------\n");
}
writer.Close();