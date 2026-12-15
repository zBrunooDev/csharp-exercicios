using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Schema;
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
                new Activity
                {
                    Name = "Enviar folha de ponto",
                    Priority = Priority.High,
                    Status = StatusActivity.Pending,
                    DueDate = new DateTime(2026, 12, 10)
                },
                new Activity
                {
                    Name = "Conferir benefícios",
                    Priority = Priority.Medium,
                    Status = StatusActivity.InProgress,
                    DueDate = new DateTime(2026, 12, 15)
                },
                new Activity
                {
                    Name = "Subir nota fiscal",
                    Priority = Priority.High,
                    Status = StatusActivity.Pending,
                    DueDate = new DateTime(2026, 12, 08)
                },
                new Activity
                {
                    Name = "Atualizar relatório",
                    Priority = Priority.Low,
                    Status = StatusActivity.Completed,
                    DueDate = new DateTime(2026, 12, 05)
                },
                new Activity
                {
                    Name = "Responder solicitação",
                    Priority = Priority.High,
                    Status = StatusActivity.InProgress,
                    DueDate = new DateTime(2026, 12, 09)
                }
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

            Console.WriteLine("------------------------------------------------");

            var delayedActivities = activities
                .Where(a => a.DueDate < DateTime.Now && a.Status != StatusActivity.Completed)
                .OrderBy(a => a.DueDate);

            Console.WriteLine("Atividades atrasadas: ");

            foreach (var activity in delayedActivities)
            {
                Console.WriteLine($"{activity.Name} - {activity.DueDate}");
            }

            Console.WriteLine($"Total: {delayedActivities.Count()}");

            Console.WriteLine("------------------------------------------------");

            var firstDelayedActivities = activities
                .Where(a => a.DueDate < DateTime.Now && a.Status != StatusActivity.Completed)
                .OrderBy(a => a.DueDate).FirstOrDefault();

            if(firstDelayedActivities == null)
            {
                Console.WriteLine("Nenhuma atividade atrasada!");
            }
            else
            {
                Console.WriteLine("Próxima atividade que precisa de atenção:\r\n ");

                Console.WriteLine(firstDelayedActivities.Name);
                Console.WriteLine($"Vencimentos: {firstDelayedActivities.DueDate.ToString("dd/MM/yyyy")}");
            }

            Console.WriteLine("------------------------------------------------");

            var anyActivities = activities.Any(a =>
                    a.Priority == Priority.High &&
                    a.Status != StatusActivity.Completed);

            if (anyActivities)
            {
                Console.WriteLine("Existem atividades pendentes!");
            }
            else
            {
                Console.WriteLine("Nenhuma atividade urgente encontrada!");
            }

        }
    }
}
