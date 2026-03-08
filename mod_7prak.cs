using System;
using System.Collections.Generic;

// 1 задание
public interface ICommand
{
    void Execute();
    void Undo();
}



class Light
{
    public void On() { Console.WriteLine("Свет включен"); }
    public void Off() { Console.WriteLine("Свет выключен"); }
}

class TV
{
    public void On() { Console.WriteLine("Телевизор включен"); }
    public void Off() { Console.WriteLine("Телевизор выключен"); }
}

class AirConditioner
{
    public void On() { Console.WriteLine("Кондиционер включен"); }
    public void Off() { Console.WriteLine("Кондиционер выключен"); }
}



class LightOnCommand : ICommand
{
    Light light;

    public LightOnCommand(Light l)
    {
        light = l;
    }

    public void Execute()
    {
        light.On();
    }

    public void Undo()
    {
        light.Off();
    }
}

class LightOffCommand : ICommand
{
    Light light;

    public LightOffCommand(Light l)
    {
        light = l;
    }

    public void Execute()
    {
        light.Off();
    }

    public void Undo()
    {
        light.On();
    }
}



class TVOnCommand : ICommand
{
    TV tv;

    public TVOnCommand(TV t)
    {
        tv = t;
    }

    public void Execute()
    {
        tv.On();
    }

    public void Undo()
    {
        tv.Off();
    }
}

class TVOffCommand : ICommand
{
    TV tv;

    public TVOffCommand(TV t)
    {
        tv = t;
    }

    public void Execute()
    {
        tv.Off();
    }

    public void Undo()
    {
        tv.On();
    }
}



class ACOnCommand : ICommand
{
    AirConditioner ac;

    public ACOnCommand(AirConditioner a)
    {
        ac = a;
    }

    public void Execute()
    {
        ac.On();
    }

    public void Undo()
    {
        ac.Off();
    }
}

class ACOffCommand : ICommand
{
    AirConditioner ac;

    public ACOffCommand(AirConditioner a)
    {
        ac = a;
    }

    public void Execute()
    {
        ac.Off();
    }

    public void Undo()
    {
        ac.On();
    }
}



class MacroCommand : ICommand
{
    List<ICommand> commands;

    public MacroCommand(List<ICommand> cmds)
    {
        commands = cmds;
    }

    public void Execute()
    {
        foreach (var c in commands)
        {
            c.Execute();
        }
    }

    public void Undo()
    {
        foreach (var c in commands)
        {
            c.Undo();
        }
    }
}



class RemoteControl
{
    ICommand[] onCommands;
    ICommand[] offCommands;

    Stack<ICommand> undoStack = new Stack<ICommand>();
    Stack<ICommand> redoStack = new Stack<ICommand>();

    public RemoteControl(int slots)
    {
        onCommands = new ICommand[slots];
        offCommands = new ICommand[slots];
    }

    public void SetCommand(int slot, ICommand onCommand, ICommand offCommand)
    {
        onCommands[slot] = onCommand;
        offCommands[slot] = offCommand;
    }

    public void PressOn(int slot)
    {
        if (onCommands[slot] != null)
        {
            onCommands[slot].Execute();
            undoStack.Push(onCommands[slot]);
        }
        else
        {
            Console.WriteLine("Для этой кнопки команда не назначена");
        }
    }

    public void PressOff(int slot)
    {
        if (offCommands[slot] != null)
        {
            offCommands[slot].Execute();
            undoStack.Push(offCommands[slot]);
        }
        else
        {
            Console.WriteLine("Для этой кнопки команда не назначена");
        }
    }

    public void Undo()
    {
        if (undoStack.Count > 0)
        {
            ICommand cmd = undoStack.Pop();
            cmd.Undo();
            redoStack.Push(cmd);
        }
        else
        {
            Console.WriteLine("Нет команды для отмены");
        }
    }

    public void Redo()
    {
        if (redoStack.Count > 0)
        {
            ICommand cmd = redoStack.Pop();
            cmd.Execute();
            undoStack.Push(cmd);
        }
        else
        {
            Console.WriteLine("Нет команды для повтора");
        }
    }
}



