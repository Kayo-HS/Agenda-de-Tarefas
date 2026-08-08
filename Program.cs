using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace AgendaDeTarefas
{
    class Program
    {
        static void Main(string[] args)
        {
            List<Tarefa> tarefas = new List<Tarefa>();
            int proximoId = 1;

            while (true)
            {
                Console.WriteLine("Agenda de Tarefas");
                Console.WriteLine("1. Adicionar Tarefa");
                Console.WriteLine("2. Listar Tarefas");
                Console.WriteLine("3. Concluir Tarefa");
                Console.WriteLine("4. Sair");
                Console.Write("Escolha uma opção: ");
                string opcao = Console.ReadLine();

                switch (opcao)
                {
                    case "1":
                        Console.Write("Digite o título da tarefa: ");
                        string titulo = Console.ReadLine();
                        Tarefa novaTarefa = new Tarefa(proximoId++, titulo);
                        tarefas.Add(novaTarefa);
                        Console.WriteLine("Tarefa adicionada com sucesso!");
                        break;

                    case "2":
                        if (tarefas.Count == 0)
                        {
                            Console.WriteLine("Nenhuma tarefa cadastrada.");
                        }
                        else
                        {
                            foreach (var tarefa in tarefas)
                            {
                                Console.WriteLine(tarefa);
                            }
                        }
                        break;

                    case "3":
                        Console.Write("Digite o ID da tarefa a ser concluída: ");
                        if (int.TryParse(Console.ReadLine(), out int idConcluir))
                        {
                            var tarefaParaConcluir = tarefas.FirstOrDefault(t => t.Id == idConcluir);
                            if (tarefaParaConcluir != null)
                            {
                                tarefaParaConcluir.Concluida = true;
                                Console.WriteLine("Tarefa concluída com sucesso!");
                            }
                            else
                            {
                                Console.WriteLine("Tarefa não encontrada.");
                            }
                        }
                        else
                        {
                            Console.WriteLine("ID inválido.");
                        }
                        break;

                    case "4":
                        return;

                    default:
                        Console.WriteLine("Opção inválida. Tente novamente.");
                        break;
                }

                Console.WriteLine();
            }
        }
    }
}
