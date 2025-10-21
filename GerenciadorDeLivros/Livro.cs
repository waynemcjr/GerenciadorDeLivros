using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GerenciadorDeLivros
{
    public class Livro
    {
        private string titulo;
        private string autor;
        private string categoria;

        public void setTitulo(string titulo)
        {
            this.titulo = titulo;
        }
        public void setAutor(string autor)
        {
            this.autor = autor;
        }
        public void setCategoria(string categoria)
        {
            this.categoria = categoria;
        }
        public string getTitulo()
        {
            return this.titulo;
        }
        public string getAutor()
        {
            return this.autor;
        }
        public string getCategoria()
        {
            return this.categoria;
        }

        public void ExibirInfo()
        {
            Console.WriteLine($"Titulo: {this.titulo}");
            Console.WriteLine($"Autor: {this.autor}");
            Console.WriteLine($"Categoria: {this.categoria}");
        }
            
    }
}
