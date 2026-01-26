using System;

namespace task_manager
{
    class Program
    {
        static void Main(string[] args)
        {
            Services service = new Services();
            Ui menu = new Ui(service);
            menu.Start();
        }
    }
}