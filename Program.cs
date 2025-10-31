using System;
using System.Diagnostics;
using SZLang.Lang;
using SZLang.Lang.Interpret;
using SZLang.Lang.Parse;

namespace SZLang
{
    internal class Program
    {

   
        static void Main(string[] args)
        {
            if (args.Length == 0)
            {
                Console.WriteLine("Usage: szlang <file.yb> [--debug] [--time]");
                return;
            }
        
            string filePath = args[0];
            bool debug = args.Contains("--debug");
            bool showTime = args.Contains("--time");

            Stopwatch stopwatch = Stopwatch.StartNew();

            if (!File.Exists(filePath))
            {
                Console.WriteLine($"File not found: {filePath}");
                return;
            }

            string sourceCode = File.ReadAllText(filePath);

            Lexer lexer = new Lexer(sourceCode);
            var tokens = lexer.readTokens();
            if(debug)
            {
                Console.WriteLine("Tokens:");
                foreach (Token token in tokens)
                {
                    Console.WriteLine(token.toString());
                }

                Console.WriteLine("------------------------------");
            }
           

            Parser parser = new Parser(tokens);
            List<Statement> stmts = parser.parse();

            var printer = new AstPrinter();

            if (debug)
            {
                Console.WriteLine(printer.Print(stmts));

                Console.WriteLine("Running\n\n");
            }

                

            var interpreter = new Interpreter();
            interpreter.Interpret(stmts);
            if (showTime)
            {
                Console.WriteLine("\n\nProgram ended in " + stopwatch.Elapsed.TotalMilliseconds + " ms");
            }
            
        }
    }
}