using System;
using System.Collections.Generic;
using SZLang.Lang.Interpret;
using SZLang.Lang.Parse;

namespace SZLang.Lang
{
    public class Interpreter
    {
        public Environment Globals { get; private set; }
        private Environment env;

        public Interpreter()
        {
            Globals = new Environment();
            env = Globals;

            Globals.Define("include", new FunctionValue(args =>
            {
                if (args.Count != 1)
                    throw new Exception("include() expects 1 arguments");
                if (args[0].TypeName != "string")
                    throw new Exception("include() argument must be a string");
                string path = (args[0] as StringValue).Value;

                if (!System.IO.File.Exists(path))
                    throw new Exception($"File not found: {path}");

                string code = System.IO.File.ReadAllText(path);


                var lexer = new Lexer(code);
                var tokens = lexer.readTokens();

                var parser = new Parser(tokens);
                var statements = parser.parse();


                foreach (var stmt in statements)
                    Execute(stmt);

                return new NullValue();
            }));
            Utils.Builtins.AddBuiltinFunctions(Globals);
        }

        public void Interpret(List<Statement> statements)
        {
            try
            {
                foreach (var stmt in statements)
                    Execute(stmt);
            }
            catch (ReturnValue rv)
            {
              
              
            }

        }

        private void Execute(Statement stmt)
        {
            switch (stmt)
            {
                case VarStatement v:
                    var value = v.Initializer != null ? Evaluate(v.Initializer) : new NullValue();
                    if (v.ConstVal)
                        value.ConstValue=true;
                    env.Define(v.Name, value);
                    
                    break;

                case ExpressionStatement e:
                    Evaluate(e.Expression);
                    break;
                case ContinueStatement _:
                    throw new ContinueException();
                case BreakStatement _:
                    throw new BreakException();
                case FunctionStatement f:
                    var func = new FunctionValue(f.Name, f.Parameters, f.Body, env);
                    env.Define(f.Name, func);
                    break;
                case StructMethodStatement sm:
                    {
                        if (!env.Structs.ContainsKey(sm.StructName))
                            throw new Exception($"Struct '{sm.StructName}' not defined.");

                        env.Structs[sm.StructName].AddMethod(sm.Method);
                        break;
                    }

                case StructStatement s: 
                    if(env.Structs.ContainsKey(s.Name))
                        throw new Exception($"Struct '{s.Name}' is already defined.");
                    env.Structs[s.Name] = s;
                    Globals.Define(s.Name, new FunctionValue(args =>
                    {
                        ObjectValue obj = new ObjectValue(s.Name) { StructDef = s };
                        for (int i = 0; i < s.Fields.Count; i++)
                        {
                            var fieldName = s.Fields[i].Name;
                            obj.Fields[fieldName] = args[i];
                        }
                        return obj;
                    }));
                    break;
                case ReturnStatement r:
                    Value returnValue = r.Value != null ? Evaluate(r.Value) : new NullValue();
                    throw new ReturnValue(returnValue);
                case ForStatement f:
                    {
                        Environment loopEnv = new Environment(env);
                        Environment previous = env;
                        env = loopEnv;

                        if (f.Initializer != null)
                            Execute(f.Initializer);

                        while (true)
                        {
                            if (f.Condition != null)
                            {
                                Value cond = Evaluate(f.Condition);
                                if (!(cond is BoolValue bv))
                                    throw new Exception("For loop condition must be a boolean");
                                if (!bv.Value) break;
                            }

                            try
                            {
                                foreach (var s in f.Body)
                                    Execute(s);
                            }
                            catch (ContinueException)
                            {
                        
                                if (f.Increment != null)
                                    Evaluate(f.Increment);
                                continue;
                            }
                            catch (BreakException)
                            {
                                break;
                            }

                            if (f.Increment != null)
                                Evaluate(f.Increment);
                        }

                        env = previous;
                        break;
                    }
                case DefStatement nd:
                    if (env.Exists(nd.Name))
                    {

                        foreach (var sss in nd.Body)
                            Execute(sss);
                    }
                    break;
                case NotDefStatement nd:
                    if (!env.Exists(nd.Name))
                    {
            
                        foreach (var sss in nd.Body)
                            Execute(sss);
                    }
                    break;

                case WhileStatement ws:
                    var cd = Evaluate(ws.Condition) as BoolValue;
                    if (cd == null)
                        throw new Exception("While condition must be a boolean.");
                    while (cd.Value)
                    {
                        try
                        {
                            foreach (var s in ws.Body)
                                Execute(s);
                        }
                        catch (ContinueException)
                        {
                         
                            cd = Evaluate(ws.Condition) as BoolValue;
                            continue;
                        }
                        catch (BreakException)
                        {
                            break;
                        }
                        cd = Evaluate(ws.Condition) as BoolValue;
                        if (cd == null)
                            throw new Exception("While condition must be a boolean.");
                    }
                    break;

                case IfStatement ifStmt:
                    var condValue = Evaluate(ifStmt.Condition) as BoolValue;
                    if (condValue == null)
                        throw new Exception("If condition must be a boolean.");

                    if (condValue.Value)
                    {
                        foreach (var s in ifStmt.ThenBranch)
                            Execute(s);
                    }
                    else if (ifStmt.ElseBranch != null)
                    {
                        foreach (var s in ifStmt.ElseBranch)
                            Execute(s);
                    }
                    break;
                default:
                    throw new Exception($"Unknown statement type: {stmt.GetType().Name}");
            }
        }
        private void ExecuteBlock(List<Statement> statements, Environment blockEnv)
        {
            Environment previous = env;
            env = blockEnv;
            try
            {
                foreach (var stmt in statements)
                    Execute(stmt);
            }
            finally
            {
                env = previous;
            }
        }
        private Value Evaluate(Expression expr)
        {
            switch (expr)
            {
                case NumberExpression n:
                    return new NumberValue(n.value,n.numberType);

                case StringExpression s:
                    return new StringValue(s.value);

                case BoolExpression b:
                    return new BoolValue(b.value);

                case NullExpression:
                    return new NullValue();

                case VariableExpression v:
                    return env.Get(v.name);

                case GroupingExpression g:
                    return Evaluate(g.expression);

                case UnaryExpression u:
                    return EvaluateUnary(u);
                case ArrayExpression arrExpr:
                    {
                        List<Value> values = new List<Value>();
                        foreach (var elem in arrExpr.Elements)
                            values.Add(Evaluate(elem));
                        return new ArrayValue(values);
                    }
                case IndexExpression idx:
                    {
                        var array = Evaluate(idx.Array);
                        var index = Evaluate(idx.Index);

                        if (!(index is NumberValue num))
                            throw new Exception("Index must be a number not a "+index.TypeName);

                        int i = (int)num.Value;

                        if (array is ArrayValue arr) 
                        {
                            if (i < 0 || i >= arr.Elements.Count)
                                throw new Exception("Array index out of bounds.");
                            return arr.Elements[i];
                        }
                        else if (array is StringValue str) 
                        {
                            if (i < 0 || i >= str.Value.Length)
                                throw new Exception("String index out of bounds.");
                            return new StringValue(str.Value[i].ToString());
                        }
                        else
                            throw new Exception("Can only index arrays or strings.");
                    }

                case BinaryExpression b:
                    return EvaluateBinary(b);
                case GetExpression g:
                    {
                        Value obj = Evaluate(g.obj);
                        if (obj is ObjectValue ov)
                        {
                            if (!ov.Fields.ContainsKey(g.fieldName))
                                throw new Exception($"Struct '{ov.TypeName}' has no field '{g.fieldName}'");
                            return ov.Fields[g.fieldName];
                        }
                        throw new Exception("Only structs have fields.");
                    }

                case CallExpression c:
                    if (c.callee is VariableExpression ve && env.Structs.ContainsKey(ve.name))
                    {
                        StructStatement structDef = env.Structs[ve.name];
       
                        ObjectValue obj = new ObjectValue(structDef.Name)
                        {
                            StructDef = structDef  
                        };
                        for (int i = 0; i < structDef.Fields.Count; i++)
                        {
                            var fieldName = structDef.Fields[i].Name;
                            obj.Fields[fieldName] = Evaluate(c.arguments[i]);
                        }

                        return obj;
                    }
                    if (c.callee is GetExpression getExpr)
                    {
                        Value objVal = Evaluate(getExpr.obj);

                        if (objVal is ObjectValue objInstance)
                        {
                            string methodName = getExpr.fieldName;

                            var method = objInstance.StructDef.Methods.Find(m => m.Name == methodName);
                            if (method == null)
                                throw new Exception($"Struct '{objInstance.TypeName}' has no method '{methodName}'");

                 
                            List<Value> args = new List<Value> { objInstance };
                        
                            args.AddRange(c.arguments.ConvertAll(Evaluate));
                            
                            return ExecuteFunction(method, args);
                        }

                        throw new Exception("Can only call methods on struct instances.");
                    }

                    return ExecuteCall(c);
                case StaticCallExpression sc:
                    {
                      
                        if (!env.Structs.ContainsKey(sc.StructName))
                            throw new Exception($"Struct '{sc.StructName}' not defined.");

                        StructStatement structDef = env.Structs[sc.StructName];

                   
                        var method = structDef.Methods.Find(m => m.Name == sc.MethodName && m.Static);
                        if (method == null)
                            throw new Exception($"Struct '{sc.StructName}' has no static method '{sc.MethodName}'");

    
                        List<Value> args = sc.Arguments.ConvertAll(Evaluate);

                        return ExecuteFunction(method, args);
                    }


                case SetIndexExpression s:
                    {
                        var targetExpr = s.Array; 
                        var target = Evaluate(targetExpr);
                        var index = Evaluate(s.Index);
                        var value = Evaluate(s.Value);

                        if (!(index is NumberValue num))
                            throw new Exception("Index must be a number.");

                        int i = (int)num.Value;

                        if (target is ArrayValue arr)
                        {
                            if (i < 0 || i >= arr.Elements.Count)
                                throw new Exception("Array index out of bounds.");
                            arr.Elements[i] = value;
                            return value;
                        }
                        else if (target is StringValue str)
                        {
                            if (i < 0 || i >= str.Value.Length)
                                throw new Exception("String index out of bounds.");
                            if (!(value is StringValue valStr) || valStr.Value.Length != 1)
                                throw new Exception("String index assignment must be a single character.");

                            string newStr = str.Value.Substring(0, i) + valStr.Value + str.Value.Substring(i + 1);
                            var newStringValue = new StringValue(newStr);

            
                            if (targetExpr is VariableExpression veve)
                            {
                                env.Assign(veve.name, newStringValue);
                            }
                            else if (targetExpr is GetExpression ge)
                            {
                                var objVal = Evaluate(ge.obj);
                                if (objVal is ObjectValue ov)
                                {
                                    ov.Fields[ge.fieldName] = newStringValue;
                                }
                                else
                                    throw new Exception("Can only assign to fields of a struct.");
                            }
                            else
                            {
                                throw new Exception("Invalid target for SetIndexExpression");
                            }

                            return newStringValue;
                        }
                        else
                        {
                            throw new Exception("Can only index arrays or strings.");
                        }
                    }


                case AssignmentExpression a:
                    {
                     
                        if (a.Name is VariableExpression ver)
                        {
                            var val = Evaluate(a.Value);
                           
                            env.Assign(ver.name, val);
                            return val;
                        }
                        

                        if (a.Name is GetExpression ge)
                        {
                            Value objVal = Evaluate(ge.obj);
                            if (objVal is ObjectValue ov)
                            {
                                var val = Evaluate(a.Value);
                  
                                if (!ov.Fields.ContainsKey(ge.fieldName))
                                    throw new Exception($"Struct '{ov.TypeName}' has no field '{ge.fieldName}'");
                                if(ov.ConstValue)
                                    throw new Exception("Cannot assign to a constant struct instance.");
                                ov.Fields[ge.fieldName] = val;
                                return val;
                            }

                            throw new Exception("Can only assign to fields of a struct.");
                        }

                        throw new Exception("Invalid assignment target.");
                    }
                default:
                    throw new Exception($"Unknown expression type: {expr.GetType().Name}");
            }
        }

