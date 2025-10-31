using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SZLang.Lang.Interpret;

namespace SZLang.Lang.Parse
{
    public abstract class Statement
    {
    }

    public class ExpressionStatement : Statement
    {
        public Expression Expression;
        public ExpressionStatement(Expression expression)
        {
            this.Expression = expression;
        }
    }

    public class ReturnStatement : Statement
    {
        public Expression Value { get; }
        public ReturnStatement(Expression value)
        {
            Value = value;
        }
    }

    public class ReturnValue : Exception
    {
        public Value Value { get; }
        public ReturnValue(Value value)
        {
            Value = value;
        }
    }

    public class IfStatement : Statement
    {
        public Expression Condition { get; }
        public List<Statement> ThenBranch { get; }
        public List<Statement> ElseBranch { get; }

        public IfStatement(Expression condition, List<Statement> thenBranch, List<Statement> elseBranch = null)
        {
            Condition = condition;
            ThenBranch = thenBranch;
            ElseBranch = elseBranch;
        }
    }

    public class ForStatement : Statement
    {
        public Statement Initializer { get; }
        public Expression Condition { get; }
        public Expression Increment { get; }
        public List<Statement> Body { get; }

        public ForStatement(Statement initializer, Expression condition, Expression increment, List<Statement> body)
        {
            Initializer = initializer;
            Condition = condition;
            Increment = increment;
            Body = body;
        }
    }
    public class BreakException : Exception { }
    public class BreakStatement : Statement
    {
        public BreakStatement() { }
    }

    public class ContinueException : Exception { }
    public class ContinueStatement : Statement { }

    public class StructStatement : Statement
    {
        public string Name;
        public List<Parameter> Fields;
        public List<FunctionStatement> Methods;

        public StructStatement(string name, List<Parameter> fields)
        {
            Name = name;
            Fields = fields;
            Methods = new List<FunctionStatement>();
        }

        public bool HasMethod(string methodName)
        {
            return Methods.Any(m => m.Name == methodName);
        }
        public void AddMethod(FunctionStatement method)
        {
            Methods.Add(method);
        }
    }

    public class StructMethodStatement : Statement
    {
        public string StructName;
        public FunctionStatement Method;
        public static bool Static;

        public StructMethodStatement(string structName, FunctionStatement method,bool st=false)
        {
            StructName = structName;
            Method = method;
            Static = st;
        }
    }



    public class FunctionStatement : Statement
    {
        public string Name { get; }
        public List<Parameter> Parameters { get; }
        public List<Statement> Body { get; }

        public bool Static = false;

        public FunctionStatement(string name, List<Parameter> parameters, List<Statement> body,bool sc=false)
        {
            Name = name;
            Parameters = parameters;
            Body = body;
            Static = sc;
        }
    }

    public class Parameter
    {
        public string Name { get; }
        public string TypeName { get; }

        public Parameter(string name, string typeName)
        {
            Name = name;
            TypeName = typeName;
        }
    }
    public class WhileStatement : Statement
    {
        public Expression Condition;
        public List<Statement> Body;

        public WhileStatement(Expression condition, List<Statement> body)
        {
            this.Condition = condition;
            this.Body = body;
        }
    }
    public class DefStatement : Statement
    {
        public string Name { get; }
        public List<Statement> Body { get; }

        public DefStatement(string name, List<Statement> body)
        {
            Name = name;
            Body = body;
        }
    }
    public class NotDefStatement : Statement
    {
        public string Name { get; }
        public List<Statement> Body { get; }

        public NotDefStatement(string name, List<Statement> body)
        {
            Name = name;
            Body = body;
        }
    }

    public class VarStatement : Statement
    {
        public string Name;
        public Expression Initializer; 
        public bool ConstVal= false;
        public VarStatement(string name, Expression initializer, bool constVal=false)
        {
            this.Name = name;
            this.Initializer = initializer;
            this.ConstVal = constVal;
        }
    }
}
