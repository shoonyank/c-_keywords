using System;

class Alarm
{
    public event Action Ring;
    
    public void Trigger()
    {
        Ring?.Invoke();
    }
}

class Program
{
    static void OnAlarm()
    {
        Console.WriteLine("Alarm Activated");
    }

    static void Main()
    {
        Alarm alarm = new Alarm();

        alarm.Ring += OnAlarm; // add

        alarm.Trigger();

        alarm.Ring -= OnAlarm; // remove
    }
}