
using System;
using System.Collections.Generic;

public abstract class Employee
{
    public string Name { get; set; }
    public int EmployeeId { get; set; }
    public string Position { get; set; }

    public Employee(string name, int employeeId, string position)
    {
        Name = name;
        EmployeeId = employeeId;
        Position = position;
    }

    public abstract decimal CalculateSalary();

    public override string ToString()
    {
        return $"{Name} (ID: {EmployeeId}), должность: {Position}";
    }
}

public class Worker : Employee
{
    public decimal HourlyRate { get; set; }
    public int HoursWorked { get; set; }

    public Worker(string name, int employeeId, string position, decimal hourlyRate, int hoursWorked)
        : base(name, employeeId, position)
    {
        HourlyRate = hourlyRate;
        HoursWorked = hoursWorked;
    }

    public override decimal CalculateSalary()
    {
        return HourlyRate * HoursWorked;
    }
}

public class Manager : Employee
{
    public decimal FixedSalary { get; set; }
    public decimal Bonus { get; set; }

    public Manager(string name, int employeeId, string position, decimal fixedSalary, decimal bonus)
        : base(name, employeeId, position)
    {
        FixedSalary = fixedSalary;
        Bonus = bonus;
    }

    public override decimal CalculateSalary()
    {
        return FixedSalary + Bonus;
    }
}

public class EmployeeSystem
{
    private List<Employee> employees = new List<Employee>();

    public void AddEmployee(Employee employee)
    {
        employees.Add(employee);
        Console.WriteLine($"Добавлен сотрудник: {employee}");
    }

    public void ShowSalaries()
    {
        Console.WriteLine("\nЗарплаты сотрудников:");
        foreach (var emp in employees)
        {
            Console.WriteLine($"{emp}: зарплата = {emp.CalculateSalary()}");
        }
    }
}

class Program
{
    static void Main()
    {
        EmployeeSystem system = new EmployeeSystem();

        Worker worker1 = new Worker("Моисеев Руслан", 1, "Рабочий", 500, 160);
        Worker worker2 = new Worker("Чернов Ален", 2, "Рабочий", 450, 150);
        Worker worker3 = new Worker("Адилмагамбетов Аскар", 3, "Рабочий", 400, 170);

        Manager manager1 = new Manager("Абубакаров Тимур", 4, "Менеджер", 50000, 10000);
        Manager manager2 = new Manager("Пузанов Роман", 5, "Менеджер", 60000, 15000);
        Manager manager3 = new Manager("Атай Тимур", 6, "Менеджер", 55000, 12000);

        system.AddEmployee(worker1);
        system.AddEmployee(worker2);
        system.AddEmployee(worker3);
        system.AddEmployee(manager1);
        system.AddEmployee(manager2);
        system.AddEmployee(manager3);

        system.ShowSalaries();
    }
}

