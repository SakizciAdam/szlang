using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;


namespace SZLang.Lang.Parse
{
    public class Parser
    {

        private List<Token> tokens;
        public int offset = 0;

        public Parser(List<Token> tokens)
        {
            this.tokens = tokens;
        }

        public List<Statement> parse()
        {
            List<Statement> statements = new List<Statement>();

            while (remaining() > 0)
            {
                if(peek().tokenType==TokenType.EOF)
                {
                    break;
                }
                statements.Add(parseStatement());
            }

            return statements;
        }


        public int remaining()
        {
            return tokens.Count - offset;
        }

        public Token previous()
        {
            if (offset - 1 < 0)
            {
                return null;
            }
            return tokens[offset - 1];
        }

        public Token peek()
        {
            if (remaining()<=0)
            {
                return null;
            }
            return tokens[offset];
        }

        public Token advance()
        {
            if (remaining() <= 0)
            {
                return null;
            }
            return tokens[offset++];
        }

        private bool check(TokenType type)
        {
            if (remaining()<=0) return false;
            return peek().tokenType == type;
        }

        private bool matchKeyword(string[] operators)
        {
            foreach (string op in operators)
            {
                Token token = peek();
                if (token.tokenType == TokenType.KEYWORDS && (token as KeywordToken).Value == op)
                {
                    advance();
                    return true;
                }
            }
            return false;
        }
        private bool matchSeperator(string[] operators)
        {   
            foreach (string op in operators)
            {
                Token token = peek();
                if (token.tokenType == TokenType.SEPERATOR && (token as SeperatorToken).Value == op)
                {
                    advance();
                    return true;
                }
            }
            return false;
        }
        private bool matchOperator(string[] operators)
        {
            foreach (string op in operators)
            {
                Token token=peek();
                if (token.tokenType==TokenType.OPERATOR&&(token as OperatorToken).Value==op)
                {
                    advance();
                    return true;
                }
            }
            return false;
        }

        private Statement parseForStatement()
        {
            consumeSeperator("(", "Expect '(' after 'for'.");

 
            Statement initializer = null;
            if (!check(TokenType.SEPERATOR) || (peek() as SeperatorToken).Value != ";")
            {
                if (matchKeyword(new string[] { "var" }))
                    initializer = parseVarStatement();
                else
                {
                    Expression expr = parseAssignment(); 
                    consumeSeperator(";", "Expect ';' after loop initializer.");
                    initializer = new ExpressionStatement(expr);
                }
            }
            else
                advance(); // skip ';'

            Expression condition = null;
            if (!check(TokenType.SEPERATOR) || (peek() as SeperatorToken).Value != ";")
                condition = equality();
            consumeSeperator(";", "Expect ';' after loop condition.");

            Expression increment = null;
            if (!check(TokenType.SEPERATOR) || (peek() as SeperatorToken).Value != ")")
                increment = parseAssignment(); 
            consumeSeperator(")", "Expect ')' after for clauses.");

        
            List<Statement> body = parseBlock();

            return new ForStatement(initializer, condition, increment, body);
        }

        private Statement parseStructStatement()
        {
            Token nameToken = consume(TokenType.IDENTIFIER, "Expect struct name.");
            string structName = (nameToken as IdentifierToken).Value;

        
            consumeSeperator("(", "Expect '(' after struct name.");

            List<Parameter> fields = new List<Parameter>();

            if (!(check(TokenType.SEPERATOR) && (peek() as SeperatorToken).Value == ")"))
            {
                do
                {
                    Token fieldName = consume(TokenType.IDENTIFIER, "Expect field name.");
                    consumeSeperator(":", "Expect ':' after field name.");
                    Token typeToken = consume(TokenType.IDENTIFIER, "Expect type name.");
                    fields.Add(new Parameter((fieldName as IdentifierToken).Value, (typeToken as IdentifierToken).Value));
                } while (matchSeperator(new string[] { "," }));
            }

            consumeSeperator(")", "Expect ')' after struct fields.");
            consumeSeperator(";", "Expect ';' after struct declaration.");

            return new StructStatement(structName, fields);
        }