class Program
{
    static void Main()
    {
        RemoteControl remote = new RemoteControl(3);

        Light light = new Light();
        TV tv = new TV();
        AirConditioner ac = new AirConditioner();

        ICommand lightOn = new LightOnCommand(light);
        ICommand lightOff = new LightOffCommand(light);

        ICommand tvOn = new TVOnCommand(tv);
        ICommand tvOff = new TVOffCommand(tv);

        ICommand acOn = new ACOnCommand(ac);
        ICommand acOff = new ACOffCommand(ac);

        remote.SetCommand(0, lightOn, lightOff);
        remote.SetCommand(1, tvOn, tvOff);
        remote.SetCommand(2, acOn, acOff);

        Console.WriteLine("Включаем устройства:");
        remote.PressOn(0);
        remote.PressOn(1);

        Console.WriteLine("Выключаем свет:");
        remote.PressOff(0);

        Console.WriteLine("Отмена команды:");
        remote.Undo();

        Console.WriteLine("Повтор команды:");
        remote.Redo();

        Console.WriteLine("Макрокоманда (включить всё):");

        List<ICommand> macroList = new List<ICommand>()
        {
            lightOn,
            tvOn,
            acOn
        };

        MacroCommand partyMode = new MacroCommand(macroList);
        partyMode.Execute();
    }


    //2 задание шаблонный метод 



    abstract class ReportGenerator
    {

        public void GenerateReport()
        {
            Log("Начало генерации отчета");

            CollectData();
            FormatData();
            CreateHeader();
            CreateBody();

            if (CustomerWantsSave())
            {
                SaveReport();
            }
            else
            {
                SendEmail();
            }

            Log("Отчет успешно создан\n");
        }

        protected void Log(string message)
        {
            Console.WriteLine("[LOG] " + message);
        }

        protected abstract void CollectData();
        protected abstract void FormatData();
        protected abstract void CreateHeader();
        protected abstract void CreateBody();
        protected abstract void SaveReport();


        protected virtual bool CustomerWantsSave()
        {
            Console.Write("Сохранить отчет? (y/n): ");
            string answer = Console.ReadLine();

            if (answer == null) return false;

            answer = answer.ToLower();

            if (answer == "y") return true;
            if (answer == "n") return false;

            Console.WriteLine("Некорректный ввод. По умолчанию отчет не будет сохранен.");
            return false;
        }

        protected virtual void SendEmail()
        {
            Console.WriteLine("Отчет отправлен по электронной почте.");
        }
    }


    class PdfReport : ReportGenerator
    {
        protected override void CollectData()
        {
            Console.WriteLine("Сбор данных для PDF отчета");
        }

        protected override void FormatData()
        {
            Console.WriteLine("Форматирование данных для PDF");
        }

        protected override void CreateHeader()
        {
            Console.WriteLine("Создание заголовка PDF отчета");
        }

        protected override void CreateBody()
        {
            Console.WriteLine("Создание содержимого PDF отчета");
        }

        protected override void SaveReport()
        {
            Console.WriteLine("PDF отчет сохранен в файл report.pdf");
        }
    }


    class ExcelReport : ReportGenerator
    {
        protected override void CollectData()
        {
            Console.WriteLine("Сбор данных для Excel отчета");
        }

        protected override void FormatData()
        {
            Console.WriteLine("Форматирование данных в таблицу Excel");
        }

        protected override void CreateHeader()
        {
            Console.WriteLine("Создание заголовка Excel файла");
        }

        protected override void CreateBody()
        {
            Console.WriteLine("Заполнение ячеек Excel");
        }

        protected override void SaveReport()
        {
            Console.WriteLine("Excel отчет сохранен в файл report.xlsx");
        }
    }


    class HtmlReport : ReportGenerator
    {
        protected override void CollectData()
        {
            Console.WriteLine("Сбор данных для HTML отчета");
        }

        protected override void FormatData()
        {
            Console.WriteLine("Форматирование данных в HTML");
        }

        protected override void CreateHeader()
        {
            Console.WriteLine("Создание HTML заголовка");
        }

        protected override void CreateBody()
        {
            Console.WriteLine("Создание HTML таблицы");
        }

        protected override void SaveReport()
        {
            Console.WriteLine("HTML отчет сохранен в файл report.html");
        }
    }


    class CsvReport : ReportGenerator
    {
        protected override void CollectData()
        {
            Console.WriteLine("Сбор данных для CSV отчета");
        }

        protected override void FormatData()
        {
            Console.WriteLine("Форматирование данных через запятую");
        }

        protected override void CreateHeader()
        {
            Console.WriteLine("Создание строки заголовков CSV");
        }

        protected override void CreateBody()
        {
            Console.WriteLine("Создание строк данных CSV");
        }