        private Value EvaluateUnary(UnaryExpression u)
        {
            var right = Evaluate(u.right);

            switch ((u.operatorSymbol as OperatorToken).Value)
            {
                case "!":
                    return new BoolValue(!(right as BoolValue).Value);
                case "-":
                    {
                        if (right is NumberValue nr)
                        {
                            double val = nr.ToDouble();
                            object neg = nr.NumType switch
                            {
                                NumberType.INTEGER => (int)(-val),
                                NumberType.LONG => (long)(-val),
                                NumberType.FLOAT => (float)(-val),
                                NumberType.DOUBLE => -val,
                                _ => -val
                            };
                            return new NumberValue(neg, nr.NumType);
                        }
                        throw new Exception($"Unknown unary operator: {u.operatorSymbol}");
                      
                    }
                    
                default:
                    throw new Exception($"Unknown unary operator: {u.operatorSymbol}");
            }
        }

        private Value EvaluateBinary(BinaryExpression b)
        {
            var left = Evaluate(b.left);
            var right = Evaluate(b.right);
            string op = (b.oper as OperatorToken).Value;

            NumberType resultType(NumberValue a, NumberValue b) =>
                a.NumType == NumberType.FLOAT || b.NumType == NumberType.FLOAT
                    ? NumberType.FLOAT
                    : NumberType.INTEGER;

            switch (op)
            {
                case "&&":
                    if (!(left is BoolValue lb))
                        throw new Exception("Left operand of && must be boolean");
                    if (!lb.Value) return new BoolValue(false); 
                    if (!(right is BoolValue rb))
                        throw new Exception("Right operand of && must be boolean");
                    return new BoolValue(rb.Value);

                case "||":
                    if (!(left is BoolValue lb2))
                        throw new Exception("Left operand of || must be boolean");
                    if (lb2.Value) return new BoolValue(true); 
                    if (!(right is BoolValue rb2))
                        throw new Exception("Right operand of || must be boolean");
                    return new BoolValue(rb2.Value);
                case "+":
                case "-":
                case "*":
                case "/":
                    if (left is NumberValue ln && right is NumberValue rn)
                    {
           
                        NumberType rType=NumberType.INTEGER;
                        object lval = ln.Value;
                        object rval = rn.Value;

                        if (ln.NumType == NumberType.DOUBLE || rn.NumType == NumberType.DOUBLE)
                        {
                            rType = NumberType.DOUBLE;
                            double l = Convert.ToDouble(lval);
                            double r = Convert.ToDouble(rval);
                            object result = op switch
                            {
                                "+" => l + r,
                                "-" => l - r,
                                "*" => l * r,
                                "/" => l / r,
                                _ => throw new Exception("Unknown operator")
                            };
                            return new NumberValue(result, rType);
                        }
                        else if (ln.NumType == NumberType.LONG || rn.NumType == NumberType.LONG)
                        {
                            rType = NumberType.LONG;
                            long l = Convert.ToInt64(lval);
                            long r = Convert.ToInt64(rval);
                            object result = op switch
                            {
                                "+" => l + r,
                                "-" => l - r,
                                "*" => l * r,
                                "/" => l / r,
                                _ => throw new Exception("Unknown operator")
                            };
                            return new NumberValue(result, rType);
                        }
                        else
                        {
                           
                            rType = NumberType.INTEGER;
                            int l = Convert.ToInt32(lval);
                            int r = Convert.ToInt32(rval);
                            object result = op switch
                            {
                                "+" => l + r,
                                "-" => l - r,
                                "*" => l * r,
                                "/" => l / r,
                                _ => throw new Exception("Unknown operator")
                            };
                            return new NumberValue(result, rType);
                        }
                    }

                    if(left is StringValue ls0 && right is NumberValue rs0)
                    {
                        if(rs0.NumType != NumberType.INTEGER)
                            throw new Exception("String multiplication only supports integer times string.");
                        int times = (int)rs0.Value;

                        if (op == "*")
                        {
                            return new StringValue(string.Concat(System.Linq.Enumerable.Repeat(ls0.Value, times)));
                        }
                        else
                        {
                            throw new Exception("Invalid operands for " + op);
                        }
                    }
                    if (left is NumberValue rn0 && right is StringValue ln0)
                    {
                        if (rn0.NumType != NumberType.INTEGER)
                            throw new Exception("String multiplication only supports integer times string.");
                        int times = (int)rn0.Value;

                        if (op == "*")
                        {
                            return new StringValue(string.Concat(System.Linq.Enumerable.Repeat(ln0.Value, times)));
                        }
                        else
                        {
                            throw new Exception("Invalid operands for " + op);
                        }
                    }

                    if (left is StringValue ls && right is StringValue rs)
                        return new StringValue(ls.Value + rs.Value);
                    if (left is StringValue ls2 && right is NumberValue rn2)
                        return new StringValue(ls2.Value + rn2.Value.ToString());
                    if (left is NumberValue ln2 && right is StringValue rs2)
                        return new StringValue(ln2.Value.ToString() + rs2.Value);

                    throw new Exception("Invalid operands for " + op);

                case "==":
                    return new BoolValue(left.ToString() == right.ToString());
                case "!=":
                    return new BoolValue(left.ToString() != right.ToString());
                case ">":
                    return new BoolValue((left as NumberValue).ToDouble() > (right as NumberValue).ToDouble());
                case ">=":
                    return new BoolValue((left as NumberValue).ToDouble() >= (right as NumberValue).ToDouble());
                case "<":
                    return new BoolValue((left as NumberValue).ToDouble() < (right as NumberValue).ToDouble());
                case "<=":
                    return new BoolValue((left as NumberValue).ToDouble() <= (right as NumberValue).ToDouble());
                default:
                    throw new Exception($"Unknown binary operator: {op}");
            }
        }
        private Value ExecuteFunction(FunctionStatement method, List<Value> args)
        {
         
            Environment localEnv = new Environment(env);

            if (args.Count > 0 && args[0] is ObjectValue && !method.Static)
                localEnv.Define("self", args[0]);
            for (int i = 0; i < method.Parameters.Count; i++)
            {
                var param = method.Parameters[i];
                var paramName = param.Name;
                var argValue = args[i];
                if (param.TypeName != argValue.TypeName && param.TypeName != "any")
                    throw new Exception($"Argument '{param.Name}' expects type '{param.TypeName}' but got '{argValue.TypeName}'");
                localEnv.Define(param.Name, args[i]);
            }

         
            Environment previous = env;
            env = localEnv;

            try
            {
                foreach (var stmt in method.Body)
                    Execute(stmt);
            }
            catch (ReturnValue rv)
            {
                env = previous;
                return rv.Value;
            }

            env = previous;
            return new NullValue();
        }


        private Value ExecuteCall(CallExpression call)
        {
            var callee = Evaluate(call.callee);

            if (!(callee is FunctionValue func))
                throw new Exception("Can only call functions");


            if (func.NativeFunc != null)
                return func.NativeFunc(call.arguments.ConvertAll(Evaluate));

         
            Environment localEnv = new Environment(func.Closure);
            for (int i = 0; i < func.Parameters.Count; i++)
            {
                var param = func.Parameters[i];
                var paramName = param.Name;
                var argValue = Evaluate(call.arguments[i]);
        
                if (param.TypeName != argValue.TypeName && param.TypeName != "any")
                    throw new Exception($"Argument '{param.Name}' expects type '{param.TypeName}' but got '{argValue.TypeName}'");
                localEnv.Define(paramName, argValue);
            }

            Environment previous = env;
            env = localEnv;

            try
            {
                foreach (var stmt in func.Body)
                    Execute(stmt);
            }
            catch (ReturnValue rv)
            {
                env = previous; 
                return rv.Value;
            }

            env = previous;
            return new NullValue();
        }
    }
}
