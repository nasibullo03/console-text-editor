using System;

namespace Console_Text_Editor
{
    class Program
    {
        static void Main(string[] args)
        {
            Menu.CurrentOperation = Menu.Operation.MainMenu;
            Menu.ShowCurrentMenu();

            if (!Console.IsInputRedirected)
            {
                Menu.PerformKey(Menu.CurrentOperation, Menu.GetKey());
            }
        }
    }
}