        protected override void SaveReport()
        {
            Console.WriteLine("CSV отчет сохранен в файл report.csv");
        }
    }


    class Program
    {
        static void Main()
        {
            Console.WriteLine("Генерация PDF отчета:");
            ReportGenerator pdf = new PdfReport();
            pdf.GenerateReport();

            Console.WriteLine("Генерация Excel отчета:");
            ReportGenerator excel = new ExcelReport();
            excel.GenerateReport();

            Console.WriteLine("Генерация HTML отчета:");
            ReportGenerator html = new HtmlReport();
            html.GenerateReport();

            Console.WriteLine("Генерация CSV отчета:");
            ReportGenerator csv = new CsvReport();
            csv.GenerateReport();
        }
    }


    //3 посредник 




    interface IMediator
    {
        void SendMessage(string message, IUser sender, string channel);
        void PrivateMessage(string message, IUser sender, string receiverName);
        void AddUser(IUser user, string channel);
        void RemoveUser(IUser user, string channel);
    }


    interface IUser
    {
        string Name { get; }
        void Receive(string message);
    }


    class User : IUser
    {
        public string Name { get; private set; }
        private IMediator mediator;

        public User(string name, IMediator mediator)
        {
            Name = name;
            this.mediator = mediator;
        }

        public void Send(string message, string channel)
        {
            mediator.SendMessage(message, this, channel);
        }

        public void SendPrivate(string message, string receiver)
        {
            mediator.PrivateMessage(message, this, receiver);
        }

        public void Receive(string message)
        {
            Console.WriteLine(Name + " получил сообщение: " + message);
        }
    }
    class ChannelMediator : IMediator
    {
        private Dictionary<string, List<IUser>> channels = new Dictionary<string, List<IUser>>();
        private Dictionary<string, IUser> allUsers = new Dictionary<string, IUser>();
        private HashSet<string> blockedUsers = new HashSet<string>();

        public void AddUser(IUser user, string channel)
        {
            if (!channels.ContainsKey(channel))
            {
                channels[channel] = new List<IUser>();
                Console.WriteLine("Канал " + channel + " создан.");
            }

            channels[channel].Add(user);
            allUsers[user.Name] = user;

            Notify(channel, user.Name + " вошел в канал.");
        }

        public void RemoveUser(IUser user, string channel)
        {
            if (channels.ContainsKey(channel) && channels[channel].Contains(user))
            {
                channels[channel].Remove(user);
                Notify(channel, user.Name + " покинул канал.");
            }
        }

        public void SendMessage(string message, IUser sender, string channel)
        {
            if (blockedUsers.Contains(sender.Name))
            {
                Console.WriteLine(sender.Name + " заблокирован и не может отправлять сообщения.");
                return;
            }

            if (!channels.ContainsKey(channel))
            {
                Console.WriteLine("Канал не существует.");
                return;
            }

            if (!channels[channel].Contains(sender))
            {
                Console.WriteLine("Пользователь не состоит в этом канале.");
                return;
            }

            foreach (var user in channels[channel])
            {
                if (user != sender)
                {
                    user.Receive("[" + channel + "] " + sender.Name + ": " + message);
                }
            }
        }

        public void PrivateMessage(string message, IUser sender, string receiverName)
        {
            if (!allUsers.ContainsKey(receiverName))
            {
                Console.WriteLine("Пользователь не найден.");
                return;
            }

            allUsers[receiverName].Receive("(приват) " + sender.Name + ": " + message);
        }

        public void BlockUser(string name)
        {
            blockedUsers.Add(name);
            Console.WriteLine("Пользователь " + name + " заблокирован администратором.");
        }

        private void Notify(string channel, string message)
        {
            foreach (var user in channels[channel])
            {
                user.Receive("[Система] " + message);
            }
        }
    }


    class Program
    {
        static void Main()
        {
            ChannelMediator mediator = new ChannelMediator();

            User user1 = new User("Фатима", mediator);
            User user2 = new User("Руслан", mediator);
            User user3 = new User("Мадина", mediator);

            mediator.AddUser(user1, "General");
            mediator.AddUser(user2, "General");

            mediator.AddUser(user3, "Games");

            user1.Send("Привет всем!", "General");
            user2.Send("Привет Фатима!", "General");

            user3.Send("Кто играет?", "Games");

            user1.SendPrivate("Привет лично", "Руслан");

            mediator.BlockUser("Руслан");

            user2.Send("Я еще здесь!", "General");

            mediator.RemoveUser(user1, "General");
        }
    }
}