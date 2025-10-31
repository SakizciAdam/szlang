using System;
using System.Collections.Generic;
using System.Text;

namespace SZLang.Lang.Parse
{
    public class AstPrinter
    {
      
        public string Print(Expression expr)
        {
            if (expr == null)
                return "(null)";
            var sb = new StringBuilder();
            PrintExpr(expr, sb, "", true);
            return sb.ToString();
        }


        public string Print(Statement stmt)
        {
            var sb = new StringBuilder();
            PrintStmt(stmt, sb, "", true);
            return sb.ToString();
        }

     
        public string Print(List<Statement> statements)
        {
            var sb = new StringBuilder();
            for (int i = 0; i < statements.Count; i++)
            {
                bool isLast = i == statements.Count - 1;
                PrintStmt(statements[i], sb, "", isLast);
            }
            return sb.ToString();
        }

        private void PrintStmt(Statement stmt, StringBuilder sb, string indent, bool isLast)
        {
            if (stmt == null)
            {
                sb.Append(indent).Append("(null)\n");
                return;
            }

            string marker = isLast ? "└── " : "├── ";
            sb.Append(indent).Append(marker);

            switch (stmt)
            {
                case VarStatement v:
                    sb.AppendLine($"VarStatement (name = {v.Name})");
                    if (v.Initializer != null)
                    {
                        string nextIndent = indent + (isLast ? "    " : "│   ");
                        sb.AppendLine($"{nextIndent}├── Initializer:");
                        PrintExpr(v.Initializer, sb, nextIndent + "│   ", true);
                    }
                    break;
                case ReturnStatement r:
                    sb.AppendLine("ReturnStatement");
                    if (r.Value != null)
                    {
                        string nextIndent = indent + (isLast ? "    " : "│   ");
                        sb.AppendLine($"{nextIndent}└── Value:");
                        PrintExpr(r.Value, sb, nextIndent + "    ", true);
                    }
                    break;
                case BreakStatement _:
                    sb.AppendLine("BreakStatement");
                    break;
                case ContinueStatement _:
                    sb.AppendLine("ContinueStatement");
                    break;
                case ForStatement f:
                    sb.AppendLine("ForStatement");
                    if (f.Initializer != null)
                    {
                        sb.Append(indent + (isLast ? "    " : "│   "));
                        sb.AppendLine("Initializer:");
                        PrintStmt(f.Initializer, sb, indent + (isLast ? "    " : "│   ") + "    ", true);
                    }
                    if (f.Condition != null)
                    {
                        sb.Append(indent + (isLast ? "    " : "│   "));
                        sb.AppendLine("Condition:");
                        PrintExpr(f.Condition, sb, indent + (isLast ? "    " : "│   ") + "    ", true);
                    }
                    if (f.Increment != null)
                    {
                        sb.Append(indent + (isLast ? "    " : "│   "));
                        sb.AppendLine("Increment:");
                        PrintExpr(f.Increment, sb, indent + (isLast ? "    " : "│   ") + "    ", true);
                    }
                    sb.Append(indent + (isLast ? "    " : "│   "));
                    sb.AppendLine("Body:");
                    for (int j = 0; j < f.Body.Count; j++)
                        PrintStmt(f.Body[j], sb, indent + (isLast ? "    " : "│   ") + "    ", j == f.Body.Count - 1);
                    break;
              
                case IfStatement i:
                    sb.AppendLine("IfStatement");
                    string condIndent = indent + (isLast ? "    " : "│   ");
                    sb.AppendLine($"{condIndent}├── Condition:");
                    PrintExpr(i.Condition, sb, condIndent + "│   ", true);

                    sb.AppendLine($"{condIndent}└── Then:");
                    for (int j = 0; j < i.ThenBranch.Count; j++)
                        PrintStmt(i.ThenBranch[j], sb, condIndent + "    ", j == i.ThenBranch.Count - 1);

                    if (i.ElseBranch != null && i.ElseBranch.Count > 0)
                    {
                        sb.AppendLine($"{condIndent}└── Else:");
                        for (int j = 0; j < i.ElseBranch.Count; j++)
                            PrintStmt(i.ElseBranch[j], sb, condIndent + "    ", j == i.ElseBranch.Count - 1);
                    }
                    break;
                case WhileStatement w:
                    sb.AppendLine("WhileStatement");

                    string whileIndent = indent + (isLast ? "    " : "│   ");

                    sb.AppendLine($"{whileIndent}├── Condition:");
                    PrintExpr(w.Condition, sb, whileIndent + "│   ", true);

                    sb.AppendLine($"{whileIndent}└── Body:");
                    for (int i = 0; i < w.Body.Count; i++)
                    {
                        bool lastBodyStmt = i == w.Body.Count - 1;
                        PrintStmt(w.Body[i], sb, whileIndent + "    ", lastBodyStmt);
                    }
                    break;
                case FunctionStatement f:
                    sb.AppendLine($"FunctionStatement (name = {f.Name})");


                    sb.Append(indent + (isLast ? "    " : "│   "));
                    sb.AppendLine("Parameters:");
                    for (int i = 0; i < f.Parameters.Count; i++)
                    {
                        var param = f.Parameters[i];
                        bool lastParam = i == f.Parameters.Count - 1;
                        sb.Append(indent + (isLast ? "    " : "│   ") + (lastParam ? "└── " : "├── "));
                        sb.AppendLine($"{param.Name} : {param.TypeName}");
                    }


                    sb.Append(indent + (isLast ? "    " : "│   "));
                    sb.AppendLine("Body:");
                    for (int i = 0; i < f.Body.Count; i++)
                    {
                        PrintStmt(f.Body[i], sb, indent + (isLast ? "    " : "│   ") + "    ", i == f.Body.Count - 1);
                    }
                    break;
                case StructMethodStatement sm:
                    sb.AppendLine($"StructMethodStatement ({sm.StructName}::{sm.Method.Name})");

                    sb.Append(indent + (isLast ? "    " : "│   "));
                    sb.AppendLine("Parameters:");
                    for (int i = 0; i < sm.Method.Parameters.Count; i++)
                    {
                        var param = sm.Method.Parameters[i];
                        bool lastParam = i == sm.Method.Parameters.Count - 1;
                        sb.Append(indent + (isLast ? "    " : "│   ") + (lastParam ? "└── " : "├── "));
                        sb.AppendLine($"{param.Name} : {param.TypeName}");
                    }

                    sb.Append(indent + (isLast ? "    " : "│   "));
                    sb.AppendLine("Body:");
                    for (int i = 0; i < sm.Method.Body.Count; i++)
                    {
                        PrintStmt(sm.Method.Body[i], sb, indent + (isLast ? "    " : "│   ") + "    ", i == sm.Method.Body.Count - 1);
                    }
                    break;
                case DefStatement defStatement:
                    sb.AppendLine($"DefStatement (name = {defStatement.Name})");

                    sb.Append(indent + (isLast ? "    " : "│   "));
                    sb.AppendLine("Body:");
                    for (int i = 0; i < defStatement.Body.Count; i++)
                    {
                        PrintStmt(defStatement.Body[i], sb, indent + (isLast ? "    " : "│   ") + "    ", i == defStatement.Body.Count - 1);
                    }
                    break;
                case NotDefStatement nd:
                    sb.AppendLine($"NotDefStatement (name = {nd.Name})");

                    sb.Append(indent + (isLast ? "    " : "│   "));
                    sb.AppendLine("Body:");
                    for (int i = 0; i < nd.Body.Count; i++)
                    {
                        PrintStmt(nd.Body[i], sb, indent + (isLast ? "    " : "│   ") + "    ", i == nd.Body.Count - 1);
                    }
                    break;
                case StructStatement ss:
                    sb.AppendLine($"StructStatement (name = {ss.Name})");
                    sb.Append(indent + (isLast ? "    " : "│   "));
                    sb.AppendLine("Fields:");
                    for (int i = 0; i < ss.Fields.Count; i++)
                    {
                        var field = ss.Fields[i];
                        bool lastField = i == ss.Fields.Count - 1;
                        sb.Append(indent + (isLast ? "    " : "│   ") + (lastField ? "└── " : "├── "));
                        sb.AppendLine($"{field.Name} : {field.TypeName}");
                    }
                    break;
                case ExpressionStatement e:
                    sb.AppendLine("ExpressionStatement");
                    PrintExpr(e.Expression, sb, indent + (isLast ? "    " : "│   "), true);
                    break;

                default:
                    sb.AppendLine($"UnknownStatement ({stmt.GetType().Name})");
                    break;
            }
        }

