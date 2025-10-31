using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SZLang.Lang
{
    public class Lexer
    {
        private string source;
        private int offset;

        public static readonly HashSet<string> keywords = new HashSet<string>()
        {
            "var",
            "if",
            "else",
            "true",
            "false",
            "null",
            "fn",
            "return",
            "for",
            "break",
            "continue",
            "struct",
            "const",
            "while",
            "fns",
            "ndef",
            "def"
        };

        public int remaining()
        {
            return source.Length - offset;
        }

        public Lexer(string source)
        {
            this.source = source;
            this.offset = 0;
        }

        public void skip(int n)
        {
            this.offset += n;
        }

        public char peek(int n)
        {
            if (remaining() <= 0)
            {
                return '\0';
            }
            return source[offset+n];
        }

        public char peek()
        {
            if (remaining() <= 0)
            {
                return '\0';
            }
            return source[offset];
        }

        public char advance()
        {
            if (remaining() <= 0)
            {
                return '\0';
            }
            return source[offset++];
        }

        public void error(string message)
        {
            throw new Exception("Lexer Error: " + message);
        }

        public List<Token> readTokens()
        {
            List<Token> tokens = new List<Token>();
            while (remaining() > 0)
            {
                char current = advance();

                if (current == '\n' || current == ' ')
                    continue;
                if (current == '/' && peek() == '/')
                {
                    while (remaining() > 0 && peek() != '\n') advance();
                    continue;
                }


                if (current == '/' && peek() == '*')
                {
                    advance(); 
                    while (remaining() > 0 && !(peek() == '*' && peek(1) == '/'))
                    {
                        advance();
                    }
                    if (remaining() > 0)
                    {
                        advance(); 
                        advance(); 
                    }
                    continue;
                }
                if (current==';')
                {
                    tokens.Add(new SeperatorToken(";"));
                    continue;
                }
                if (Char.IsDigit(current))
                {
                    StringBuilder val = new StringBuilder();
                    val.Append(current);
                    bool dotted = false;
                    NumberType type = NumberType.INTEGER;
                    bool typeStated = false;

                    while (true)
                    {
                        char next = peek();

                        if (Char.IsDigit(next))
                        {
                            val.Append(advance());
                        }
                        else if (next == '.')
                        {
                            if (dotted) error("Invalid number format: multiple dots");
                            dotted = true;
                            type = NumberType.FLOAT;
                            val.Append(advance());
                        }
                        else if (next == 'f' || next == 'F')
                        {
                            if (typeStated) error("Invalid number format");
                            type = NumberType.FLOAT;
                            typeStated = true;
                            advance(); 
                        }
                        else if (next == 'd' || next == 'D')
                        {
                            if (typeStated) error("Invalid number format");
                            type = NumberType.DOUBLE;
                            typeStated = true;
                            advance();
                        }
                        else if (next == 'l' || next == 'L')
                        {
                            if (typeStated) error("Invalid number format");
                            type = NumberType.LONG;
                            typeStated = true;
                            advance();
                        }
                        else
                        {
                            break;
                        }
                    }
                    if(type==NumberType.LONG)
                    {
                        tokens.Add(new NumberToken(type, Int64.Parse(val.ToString(), CultureInfo.InvariantCulture)));
                        continue;
                    }
                    if (type == NumberType.INTEGER)
                    {
                        tokens.Add(new NumberToken(type, Int32.Parse(val.ToString(), CultureInfo.InvariantCulture)));
                        continue;
                    }
                 
                    tokens.Add(new NumberToken(type, Double.Parse(val.ToString(), CultureInfo.InvariantCulture)));
                    continue;
                }


                if (Char.IsLetter(current)||current=='_')
                {
                    string val= current.ToString();
                    while (true)
                    {
                        if (Char.IsLetterOrDigit(peek()) || peek()=='_')
                        {
                            val += advance().ToString();
                            continue;
                        }
                        break;
                    }

                    if (keywords.Contains(val))
                    {
                        tokens.Add(new KeywordToken(val));
                        continue;
                    }

                    tokens.Add(new IdentifierToken(val));
                    continue;
                }
                if (current == '|' && peek() == '|')
                {
                    advance();
                    tokens.Add(new OperatorToken("||"));
                    continue;
                }
                if (current=='&'&&peek()=='&')
                {
                    advance();
                    tokens.Add(new OperatorToken("&&"));
                    continue;
                }
                if (current == '.')
                {
                 
                    tokens.Add(new SeperatorToken("."));
                    continue;
                }
                if (current == '>' || current == '<' || current =='+'|| current=='-'|| current=='*'|| current=='/'|| current=='=' || current=='!')
                {

                    if(peek()=='=')
                    {
                        char next= advance();
                        tokens.Add(new OperatorToken(current.ToString()+next.ToString()));
                        continue;
                    }

                    tokens.Add(new OperatorToken(current.ToString()));
                    continue;
                }
                if (current == ':')
                {
                    if (peek() == ':')
                    {
                        advance();
                        tokens.Add(new SeperatorToken("::"));
                    
                        continue;
                    }
                    tokens.Add(new SeperatorToken(current.ToString()));
                    continue;
                }
                if(current=='('|| current==')'|| current=='{'|| current=='}'|| current==',' || current=='[' || current==']')
                {
                    tokens.Add(new SeperatorToken(current.ToString()));
                    continue;
                }

                if(current=='"' || current=='\'')
                {
                    char quoteType= current;
                    string val= "";
                    while (true)
                    {
                        char ch= advance();
                        if(ch==quoteType)
                        {
                            break;
                        }
                        if(ch=='\0')
                        {
                            error("Unterminated string literal");
                        }
                        if(ch=='\\')
                        {
                            char next= advance();
                            switch(next)
                            {
                                case 'n':
                                    val += '\n';
                                    break;
                                case 't':
                                    val += '\t';
                                    break;
                                case 'r':
                                    val += '\r';
                                    break;
                                case '\\':
                                    val += '\\';
                                    break;
                                case '"':
                                    val += '"';
                                    break;
                                case '\'':
                                    val += '\'';
                                    break;
                                default:
                                    error("Invalid escape sequence: \\" + next);
                                    break;
                            }
                            continue;
                        }
                        val += ch.ToString();
                    }
                    tokens.Add(new StringToken(val));
                    continue;
                }

            }
            tokens.Add(new Token(TokenType.EOF));
            return tokens;
        }

    }
}
