using System;
using System.Net.Sockets;
using System.Text;
using System.IO;

class TeenageDeveloper
{
    static void Main()
    {
        Console.WriteLine("=== 2D C# Language - Whois Tool ===");
        Console.WriteLine("Type: whois google.com");
        Console.WriteLine("Type: exit to quit");
        Console.WriteLine("");

        while (true)
        {
            Console.Write("> ");
            string input = Console.ReadLine();

            if (input == null) continue;
            if (input.ToLower() == "exit") break;

            if (input.StartsWith("whois "))
            {
                string domain = input.Split(' ')[1];
                try
                {
                    Console.WriteLine(Whois(domain));
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error: " + ex.Message);
                }
            }
            else
            {
                Console.WriteLine("Command nahi mila. Try: whois google.com");
            }
        }
    }

    static string Whois(string domain)
    {
        string server = "whois.verisign-grs.com";
        if (domain.EndsWith(".in")) server = "whois.registry.in";
        if (domain.EndsWith(".org")) server = "whois.pir.org";

        using (TcpClient client = new TcpClient(server, 43))
        using (NetworkStream stream = client.GetStream())
        {
            byte[] data = Encoding.ASCII.GetBytes(domain + "\r\n");
            stream.Write(data, 0, data.Length);

            using (StreamReader reader = new StreamReader(stream))
            {
                string raw = reader.ReadToEnd();
                string result = "";
                foreach (string line in raw.Split('\n'))
                {
                    if (line.Contains("Creation Date") ||
                        line.Contains("Expiry") ||
                        line.Contains("Registrar") ||
                        line.Contains("Name Server"))
                    {
                        result += line.Trim() + "\n";
                    }
                }
                return result == "" ? raw : result;
            }
        }
    }
}
