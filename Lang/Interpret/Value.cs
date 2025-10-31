using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SZLang.Lang.Parse;

namespace SZLang.Lang.Interpret
{
    public abstract class Value
    {
        public abstract string TypeName { get; }

        public bool ConstValue = false;
    }



    public class NumberValue : Value
    {
        public object Value { get; }
        public NumberType NumType { get; }

        public NumberValue(object value, NumberType type)
        {
            Value = value;
            NumType = type;
        }

        public double ToDouble()
        {
            return NumType switch
            {
                NumberType.INTEGER => (int)Value,
                NumberType.LONG => (long)Value,
                NumberType.FLOAT => (float)Value,
                NumberType.DOUBLE => (double)Value,
                _ => 0
            };
        }

        public override string TypeName => NumType == NumberType.INTEGER ? "int" : "float";

        public override string ToString() => NumType == NumberType.INTEGER ? ((int)Value).ToString() : Value.ToString();
    }
    public class ArrayValue : Value
    {
        public List<Value> Elements { get; }

        public ArrayValue(List<Value> elements)
        {
            Elements = elements;
        }

        public override string TypeName => "array";

        public override string ToString() =>
            "[" + string.Join(", ", Elements.Select(e => e.ToString())) + "]";
    }

    public class ObjectValue : Value
    {
        public override string TypeName => typ;
        public string typ;
        public Dictionary<string, Value> Fields;
        public StructStatement StructDef;
        public ObjectValue(string typeName)
        {
            typ = typeName;
            Fields = new Dictionary<string, Value>();
        }

        public override string ToString()
        {
            string x = typ+"{";

            foreach (var field in Fields)
            {
                x += field.Key + ": " + field.Value.ToString() + ", ";
           
            }
            x = x.Substring(0, x.Length - 2);
            x += "}";
            return x;
        }
    }


    public class StringValue : Value
    {
        public string Value { get; }
        public StringValue(string value) => Value = value;
        public override string TypeName => "string";
        public override string ToString() => Value;
    }

    public class BoolValue : Value
    {
        public bool Value { get; }
        public BoolValue(bool value) => Value = value;
        public override string TypeName => "bool";
        public override string ToString() => Value.ToString();
    }

    public class NullValue : Value
    {
        public override string TypeName => "null";
        public override string ToString() => "null";
    }

    public class FunctionValue : Value
    {
       
        public Func<List<Value>, Value> NativeFunc { get; }

  
        public string Name { get; }
        public List<Parameter> Parameters { get; }
        public List<Statement> Body { get; }
        public Environment Closure { get; }

   
        public FunctionValue(Func<List<Value>, Value> nativeFunc)
        {
            NativeFunc = nativeFunc;
        }

  
        public FunctionValue(string name, List<Parameter> parameters, List<Statement> body, Environment closure)
        {
            Name = name;
            Parameters = parameters;
            Body = body;
            Closure = closure;
        }

        public override string TypeName => "function";
        public override string ToString() => $"<function {Name ?? "anonymous"}>";
    }
}