        private Statement parseFunction(bool isStatic = false)
        {
            string structName = null;
            Token nameToken = consume(TokenType.IDENTIFIER, "Expect function name.");

            if (check(TokenType.SEPERATOR) && (peek() as SeperatorToken).Value == "::")
            {
                advance(); 
                structName = (nameToken as IdentifierToken).Value;
                nameToken = consume(TokenType.IDENTIFIER, "Expect method name.");
            }

            string name = (nameToken as IdentifierToken).Value;

            consumeSeperator("(", "Expect '(' after function name.");
            List<Parameter> parameters = new List<Parameter>();

            if (!(check(TokenType.SEPERATOR) && (peek() as SeperatorToken).Value == ")"))
            {
                do
                {
                    Token paramName = consume(TokenType.IDENTIFIER, "Expect parameter name.");
                    consumeSeperator(":", "Expect ':' after parameter name.");
                    Token typeToken = consume(TokenType.IDENTIFIER, "Expect type name.");
                    parameters.Add(new Parameter((paramName as IdentifierToken).Value, (typeToken as IdentifierToken).Value));
                } while (matchSeperator(new string[] { "," }));
            }

            consumeSeperator(")", "Expect ')' after parameters.");
            consumeSeperator("{", "Expect '{' before function body.");

            List<Statement> body = new List<Statement>();
            while (!(check(TokenType.SEPERATOR) && (peek() as SeperatorToken).Value == "}"))
            {
                body.Add(parseStatement());
            }
            consumeSeperator("}", "Expect '}' after function body.");

            

            if(structName==null&& isStatic)
            {
                throw new Exception("Static function must be a struct method.");
            }
            var funcStmt = new FunctionStatement(name, parameters, body, isStatic);

            if (structName != null)

                return new StructMethodStatement(structName, funcStmt,isStatic);
            else
                return funcStmt;
        }



        private Statement parseVarStatement(bool isConst=false)
        {
            Token name = consume(TokenType.IDENTIFIER, "Expect variable name.");
            Expression initializer = null;

            if (matchOperator(new string[] { "=" }))
            {
                initializer = equality();
            }
            else if (isConst)
            {
                throw new Exception("Constant must be initialized.");
            }


            consumeSeperator(";", "Expect ';' after variable declaration.");

            return new VarStatement((name as IdentifierToken).Value, initializer,isConst);
        }

        private Statement parseIfStatement()
        {
     
            consumeSeperator("(", "Expect '(' after 'if'.");

            Expression condition = logicalOr();

            consumeSeperator(")", "Expect ')' after if condition.");

            List<Statement> thenBranch = parseBlock();

            List<Statement> elseBranch = null;
            if (matchKeyword(new string[] { "else" }))
            {
                elseBranch = parseBlock();
            }

            return new IfStatement(condition, thenBranch,elseBranch);
        }


        private List<Statement> parseBlock()
        {
            consumeSeperator("{", "Expect '{' before block");
            List<Statement> statements = new List<Statement>();
            while (!check(TokenType.SEPERATOR) || (peek() as SeperatorToken).Value != "}")
            {
                statements.Add(parseStatement(true));
            }
            consumeSeperator("}", "Expect '}' after block");
            return statements;
        }



        private Statement parseStatement(bool insideBlock=false)
        {
            if (matchKeyword(new string[] { "const" }))
                return parseVarStatement(true);
            if (matchKeyword(new string[] { "var" }))
                return parseVarStatement();
            if (matchKeyword(new string[] { "fns" }))
                return parseFunction(true);
            if (matchKeyword(new string[] { "fn" }))
                return parseFunction();
            if (matchKeyword(new string[] { "return" }))
                return parseReturnStatement();
            if (matchKeyword(new string[] { "if" }))
                return parseIfStatement();
            if (matchKeyword(new string[] { "for" }))
                return parseForStatement();
            if (matchKeyword(new string[] { "break" }))
                return parseBreakStatement();
            if (matchKeyword(new string[] { "continue" }))
                return parseContinueStatement();
            if (matchKeyword(new string[] { "ndef" }))
                return parseNotDef();
            if (matchKeyword(new string[] { "def" }))
                return parseDef();
            if (matchKeyword(new string[] { "struct" }))
            {
                if(insideBlock)
                    throw new Exception("Struct declaration not allowed inside block.");
                return parseStructStatement();
            }
                
            if (matchKeyword(new string[] { "while" }))
                return parseWhileStatement();

            Expression expr = parseAssignment();
            consumeSeperator(";", "Expect ';' after statement.");
            return new ExpressionStatement(expr);
        }
        private Statement parseDef()
        {
            Token nameToken = consume(TokenType.STRING, "Expect name in def()");
            string name = (nameToken as StringToken).Value;

            consumeSeperator("{", "Expect '{' after notdef()");

            List<Statement> body = new List<Statement>();
            while (!(check(TokenType.SEPERATOR) && (peek() as SeperatorToken).Value == "}"))
            {
                body.Add(parseStatement());
            }
            consumeSeperator("}", "Expect '}' after def block");

            return new DefStatement(name, body);
        }
        private Statement parseNotDef()
        {
            Token nameToken = consume(TokenType.STRING, "Expect name in notdef()");
            string name = (nameToken as StringToken).Value;

            consumeSeperator("{", "Expect '{' after notdef()");

            List<Statement> body = new List<Statement>();
            while (!(check(TokenType.SEPERATOR) && (peek() as SeperatorToken).Value == "}"))
            {
                body.Add(parseStatement());
            }
            consumeSeperator("}", "Expect '}' after notdef block");

            return new NotDefStatement(name, body);
        }

