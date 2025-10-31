using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;
using SZLang.Lang.Interpret;
using SZLang.Lang.Parse;


namespace SZLang.Lang
{
        public class Expression
        {


        }

        public enum LiteralType
        {
            NUMBER,
            STRING,
            BOOLEAN,
            NULL
        }

        public class LiteralExpression : Expression
        {
            public readonly LiteralType type;
            public LiteralExpression(LiteralType type)
            {
                this.type = type;
            }
        }

        public class BoolExpression : LiteralExpression
        {
            public readonly bool value;
            public BoolExpression(bool value) : base(LiteralType.BOOLEAN)
            {
                this.value = value;
            }
        }

        public class GetExpression : Expression
        {
            public Expression obj;
            public string fieldName;

            public GetExpression(Expression obj, string fieldName)
            {
                this.obj = obj;
                this.fieldName = fieldName;
            }
        }
        public class StaticCallExpression : Expression
        {
            public string StructName { get; }
            public string MethodName { get; }

            public List<Expression> Arguments { get; set; }

            public StaticCallExpression(string structName, string methodName, List<Expression> args = null)
            {
                StructName = structName;
                MethodName = methodName;
                Arguments = args ?? new List<Expression>();
            }
        }



        public class NumberExpression : LiteralExpression
        {
            public NumberType numberType;
            public readonly object value;
            public NumberExpression(NumberType type, object value) : base(LiteralType.NUMBER)
            {
                this.numberType = type;
                this.value = value;
            }
        }

        public class StringExpression : LiteralExpression
        {
            public readonly string value;
            public StringExpression(string value) : base(LiteralType.STRING)
            {
                this.value = value;
            }

            public string unescape()
            {
                return value.Replace("\n", "\\n").Replace("\\","\\\\");
            }
        }

        public class GroupingExpression : Expression
        {
            public Expression expression;

            public GroupingExpression(Expression expression)
            {
                this.expression = expression;
            }
        }

        public class UnaryExpression : Expression
        {
            public readonly Token operatorSymbol;
            public readonly Expression right;
            public UnaryExpression(Token operatorSymbol, Expression right)
            {
                this.operatorSymbol = operatorSymbol;
                this.right = right;
            }
        }

        public class BinaryExpression : Expression
        {
            public readonly Expression left;
            public readonly Token oper;
            public readonly Expression right;
            public BinaryExpression(Expression left, Token operatorSymbol, Expression right)
            {
                this.left = left;
                this.oper = operatorSymbol;
                this.right = right;
            }


        }



        public class CallExpression : Expression
        {
            public readonly Expression callee;
            public readonly List<Expression> arguments;

            public CallExpression(Expression callee, List<Expression> arguments)
            {
                this.callee = callee;
                this.arguments = arguments;
            }
        }

        public class VariableExpression : Expression
        {
            public readonly string name;

            public VariableExpression(string name)
            {
                this.name = name;
            }
        }

        public class AssignmentExpression : Expression
        {
            public Expression Name { get; }
            public Expression Value { get; }
            public AssignmentExpression(Expression name, Expression value)
            {
                Name = name;
                Value = value;
            }
        }
        public class ArrayExpression : Expression
        {
            public List<Expression> Elements { get; }

            public ArrayExpression(List<Expression> elements)
            {
                Elements = elements;
            }
        }
        public class IndexExpression : Expression
        {
            public Expression Array { get; }
            public Expression Index { get; }

            public IndexExpression(Expression array, Expression index)
            {
                Array = array;
                Index = index;
            }
        }
        public class SetIndexExpression : Expression
        {
            public Expression Array { get; }
            public Expression Index { get; }
            public Expression Value { get; }

            public SetIndexExpression(Expression array, Expression index, Expression value)
            {
                Array = array;
                Index = index;
                Value = value;
            }
        }



        public class NullExpression : LiteralExpression
        {
            public NullExpression() : base(LiteralType.NULL)
            {
            }




        }
}
