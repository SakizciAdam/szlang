using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SZLang.Lang
{

    public enum TokenType
    {
        IDENTIFIER,
        KEYWORDS,
        NUMBER,
        STRING,
        OPERATOR,
        SEPERATOR,
        COMMENT,
        EOF
    }

    public class Token
    {

        public readonly TokenType tokenType;

        public Token(TokenType tokenType) {
            this.tokenType = tokenType;
        
        }

        public virtual string toString()
        {
            return $"Token Type: {tokenType}";
        }

    }
    public class KeywordToken : Token
    {
        public readonly string Value;
        public KeywordToken(string value) : base(TokenType.KEYWORDS)
        {
            this.Value = value;
        }

        public override string toString()
        {
            return $"Keyword Token Type: {Value}";
        }
    }
    public class IdentifierToken : Token
    {
        public readonly string Value;
        public IdentifierToken(string value) : base(TokenType.IDENTIFIER)
        {
            this.Value = value;
        }

        public override string toString()
        {
            return $"Identifier Token Type: {Value}";
        }
    }

    public enum NumberType
    {
        INTEGER,
        FLOAT,
        LONG,
        DOUBLE
    }

    public class SeperatorToken : Token
    {
        public readonly string Value;
        public SeperatorToken(string value) : base(TokenType.SEPERATOR)
        {
            this.Value = value;
        }
        public override string toString()
        {
            return $"Seperator Token Value: {Value}";
        }
    }

    public class NumberToken : Token
    {
        public readonly object Value;
        public readonly NumberType numberType;
        public NumberToken(NumberType type,object value) : base(TokenType.NUMBER)
        {
            this.numberType = type;
            this.Value = value;
        }

        public object GetValue()
        {
            return numberType switch
            {
                NumberType.INTEGER => (int)Value,
                NumberType.FLOAT => (float)Value,
                NumberType.DOUBLE => Value,
                NumberType.LONG => (long)Value,
                _ => Value
            };
        }

        public override string toString()
        {
            return $"Number Token Type: {numberType} Value: {GetValue()}";
        }
    }

    public class OperatorToken : Token
    {
        public readonly string Value;
        public OperatorToken(string value) : base(TokenType.OPERATOR)
        {
            this.Value = value;
        }
        public override string toString()
        {
            return $"Operator Token Value: {Value}";
        }
    }

    public class StringToken : Token
    {
        public readonly string Value;
        public StringToken(string value) : base(TokenType.STRING)
        {
            this.Value = value;
        }

        public override string toString()
        {
            return $"String Token Value: {Value}";
        }
    }


}