        private Statement parseWhileStatement()
        {
            consumeSeperator("(", "Expect '(' after 'while'.");
            Expression condition = logicalOr();
            consumeSeperator(")", "Expect ')' after condition.");

            List<Statement> body = parseBlock();

            return new WhileStatement(condition, body);
        }


        private Statement parseContinueStatement()
        {
            consumeSeperator(";", "Expect ';' after 'continue'.");
            return new ContinueStatement();
        }   
        private Statement parseBreakStatement()
        {
            consumeSeperator(";", "Expect ';' after 'break'.");
            return new BreakStatement();
        }
        private Expression logicalOr()
        {
            Expression expr = logicalAnd();

            while (matchOperator(new string[] { "||" }))
            {
                Token op = previous();
                Expression right = logicalAnd();
                expr = new BinaryExpression(expr, op, right);
            }

            return expr;
        }


        private Expression logicalAnd()
        {
            Expression expr = equality();

            while (matchOperator(new string[] { "&&" }))
            {
                Token op = previous();
                Expression right = equality();
                expr = new BinaryExpression(expr, op, right);
            }

            return expr;
        }
        private Expression parseAssignment()
        {
            if (remaining() <= 0)
            {
                return null;
            }
            Expression expr = equality(); 

            if (matchOperator(new string[] {"="}))
            {
                Token equals = previous();
                Expression value = parseAssignment();

                if (expr is VariableExpression || expr is GetExpression)
                {
                    return new AssignmentExpression(expr, value);
                }
                else if (expr is IndexExpression idx)
                {
                 
                    return new SetIndexExpression(idx.Array, idx.Index, value);
                }
                throw new Exception("Invalid assignment target.");
            }

            return expr;
        }

        private Statement parseReturnStatement()
        {
            Expression value = null;

            if (!check(TokenType.SEPERATOR) || (peek() as SeperatorToken).Value != ";")
            {
                value = equality();
            }

            consumeSeperator(";", "Expect ';' after return statement.");
            return new ReturnStatement(value);
        }


        private bool match(TokenType[] target)
        {
            foreach(TokenType type in target)
            {
     
                if (check(type))
                {
                    advance();
                    return true;
                }
            }

            return false;
        }

        private Exception error(Token token, string message)
        {
            return new Exception("Parser Error at token " + token.toString() + ": " + message);
        }

        private Token consume(TokenType type, string message)
        {
            if (check(type)) return advance();

            throw error(peek(), message);
        }

        private Token consumeOperator(string value, string message)
        {
            Token token = peek();
            if (token.tokenType == TokenType.OPERATOR && (token as OperatorToken).Value == value) return advance();
            throw error(peek(), message);
        }

        private Token consumeSeperator(string value, string message)
        {
            Token token = peek();
            if (token.tokenType == TokenType.SEPERATOR && (token as SeperatorToken).Value == value) return advance();
            throw error(peek(), message);
        }

