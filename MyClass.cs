namespace task_28._10;

public abstract class Device
{
    public string Brand { get; set; }
    public string Model { get; set; }

    public void DisplayInfo() 
    {
        Console.WriteLine($"Brand: {Brand}\nModel: {Model}");
    }

    public abstract void StartDevice();
}

public class SmartPhone: Device 
{
    public override void StartDevice()
    {

        Console.WriteLine("SmartPhone device: started");
    }

    public void ConnectToWiFi() 
    {
        Console.WriteLine($"Smartphone {Brand +" "+ Model} is connected to WiFi");
    }
    public void DisconnectWiFI() 
    { 
        Console.WriteLine($"Smartphone {Brand + " " + Model} is disconnected from WiFi");
    }
} 
public class SmartWatch: Device 
{
    public override void StartDevice()
    {
        Console.WriteLine("SmartWatch device: started");
    }

    public void ConnectToWiFi() 
    { 
        Console.WriteLine($"SmartWatch {Brand + " " + Model} is connected to WiFi");
    }

    public void DisconnectWiFI() 
    { 
        Console.WriteLine($"SmartWatch {Brand + " " + Model} is disconnected from WiFi");
    
    }
}