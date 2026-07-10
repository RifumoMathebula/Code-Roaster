


namespace Code_Roaster
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine(@"
  ____          _        ____                 _            
 / ___|___   __| | ___  |  _ \ ___   __ _ ___| |_ ___ _ __ 
| |   / _ \ / _` |/ _ \ | |_) / _ \ / _` / __| __/ _ \ '__|
| |__| (_) | (_| |  __/ |  _ < (_) | (_| \__ \ ||  __/ |   
 \____\___/ \__,_|\___| |_| \_\___/ \__,_|___/\__\___|_|   
            ");
            Console.ResetColor();
            Console.WriteLine("Welcome to Code Roaster - We roast your code so you can write better!");
            Console.WriteLine();

            string filePath;

            if (args.Length > 0)
            {
                filePath = args[0];
            }
            else
            {
                Console.Write("Enter the path to a .cs file to roast: ");
                filePath = Console.ReadLine().Trim('"');
            }
            string[] supportedExtensions = { ".cs", ".js", ".ts", ".py", ".java", ".cpp", ".txt" };
            string extension = System.IO.Path.GetExtension(filePath).ToLower();

            if (!supportedExtensions.Contains(extension))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Unsupported file type. We support .cs, .js, .ts, .py, .java, .cpp and .txt files.");
                Console.ResetColor();
                return;
            }

            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"Roasting {filePath}...");
            Console.ResetColor();
            Console.WriteLine();

            var engine = new RoastEngine();
            var results = engine.Analyze(filePath);

            if (results.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Wow. No issues found. Are you sure this is real code?");
                Console.ResetColor();
            }
            else
            {
                foreach (var result in results)
                {
                    switch (result.Severity)
                    {
                        case "Error":
                            Console.ForegroundColor = ConsoleColor.Red;
                            break;
                        case "Warning":
                            Console.ForegroundColor = ConsoleColor.Yellow;
                            break;
                        case "Info":
                            Console.ForegroundColor = ConsoleColor.Cyan;
                            break;
                    }

                    Console.WriteLine($"[{result.Severity}] Line {result.LineNumber}: {result.Message}");
                    Console.ResetColor();
                }
            }

            Console.WriteLine();
            int score = engine.CalculateScore(results);

            Console.ForegroundColor = score >= 80 ? ConsoleColor.Green :
                                      score >= 50 ? ConsoleColor.Yellow :
                                                    ConsoleColor.Red;

            Console.WriteLine($"Code Quality Score: {score}/100");

            if (score == 100)
                Console.WriteLine("Perfect score! You are a legend.");
            else if (score >= 80)
                Console.WriteLine("Not bad! A few things to clean up but overall decent code.");
            else if (score >= 50)
                Console.WriteLine("Yikes. You have some work to do. But hey, that's why we're here.");
            else
                Console.WriteLine("Oh no. Please refactor this before showing it to anyone.");

            Console.ResetColor();
            Console.WriteLine();
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
    }
}
