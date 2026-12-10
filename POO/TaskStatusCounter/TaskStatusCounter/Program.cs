using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using TaskStatusCounter.Entities;

namespace TaskStatusCounter
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Activity> activities = new List<Activity>
            {
                new Activity() { Name = "Enviar folha de ponto", Status = Entities.Enums.StatusActivity.Completed},
                new Activity() { Name = "Conferir benefícios", Status = Entities.Enums.StatusActivity.InProgress},
                new Activity() { Name = "Subir nota fiscal", Status = Entities.Enums.StatusActivity.Pending},
                new Activity() { Name = "Atualizar relatório", Status = Entities.Enums.StatusActivity.Pending},
                new Activity() { Name = "Responder solicitação", Status = Entities.Enums.StatusActivity.Completed}

            };

            var pending = activities.Where(a => a.Status == Entities.Enums.StatusActivity.Pending);
            var inProgress = activities.Where(a => a.Status == Entities.Enums.StatusActivity.InProgress);
            var Completed = activities.Where(a => a.Status == Entities.Enums.StatusActivity.Completed);

            Console.WriteLine("Pending: " + pending.Count());
            Console.WriteLine("In Progress: " + inProgress.Count());
            Console.WriteLine("Completed: " + Completed.Count());
        }
    }
}
