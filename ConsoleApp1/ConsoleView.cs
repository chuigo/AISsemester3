using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using Shared;
using static System.Net.Mime.MediaTypeNames;

namespace ConsoleApp1
{
    /// <summary>
    /// Коносольный слой представления
    /// </summary>
    public class ConsoleView : IView, IAddView, IUpdateView
    {
        public event Action AddMinionRequested;
        public event Action StartGameClicked;
        public event Action DeleteMinionClicked;
        public event Action UpdateMinionClicked;
        public event Action<GroupingEventArgs> GroupingSelected;
        public event Action<MinionEventArgs> MinionSendClicked;
        public event Action<string> SearchTextChanged;
        public event Action GetMinions;
        public event Action<MinionEventArgs> InputChanged;
        public event Action<MinionEventArgs> SaveClicked;
        private string _gruText = "";
        /// <summary>
        /// отрисовывает главный экран
        /// </summary>
        public void RenderScreen()
        {
            string prehistory = "Грю устал считать своих приспешников, поэтому попросил вас составить учет всех миньонов";
            foreach (var c in prehistory)
            {
                Console.Write(c);
                Thread.Sleep(50);
            }
            Console.WriteLine("\nНажмите любую клавишу, чтобы начать...");
            Console.ReadKey();
            StartGameClicked?.Invoke();
            while (Console.KeyAvailable) Console.ReadKey(true);
            Console.Clear();

            while (true)
            {
                Console.WriteLine($"Грю: {_gruText}");
                Console.WriteLine("------------------------------------------");
                Console.WriteLine("1. Добавить миньона\n2. Удалить миньона\n" +
                    "3. Изменить миньона\n4. Вывести всех миньонов\n5. Сгруппировать по росту и отправить на задание\n" +
                    "6. Поиск миньонов по имени\n7. Выход");
                Console.WriteLine("------------------------------------------");
                Console.WriteLine("Выберите действие:");
                string choice = Console.ReadLine();
                switch (choice)
                {
                    case "1": Console.Clear(); AddMinionRequested?.Invoke(); break;
                    case "2": Console.Clear(); GetMinions?.Invoke(); DeleteMinionClicked?.Invoke(); break;
                    case "3": Console.Clear(); GetMinions?.Invoke(); UpdateMinionClicked?.Invoke(); break;
                    case "4": Console.Clear(); GetMinions?.Invoke(); break;
                    case "5": Console.Clear(); GroupMinionByHeight(); break;
                    case "6": Console.Clear(); RunSearch(); break;
                    case "7": Environment.Exit(0); return;
                    default: Console.WriteLine("Введен неверный символ, попробуйте еще раз:"); break;
                }
                Console.WriteLine("Для продолжения введите любую клавишу...");
                Console.ReadKey();
                Console.Clear();
            }
        }
        public int? RequestMinionId()
        {
            Console.WriteLine("Введите ID миньона:");
            var input = Console.ReadLine();
            if (int.TryParse(input, out int id) && id != -1) return id;
            return null;
        }
        public void RefreshView(string gruText, List<MinionDTO> minions)
        {
            _gruText = gruText;
            Console.Clear();
        }
        public void ShowMinions(List<MinionDTO> minions, bool canSend = false)
        {
            if (minions.Count == 0)
            {
                Console.WriteLine("Список миньонов пуст!");
                return;
            }
            foreach (var minion in minions)
            {
                Console.WriteLine($"{minion.ID} - {minion.Name}, рост: {minion.Height}, количество глаз: {(minion.HasTwoEyes ? 2 : 1)}");
            }
        }
        public void RunView()
        {
            Console.WriteLine("Введите имя миньона:");
            string name = Console.ReadLine();
            Console.WriteLine("Введите рост миньона:");
            int height = ConsoleInput.IntCheck();
            Console.WriteLine("Введите количество глаз миньона (1/2):");
            bool istwoeyes = ConsoleInput.IntCheck(1, 2) == 2;
            SaveClicked?.Invoke(new MinionEventArgs(name, height, istwoeyes));
        }
        public void SetMinion(MinionDTO minion)
        {
            Console.WriteLine($"Выбранный миньон: {minion.Name}, рост: {minion.Height}, два глаза?: {minion.HasTwoEyes}");
        }
        public void ShowError(string message)
        {
            Console.WriteLine($"Ошибка: {message}");
        }
        public void CloseView(string message)
        {
            Console.WriteLine(message);
        }
        /// <summary>
        /// Запрашивает категорию для группировки
        /// </summary>
        private void GroupMinionByHeight()
        {
            Console.WriteLine("Выберите группировку миньонов по росту:\n" +
                "1. Низкий\n2. Средний\n3. Высокий");
            int choice = ConsoleInput.IntCheck(1, 3);
            GroupingSelected?.Invoke(new GroupingEventArgs(choice));
        }
        public void RequestMinionToSend()
        {
            Console.Write("Введите ID миньона для отправки: ");
            int id = ConsoleInput.IntCheck();
            MinionSendClicked?.Invoke(new MinionEventArgs(id));
        }
        /// <summary>
        /// Считывает клавиши для поиска по имени
        /// </summary>
        private void RunSearch()
        {
            string name = "";
            SearchTextChanged?.Invoke(name);
            while (true)
            {
                var key = Console.ReadKey(intercept: true);

                if (key.Key == ConsoleKey.Escape)
                {
                    Console.Clear();
                    break;
                }

                bool textChanged = false;

                if (key.Key == ConsoleKey.Backspace)
                {
                    if (name.Length > 0)
                    {
                        name = name.Substring(0, name.Length - 1);
                        textChanged = true;
                    }
                }
                else if (!char.IsControl(key.KeyChar))
                {
                    name += key.KeyChar;
                    textChanged = true;
                }
                if (textChanged)
                {
                    SearchTextChanged?.Invoke(name);
                }
            }
        }
        public void RenderSearchResults(List<MinionDTO> minions, string searchText)
        {
            Console.Clear();
            Console.WriteLine("Введите имя миньона:");
            Console.WriteLine(searchText);
            Console.WriteLine();

            if (minions.Count == 0)
            {
                Console.WriteLine("Ничего не найдено");
            }
            else
            {
                int maxToShow = Math.Min(minions.Count, 10);
                for (int i = 0; i < maxToShow; i++)
                {
                    var minion = minions[i];
                    Console.WriteLine($"{minion.ID} - {minion.Name}, рост: {minion.Height}, количество глаз: {(minion.HasTwoEyes ? 2 : 1)}");
                }
                if (minions.Count > 10)
                {
                    Console.WriteLine($"... и еще {minions.Count - 10} миньонов");
                }
            }
            Console.WriteLine();
            Console.WriteLine("Нажмите Esc для выхода");
            Console.SetCursorPosition(searchText.Length, 1);
        }
        public void ShowPreview(BodyType bodyType, bool twoEyes)
        {
            Console.WriteLine($"{bodyType} миньон c 2 глазами: {twoEyes}");
        }
        public IUpdateView ShowUpdateView()
        {
            return this;
        }
        public IAddView ShowAddView()
        {
            return this;
        }
    }

}