        private void PrintExpr(Expression expr, StringBuilder sb, string indent, bool isLast)
        {
            if (expr == null)
            {
                sb.Append(indent).Append("(null)\n");
                return;
            }

            string marker = isLast ? "└── " : "├── ";
            sb.Append(indent).Append(marker);

            switch (expr)
            {
                case BinaryExpression b:
                    sb.AppendLine($"BinaryExpression ({GetOpString(b.oper)})");
                    string nextIndentB = indent + (isLast ? "    " : "│   ");
                    PrintExpr(b.left, sb, nextIndentB, false);
                    PrintExpr(b.right, sb, nextIndentB, true);
                    break;
                case AssignmentExpression ae:
                    sb.AppendLine("AssignmentExpression");

                    string nextIndent = indent + (isLast ? "    " : "│   ");

                    sb.AppendLine(nextIndent + "└── Target:");
                    PrintExpr(ae.Name, sb, nextIndent + "    ", true);

                    sb.AppendLine(nextIndent + "└── Value:");
                    PrintExpr(ae.Value, sb, nextIndent + "    ", true);
                    break;
                case UnaryExpression u:
                    sb.AppendLine($"UnaryExpression ({GetOpString(u.operatorSymbol)})");
                    PrintExpr(u.right, sb, indent + (isLast ? "    " : "│   "), true);
                    break;
                case GetExpression g:
                    sb.AppendLine($"GetExpression (field = {g.fieldName})");
                    string nextIndentG = indent + (isLast ? "    " : "│   ");
                    sb.AppendLine($"{nextIndentG}└── Object:");
                    PrintExpr(g.obj, sb, nextIndentG + "    ", true);
                    break;

                case BoolExpression b:
                    sb.AppendLine($"BoolExpression {b.value}");
                    break;
               
                case NullExpression:
                    sb.AppendLine("NullExpression");
                    break;

                case NumberExpression n:
                    sb.AppendLine($"NumberExpression {n.value}");
                    break;
                case StaticCallExpression sc:
                    sb.AppendLine($"StaticCallExpression ({sc.StructName}::{sc.MethodName})");
                    string nextIndentSC = indent + (isLast ? "    " : "│   ");
                    for (int i = 0; i < sc.Arguments.Count; i++)
                    {
                        bool lastArg = i == sc.Arguments.Count - 1;
                        sb.AppendLine($"{nextIndentSC}├── Argument:");
                        PrintExpr(sc.Arguments[i], sb, nextIndentSC + "│   ", lastArg);
                    }
                    break;
                case StringExpression s:
                    sb.AppendLine($"StringExpression \"{s.unescape()}\"");
                    break;

                case VariableExpression v:
                    sb.AppendLine($"VariableExpression \"{v.name}\"");
                    break;

                case GroupingExpression g:
                    sb.AppendLine("GroupingExpression");
                    PrintExpr(g.expression, sb, indent + (isLast ? "    " : "│   "), true);
                    break;
                case CallExpression c:
                    sb.AppendLine("CallExpression");
                    PrintExpr(c.callee, sb, indent + (isLast ? "    " : "│   "), false);
                    for (int i = 0; i < c.arguments.Count; i++)
                    {
                        bool lastArg = i == c.arguments.Count - 1;
                        sb.AppendLine($"{indent + (isLast ? "    " : "│   ")}├── Argument:");
                        PrintExpr(c.arguments[i], sb, indent + (isLast ? "    " : "│   ") + "│   ", lastArg);
                    }
                    break;
                
                default:
                    sb.AppendLine($"UnknownExpression ({expr.GetType().Name})");
                    break;
            }
        }

        private string GetOpString(Token op)
        {
            if (op is OperatorToken o) return o.Value;
            if (op is KeywordToken k) return k.Value;
            return op?.ToString() ?? "?";
        }
    }
}
