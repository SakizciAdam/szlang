using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SZLang.Lang.Interpret;
using SZLang.Lang.Parse;

namespace SZLang.Lang.Utils
{
    public static class Builtins
    {

        public static String format(String template, params object[] args)
        {
            StringBuilder sb = new StringBuilder();
            int argIndex = 0;

            for (int i = 0; i < template.Length; i++)
            {
                if (template[i] == '{' && i + 1 < template.Length && template[i + 1] == '}')
                {
                    if (argIndex >= args.Length)
                        throw new Exception("Not enough arguments for format string.");

                    sb.Append(args[argIndex].ToString());
                    argIndex++;
                    i++; 
                }
                else
                {
                    sb.Append(template[i]);
                }
            }

            return new String(sb.ToString());
        }

   
        public static void AddBuiltinFunctions(Environment Globals)
        {
            Globals.Define("println", new FunctionValue(args =>
            {
                foreach (var arg in args)
                    Console.WriteLine(arg.ToString());
                return new NullValue();
            }));
            Globals.Define("print", new FunctionValue(args =>
            {
                foreach (var arg in args)
                    Console.Write(arg.ToString());
                return new NullValue();
            }));
            Globals.Define("input", new FunctionValue(args =>
            {
                if (args.Count != 0)
                    throw new Exception("input() expects no arguments");
                string inp = Console.ReadLine();
                return new StringValue(inp);
            }));
            Globals.Define("kb_key", new FunctionValue(args =>
            {
                if (args.Count != 0)
                    throw new Exception("input() expects no argument");
                string inp = "" + Console.ReadKey(true).KeyChar;
                return new StringValue(inp);
            }));
            Globals.Define("ifdef", new FunctionValue(args =>
            {
                if (args.Count != 1)
                    throw new Exception("ifdef() expects 1 argument");
                if (args[0].TypeName != "string")
                    throw new Exception("ifdef() argument must be a string");
                string varName = (args[0] as StringValue).Value;
                bool isDefined = Globals.Exists(varName);
                return new BoolValue(isDefined);
            }));
            Globals.Define("define", new FunctionValue(args =>
            {
                if (args.Count != 1 && args.Count!=2)
                    throw new Exception("define() expects 1 or 2 arguments");
                if (args[0].TypeName != "string")
                    throw new Exception("define() first argument must be a string");
                string varName = (args[0] as StringValue).Value;
                Value varValue = new NullValue();
                if (args.Count == 2)
                {
                    varValue= args[1];
                }
                 
                Globals.Define(varName, varValue);
                return new NullValue();
            }));
            Globals.Define("sleep", new FunctionValue(args =>
            {
                if (args.Count != 1)
                    throw new Exception("sleep() expects 1 argument");
                Value val = args[0];
                if (!(val is NumberValue))
                    throw new Exception("sleep() argument must be a long");

                Thread.Sleep((int)(val as NumberValue).ToDouble());
                return new NullValue();

            }));
            Globals.Define("millis", new FunctionValue(args =>
            {
                if (args.Count != 0)
                    throw new Exception("millis() expects no arguments");



                long milliseconds = DateTime.Now.Ticks / TimeSpan.TicksPerMillisecond;

                return new NumberValue(milliseconds, NumberType.LONG);
            }));
            Globals.Define("to_string", new FunctionValue(args =>
            {
                if (args.Count != 1)
                    throw new Exception("to_string() expects 1 argument");
                Value val = args[0];


                return new StringValue(val.ToString());
            }));
            Globals.Define("arrlen", new FunctionValue(args =>
            {
                if (args.Count != 1)
                    throw new Exception("arrlen() expects 1 argument");
                Value val = args[0];
                if (val.TypeName != "array")
                    throw new Exception("arrlen() first argument must be an array");

                return new NumberValue((val as ArrayValue).Elements.Count, NumberType.INTEGER);
            }));
            Globals.Define("fill_array", new FunctionValue(args =>
            {
                if (args.Count != 2)
                    throw new Exception("fill_array() expects 2 arguments");
                Value val = args[0];
                Value fillVal = args[1];
                if (val.TypeName != "int")
                    throw new Exception("fill_array() first argument must be an integer");
                List<Value> elements = new List<Value>();
                for (int i = 0; i < (int)(val as NumberValue).Value; i++)
                {
                    elements.Add(fillVal);
                }
                return new ArrayValue(elements);
            }));
            Globals.Define("array", new FunctionValue(args =>
            {
                if (args.Count != 1)
                    throw new Exception("array() expects 1 argument");
                Value val = args[0];
                if (val.TypeName != "int")
                    throw new Exception("array() argument must be an integer");
                List<Value> elements = new List<Value>();

                for (int i = 0; i < (int)(val as NumberValue).Value; i++)
                {
                    elements.Add(new NullValue());
                }
                return new ArrayValue(elements);
            }));

            

            Globals.Define("read_file", new FunctionValue(args =>
            {
                if (args.Count != 1)
                    throw new Exception("read_file() expects 1 arguments");
                if (args[0].TypeName != "string")
                    throw new Exception("read_file() argument must be a string");
                string path = (args[0] as StringValue).Value;
                if (!System.IO.File.Exists(path))
                    throw new Exception($"File not found: {path}");
                string code = System.IO.File.ReadAllText(path);
                return new StringValue(code);
            }));

            Globals.Define("write_file", new FunctionValue(args =>
            {
                if (args.Count != 2)
                    throw new Exception("write_file() expects 2 arguments");
                if (args[0].TypeName != "string")
                    throw new Exception("write_file() first argument must be a string");
                if (args[1].TypeName != "string")
                    throw new Exception("write_file() second argument must be a string");
                string path = (args[0] as StringValue).Value;
                string content = (args[1] as StringValue).Value;
                System.IO.File.WriteAllText(path, content);
                return new NullValue();
            }));


            Globals.Define("file_exists", new FunctionValue(args =>
            {
                if (args.Count != 1)
                    throw new Exception("file_exists() expects 1 arguments");
                if (args[0].TypeName != "string")
                    throw new Exception("file_exists() argument must be a string");
                string path = (args[0] as StringValue).Value;
                bool exists = System.IO.File.Exists(path);

                return new BoolValue(exists);
            }));

            Globals.Define("delete_file", new FunctionValue(args =>
            {
                if (args.Count != 1)
                    throw new Exception("delete_file() expects 1 arguments");
                if (args[0].TypeName != "string")
                    throw new Exception("delete_file() argument must be a string");
                string path = (args[0] as StringValue).Value;
                if (!System.IO.File.Exists(path))
                    return new BoolValue(false);
                System.IO.File.Delete(path);
                return new BoolValue(true);
            }));
            Globals.Define("format", new FunctionValue(args =>
            {
                if (args.Count < 1)
                    throw new Exception("format() expects at least 1 argument");
                if (args[0].TypeName != "string")
                    throw new Exception("format() first argument must be a string");
                string template = (args[0] as StringValue).Value;
                List<object> formatArgs = new List<object>();
                for (int i = 1; i < args.Count; i++)
                {
                    formatArgs.Add(args[i].ToString());
                }
                string result = Utils.Builtins.format(template, formatArgs.ToArray());
                return new StringValue(result);
            }));
            Globals.Define("printf", new FunctionValue(args =>
            {
                if (args.Count < 1)
                    throw new Exception("printf() expects at least 1 argument");
                if (args[0].TypeName != "string")
                    throw new Exception("printf() first argument must be a string");
                string template = (args[0] as StringValue).Value;
                List<object> formatArgs = new List<object>();
                for (int i = 1; i < args.Count; i++)
                {
                    formatArgs.Add(args[i].ToString());
                }
                string result = Utils.Builtins.format(template, formatArgs.ToArray());
                Console.Write(result);
                return new NullValue();
            }));
            Globals.Define("strlen", new FunctionValue(args =>
            {
                if (args.Count != 1)
                    throw new Exception("strlen() expects 1 arguments");
                if (args[0].TypeName != "string")
                    throw new Exception("strlen() arguments must be numbers");

                string baseVal = (args[0] as StringValue).Value;

                return new NumberValue(baseVal.Length, NumberType.INTEGER);
            }));
        }
    }
}
