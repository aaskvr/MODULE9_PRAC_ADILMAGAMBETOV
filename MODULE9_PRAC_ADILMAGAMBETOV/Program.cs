using System;
using System.Collections.Generic;

public class RoomBookingSystem
{
    public void BookRoom(string guest)
    {
        Console.WriteLine($"Номер для {guest} успешно забронирован.");
    }
    public void CancelBooking(string guest)
    {
        Console.WriteLine($"Бронирование номера для {guest} отменено.");
    }
}

public class RestaurantSystem
{
    public void ReserveTable(string guest)
    {
        Console.WriteLine($"Стол для {guest} в ресторане зарезервирован.");
    }
    public void OrderFood(string guest)
    {
        Console.WriteLine($"{guest} заказал(а) еду в номер.");
    }
}

public class EventManagementSystem
{
    public void BookEventHall(string name)
    {
        Console.WriteLine($"Конференц-зал для {name} забронирован.");
    }
    public void OrderEquipment(string name)
    {
        Console.WriteLine($"Оборудование для {name} заказано.");
    }
}

public class CleaningService
{
    public void ScheduleCleaning(string room)
    {
        Console.WriteLine($"Уборка комнаты {room} запланирована.");
    }
    public void CleanNow(string room)
    {
        Console.WriteLine($"Комната {room} убрана.");
    }
}

public class TaxiService
{
    public void OrderTaxi(string guest)
    {
        Console.WriteLine($"Такси для {guest} вызвано.");
    }
}

public class HotelFacade
{
    private RoomBookingSystem roomSystem;
    private RestaurantSystem restaurant;
    private EventManagementSystem eventSystem;
    private CleaningService cleaning;
    private TaxiService taxi;

    public HotelFacade(RoomBookingSystem r, RestaurantSystem rest, EventManagementSystem e, CleaningService c, TaxiService t)
    {
        roomSystem = r;
        restaurant = rest;
        eventSystem = e;
        cleaning = c;
        taxi = t;
    }

    public void BookRoomWithServices(string guest)
    {
        Console.WriteLine($"\n Бронирование номера для {guest} с услугами ");
        roomSystem.BookRoom(guest);
        restaurant.OrderFood(guest);
        cleaning.ScheduleCleaning($"Номер {guest}");
        Console.WriteLine("Все услуги активированы.");
    }

    public void OrganizeEvent(string name)
    {
        Console.WriteLine($"\n Организация мероприятия: {name} ");
        eventSystem.BookEventHall(name);
        eventSystem.OrderEquipment(name);
        roomSystem.BookRoom("Гости мероприятия");
        Console.WriteLine("Мероприятие подготовлено.");
    }

    public void ReserveRestaurantTableWithTaxi(string guest)
    {
        Console.WriteLine($"\n Бронирование стола с такси для {guest} ");
        restaurant.ReserveTable(guest);
        taxi.OrderTaxi(guest);
    }

    public void CancelRoom(string guest)
    {
        Console.WriteLine($"\n Отмена бронирования ");
        roomSystem.CancelBooking(guest);
    }

    public void RequestCleaning(string room)
    {
        Console.WriteLine($"\n Запрос на уборку ");
        cleaning.CleanNow(room);
    }
}

public abstract class OrganizationComponent
{
    protected string name;
    public OrganizationComponent(string n) { name = n; }
    public abstract void Display(int depth);
    public virtual double GetBudget() { return 0; }
    public virtual int GetEmployeeCount() { return 0; }
    public virtual void Add(OrganizationComponent c) { }
    public virtual void Remove(OrganizationComponent c) { }
    public virtual OrganizationComponent Find(string name) { return null; }
}

public class Employee : OrganizationComponent
{
    public string Position { get; set; }
    public double Salary { get; set; }

    public Employee(string name, string position, double salary) : base(name)
    {
        Position = position;
        Salary = salary;
    }

    public override void Display(int depth)
    {
        Console.WriteLine(new string('-', depth) + $" {Position}: {name} (${Salary})");
    }

    public override double GetBudget() => Salary;
    public override int GetEmployeeCount() => 1;
    public override OrganizationComponent Find(string n) => n == name ? this : null;
}

public class Contractor : OrganizationComponent
{
    public double Pay { get; set; }

    public Contractor(string name, double pay) : base(name)
    {
        Pay = pay;
    }

    public override void Display(int depth)
    {
        Console.WriteLine(new string('-', depth) + $" Контрактор: {name} (фикс ${Pay})");
    }

    public override int GetEmployeeCount() => 1;
}

public class Department : OrganizationComponent
{
    private List<OrganizationComponent> children = new List<OrganizationComponent>();

    public Department(string name) : base(name) { }

    public override void Add(OrganizationComponent c) => children.Add(c);
    public override void Remove(OrganizationComponent c) => children.Remove(c);

    public override void Display(int depth)
    {
        Console.WriteLine(new string('-', depth) + $" Отдел: {name}");
        foreach (var child in children)
            child.Display(depth + 2);
    }

    public override double GetBudget()
    {
        double total = 0;
        foreach (var child in children)
            total += child.GetBudget();
        return total;
    }

    public override int GetEmployeeCount()
    {
        int total = 0;
        foreach (var child in children)
            total += child.GetEmployeeCount();
        return total;
    }

    public override OrganizationComponent Find(string n)
    {
        if (name == n) return this;
        foreach (var child in children)
        {
            var res = child.Find(n);
            if (res != null) return res;
        }
        return null;
    }
}

class Program
{
    static void Main(string[] args)
    {
        var room = new RoomBookingSystem();
        var rest = new RestaurantSystem();
        var events = new EventManagementSystem();
        var clean = new CleaningService();
        var taxi = new TaxiService();

        var hotel = new HotelFacade(room, rest, events, clean, taxi);

        hotel.BookRoomWithServices("Моисеев Руслан");
        hotel.OrganizeEvent("Бизнес-форум");
        hotel.ReserveRestaurantTableWithTaxi("Чернов Ален");
        hotel.RequestCleaning("Номер 101");
        hotel.CancelRoom("Моисеев Руслан");

        Console.WriteLine("\n Корпоративная структура ");
        Department company = new Department("Главный офис");

        Department hr = new Department("HR");
        Department it = new Department("IT");
        Department finance = new Department("Финансы");

        hr.Add(new Employee("Ален", "HR-менеджер", 1200));
        it.Add(new Employee("Руслан", "Программист", 2000));
        it.Add(new Contractor("Тимур", 900));
        finance.Add(new Employee("Аскар", "Бухгалтер", 1500));

        company.Add(hr);
        company.Add(it);
        company.Add(finance);

        company.Display(1);
        Console.WriteLine($"\nОбщий бюджет компании: ${company.GetBudget()}");
        Console.WriteLine($"Всего сотрудников: {company.GetEmployeeCount()}");

        var found = company.Find("Алексей");
        if (found != null)
        {
            Console.WriteLine("\nНайден сотрудник:");
            found.Display(2);
        }
    }
}
