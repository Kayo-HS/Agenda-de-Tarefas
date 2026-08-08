using System;

namespace AgendaDeTarefas
{
    public class Tarefa
    {
        public  int Id { get; set; }
        public string Titulo { get; set; }
        public bool Concluida { get; set; }
        public DateTime DataCriacao { get; set; }

        public Tarefa(int id, string titulo)
        {
            Id = id;
            Titulo = titulo;
            Concluida = false;
            DataCriacao = DateTime.Now;
        }

        public override string ToString()
        {
            string status = Concluida ? "[x]" : "[ ]";
            return $"{status} #{Id} - {Titulo} (Criada em: {DataCriacao:dd/MM/yyyy HH:mm})";
        }


    }
}