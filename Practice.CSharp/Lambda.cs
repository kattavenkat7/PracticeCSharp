using System;

namespace Practice.CSharp;

public class Lambda
{
    // Example of a lambda expression
    public void Example()
    {

        // Func<int, int, int> add = (a, b) => a + b;
        // Console.WriteLine(add(3, 4));

        Console.WriteLine(Add<int>(3, 4));
        Console.WriteLine(Add<decimal>(3.5m, 4.5m));
    }

    // public int Add(int a, int b) => a + b;
    // public decimal Add(decimal a, decimal b) => a + b;

    public T Add<T>(T a, T b) where T : struct => (dynamic)a + (dynamic)b;

}

//Apple, Google, Samsung
public interface IPhoneProcess
{
        void CreatePhone();
}

public class ApplePhone() : IPhoneProcess
{
        public void CreatePhone()
        {
                Console.WriteLine("Creating an Apple phone.");
        }
}

public class GooglePhone : IPhoneProcess
{
        public void CreatePhone()
        {
                Console.WriteLine("Creating a Google phone.");
        }
}

public class Galaxy : IPhoneProcess
{
        public void CreatePhone()
        {
                Console.WriteLine("Creating a Samsung phone.");
        }
}

//singleton class
public interface ILogger
{
    
}
public class Logger
{
    private static Logger _instance;
    private static readonly object _lock = new object();

    private Logger() { }

    public static Logger Instance
    {
        get
        {
            if (_instance == null)
            {
                lock (_lock)
                {
                    if (_instance == null)
                    {
                        _instance = new Logger();
                    }
                }
            }
            return _instance;
        }
    }

    public void Log(string message)
    {
        Console.WriteLine(message);
    }
}

public class PhoneFactory
{
        public IPhoneProcess GetPhone(string type)
        {
                return type.ToLower() switch
                {
                        "apple" => new ApplePhone(),
                        "google" => new GooglePhone(),
                        "samsung" => new Galaxy(),
                        _ => throw new ArgumentException("Invalid phone type")
                };
        }
}

public class PhoneClient
{
        public void CreatePhone(string type)
        {

                var factory = new PhoneFactory();
                var phone = factory.GetPhone(type);
                phone.CreatePhone();
        }
}

public interface IStep<T>
{
    T GetData();
    void SaveData(T data);
    List<string> ValidateData(T data);
}

interface IStepData
{
    
}
public class DemographicDto : IStepData
{
    public string Name { get; set; }
    public int Age { get; set; }
    public string Gender { get; set; }
}


public class Demoghraphic : IStep<DemographicDto>
{
    public DemographicDto GetData()
    {
        return new DemographicDto();
    }

    public void SaveData(DemographicDto data)
    {
    }

    public List<string> ValidateData(DemographicDto data)
    {
        return new List<string>();
    }
}

public class AddressDto:IStepData
{
    public string Street { get; set; }
    public string City { get; set; }
    public string State { get; set; }
    public string ZipCode { get; set; }
}

public class Address : IStep<AddressDto>
{
    public AddressDto GetData()
    {
        return new AddressDto();
    }

    public void SaveData(AddressDto data)
    {
    }

    public List<string> ValidateData(AddressDto data)
    {
        return new List<string>();
    }
}

public class StepFactory
{
    public static IStep<T> GetStep<T>(string type) where T : class, new()
    {
        return type.ToLower() switch
        {
            "demographic" => (IStep<T>)new Demoghraphic(),
            "address" => (IStep<T>)new Address(),
            _ => throw new ArgumentException("Invalid step type")
        };

    }
}

public class StepClient
{
    public void ExecuteStep<T>(string type) where T : class, new()
    {
        var factory = new StepFactory();
        var step = StepFactory.GetStep<T>(type);//2
        var data = step.GetData();//4
        var validationErrors = step.ValidateData(data);//4
        if (validationErrors.Count == 0)
        {
            step.SaveData(data);
        }
    }

    public void SaveStep<T>(string type, T data) where T : class, new()
    {
        var factory = new StepFactory();
        var step = StepFactory.GetStep<T>(type);
        step.SaveData(data);
    }

}



public class Caller
{

    public Caller(IPhoneProcess phone)
    {
        
    }
    public async void MakeCall()
    {

        var nameTask = GetNameAsync();
        var ageTask =  GetAgeAsync();
        var genderTask = GetGenderAsync();

        Task.WaitAll(nameTask, ageTask, genderTask);
        nameTask.Result.Print();
        ageTask.Result.ToString().Print();
        genderTask.Result.Print();
    }

    public Task<string> GetNameAsync()
    {
        return Task.FromResult("John Doe");
    }

    public Task<int> GetAgeAsync()
    {
        Thread.Sleep(1000);
        return Task.FromResult(30);
    }

    public Task<string> GetGenderAsync()
    {
        return Task.FromResult("Male");
    }

}

public static class StringExtensions
{
    public static void Print(this string str)
    {
        Console.WriteLine(str);
    }
}


// Client>>>Factory>>>Product>>>Method