        private Expression primary()
        {
        
            if (matchKeyword(new string[] {"false"})) return new BoolExpression(false);
            if (matchKeyword(new string[] { "true" })) return new BoolExpression(true);
            if (matchKeyword(new string[] { "null" })) return new NullExpression();

            if (peek().tokenType == TokenType.NUMBER)
            {
                Token token = advance();
                NumberToken numberToken = token as NumberToken;
                return new NumberExpression(numberToken.numberType, numberToken.Value); 
            }

            if (check(TokenType.IDENTIFIER))
            {
                Token first = advance();
                Expression expr = new VariableExpression((first as IdentifierToken).Value);

         
                if (check(TokenType.SEPERATOR) && (peek() as SeperatorToken).Value == "::")
                {
                    advance(); 
                    Token methodToken = consume(TokenType.IDENTIFIER, "Expect method name after '::'");
                    expr = new StaticCallExpression((first as IdentifierToken).Value, (methodToken as IdentifierToken).Value);

                    if (check(TokenType.SEPERATOR) && (peek() as SeperatorToken).Value == "(")
                    {
                        advance(); 
                        List<Expression> args = new List<Expression>();
                        if (!(check(TokenType.SEPERATOR) && (peek() as SeperatorToken).Value == ")"))
                        {
                            do
                            {
                                args.Add(equality());
                            } while (matchSeperator(new string[] { "," }));
                        }
                        consumeSeperator(")", "Expect ')' after arguments.");
                        (expr as StaticCallExpression).Arguments = args;
                    }

                    return expr;
                }

    
                if (check(TokenType.SEPERATOR) && (peek() as SeperatorToken).Value == "(")
                    expr = finishCall(expr);

                while (check(TokenType.SEPERATOR) && (peek() as SeperatorToken).Value == ".")
                {
                    advance();
                    Token field = consume(TokenType.IDENTIFIER, "Expect field name after '.'");
                    expr = new GetExpression(expr, (field as IdentifierToken).Value);
                }

                return expr;
            }
            if (peek().tokenType==TokenType.STRING)
            {
                Token token = advance();
                StringToken stringToken = token as StringToken;
                return new StringExpression(stringToken.Value);
            }
            if (peek().tokenType == TokenType.SEPERATOR)
            {
                SeperatorToken token = (SeperatorToken)advance();

                if (token.Value == "(")
                {
                    Expression expr = equality();
                    consumeSeperator(")", "Expect ')' after expression.");
                    return new GroupingExpression(expr);
                }
                else if (token.Value == "[")
                {
                    List<Expression> elements = new List<Expression>();

                    if (!(check(TokenType.SEPERATOR) && (peek() as SeperatorToken).Value == "]"))
                    {
                        do
                        {
                            elements.Add(equality());
                        } while (matchSeperator(new string[] { "," }));
                    }

                    consumeSeperator("]", "Expect ']' after array elements.");

                    return new ArrayExpression(elements);
                }



            }
      
            throw error(peek(), "Expect expression.");
        }

        private Expression finishCall(Expression callee)
        {
            while (true)
            {
                if (check(TokenType.SEPERATOR) && (peek() as SeperatorToken).Value == "[")
                {
                    advance();
                    Expression index = equality();
                    consumeSeperator("]", "Expect ']' after index expression.");
                    callee = new IndexExpression(callee, index);
                }
                else if (check(TokenType.SEPERATOR) && (peek() as SeperatorToken).Value == "(")
                {
                    advance(); 
                    List<Expression> args = new List<Expression>();

                    if (!(check(TokenType.SEPERATOR) && (peek() as SeperatorToken).Value == ")"))
                    {
                        do
                        {
                            args.Add(equality());
                        } while (matchSeperator(new string[] { "," }));
                    }

                    consumeSeperator(")", "Expect ')' after arguments.");
                    callee = new CallExpression(callee, args);
                }
              

                else if (check(TokenType.SEPERATOR) && (peek() as SeperatorToken).Value == ".")
                {
                    advance();
                    Token nameToken = consume(TokenType.IDENTIFIER, "Expect property name after '.'");
                    callee = new GetExpression(callee, (nameToken as IdentifierToken).Value);
                }
                else
                {
                    break;
                }
            }

            return callee;
        }


        private Expression call()
        {
            Expression expr = primary();
            
            while (true)
            {
             
                string sep = null;
                if (check(TokenType.SEPERATOR))
                    sep = (peek() as SeperatorToken).Value;

                if (sep == "(" || sep == "[" || sep == ".")
                {
                    expr = finishCall(expr);
                }
                else
                {
                    break;
                }
            }

            return expr;
        }


        private Expression unary()
        {
            if (matchOperator(new string[] { "!", "-" }))
            {
                Token op = previous();
                Expression right = unary();
                return new UnaryExpression(op, right);
            }

            return call();
        }

        private Expression factor()
        {
            Expression expr = unary();

            while (matchOperator(new string[] { "/", "*" }))
            {
                Token op = previous();
                Expression right = unary();
                expr = new BinaryExpression(expr, op, right);
            }

            return expr;
        }

        private Expression term()
        {
            Expression expr = factor();

            while (matchOperator(new string[] { "+","-" }))
            {
                Token op = previous();
                Expression right = factor();
                expr = new BinaryExpression(expr, op, right);
            }

            return expr;
        }

        private Expression comparison()
        {
            Expression expr = term();

            while (matchOperator(new string[] { ">=", ">","<","<=" }))
            {
                Token op = previous();
                Expression right = term();
                expr = new BinaryExpression(expr, op, right);
            }

            return expr;
        }

        private Expression equality()
        {
            Expression expr = comparison();

            while (matchOperator(new string[] { "!=", "==" }))
            {
                Token op = previous();
                Expression right = comparison();
                expr = new BinaryExpression(expr, op, right);
            }

            return expr;
        }
    }
}
