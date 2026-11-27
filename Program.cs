using System;
using System.Collections.Generic;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;

List<Request> incoming =
[
    new("Оновити підпис у листі", 3, 1),
    new("Сервер не відповідає", 1, 2),
    new("Не друкує принтер", 2, 3),
    new("Не працює термінал оплати", 1, 4),
    new("Змінити шпалери", 3, 5)
];

Request late = new("Відвалився інтернет у відділі", 1, 6);

ProcessAll(incoming);
Console.WriteLine();
ProcessStable(incoming);
Console.WriteLine();
ProcessWithLate(incoming, late);

void ProcessAll(IEnumerable<Request> items)
{
    var queue = new PriorityQueue<Request, int>();
    foreach (var req in items)
        queue.Enqueue(req, req.Priority);

    int step = 1;
    while (queue.TryDequeue(out var req, out _))
    {
        Console.WriteLine($"{step}. {req.Name} | priority={req.Priority}, seq={req.Seq}");
        step++;
    }
}

void ProcessStable(IEnumerable<Request> items)
{
    var queue = new PriorityQueue<Request, (int Priority, int Seq)>();
    foreach (var req in items)
        queue.Enqueue(req, (req.Priority, req.Seq));

    int step = 1;
    while (queue.TryDequeue(out var req, out _))
    {
        Console.WriteLine($"{step}. {req.Name} | priority={req.Priority}, seq={req.Seq}");
        step++;
    }
}

void ProcessWithLate(IEnumerable<Request> items, Request lateRequest)
{
    var queue = new PriorityQueue<Request, (int Priority, int Seq)>();
    foreach (var req in items)
        queue.Enqueue(req, (req.Priority, req.Seq));

    int step = 1;
    for (int i = 0; i < 2 && queue.TryDequeue(out var req, out _); i++)
    {
        Console.WriteLine($"{step}. {req.Name} | priority={req.Priority}, seq={req.Seq}");
        step++;
    }

    queue.Enqueue(lateRequest, (lateRequest.Priority, lateRequest.Seq));

    while (queue.TryDequeue(out var req, out _))
    {
        Console.WriteLine($"{step}. {req.Name} | priority={req.Priority}, seq={req.Seq}");
        step++;
    }
}

record Request(string Name, int Priority, int Seq);
