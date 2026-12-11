using System;
using System.Collections.Generic;
using System.Linq;
using TaskStatusCounter.Entities;
using TaskStatusCounter.Entities.Enums;

namespace TaskStatusCounter
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Activity> activities = new List<Activity>
            {
                new Activity() { Name = "Enviar folha de ponto", Status = Entities.Enums.StatusActivity.Completed, Priority = Priority.High},
                new Activity() { Name = "Conferir benefícios", Status = Entities.Enums.StatusActivity.InProgress, Priority = Priority.Medium},
                new Activity() { Name = "Subir nota fiscal", Status = Entities.Enums.StatusActivity.Pending, Priority = Priority.High},
                new Activity() { Name = "Atualizar relatório", Status = Entities.Enums.StatusActivity.Pending, Priority = Priority.Low},
                new Activity() { Name = "Responder solicitação", Status = Entities.Enums.StatusActivity.Completed, Priority = Priority.High}

            };

            var pending = activities.Where(a => a.Status == Entities.Enums.StatusActivity.Pending);
            var inProgress = activities.Where(a => a.Status == Entities.Enums.StatusActivity.InProgress);
            var Completed = activities.Where(a => a.Status == Entities.Enums.StatusActivity.Completed);

            Console.WriteLine("Pending: " + pending.Count());
            Console.WriteLine("In Progress: " + inProgress.Count());
            Console.WriteLine("Completed: " + Completed.Count());

            Console.WriteLine("------------------------------------------------");

            Console.WriteLine("Priorities: ");

            Console.WriteLine("------------------------------------------------");

            var priorities = activities.Where(a => a.Priority == Priority.High);
            int prioritiesCount = priorities.Count();

            foreach(var activity in priorities)
            {
                Console.WriteLine(activity.Name);
            }

            Console.WriteLine("Total: " + prioritiesCount);
        }
    }
}
