namespace task_28._10;

internal class Program
{
    static void Main(string[] args)
    {
        SmartPhone smartPhone = new SmartPhone();
        smartPhone.StartDevice();
        smartPhone.Brand = "IPHONE";
        smartPhone.Model = "17 PRO MAX";
        smartPhone.DisplayInfo();
        smartPhone.ConnectToWiFi();
        smartPhone.DisconnectWiFI();

        SmartWatch smartWatch = new SmartWatch();
        smartWatch.StartDevice();
        smartWatch.Brand = "SAMSUNG";
        smartWatch.Model = "GALAXY WATCH7";
        smartWatch.DisplayInfo();
        smartWatch.ConnectToWiFi();
        smartWatch.DisconnectWiFI();
    }
}
