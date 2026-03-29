using System;

class PrivateExample
{
    private string message = "Hello from private member!";

    private void DisplayMessage()
    {
        Console.WriteLine(message);
    }

    public void Show()
    {
        DisplayMessage(); // Private method accessible inside class
    }
}

class Program
{
    static void Main()
    {
        PrivateExample obj = new PrivateExample();
        obj.Show(); // Works
        // obj.DisplayMessage(); // Error: not accessible
        // Console.WriteLine(obj.message); // Error: not accessible
    }
}