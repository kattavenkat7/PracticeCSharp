using System;
using System.IO;

namespace Practice.CSharp;

public class FileSystem:IDisposable
{
//dbsconnection
    public void CreateFile(string fileName)
    {
        Console.WriteLine($"File '{fileName}' created successfully.");
        File.Create(fileName).Dispose();
        //Db connection, file handles
        //write some content to the file
        File.WriteAllText(fileName, "Hello, World!");
        //read content from the file
        string content = File.ReadAllText(fileName);
        Console.WriteLine($"File Content: {content}");

    }

    public void Dispose()
    {
        //cleanup code for Db connection, file handles
        Console.WriteLine("Resources cleaned up.");
    }
}
