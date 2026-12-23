using Bahchi.Ast;

namespace Bahchi.Semantics;

public abstract class AbstractPass : IAstVisitor
{
    public virtual void Visit(ProgramNode node)
    {
        foreach (FunctionDeclaration function in node.Functions)
        {
            function.Accept(this);
        }

        node.MainFunction.Accept(this);
    }

    public virtual void Visit(MainFunction node)
    {
        foreach (Statement statement in node.Body)
        {
            statement.Accept(this);
        }
    }

    public virtual void Visit(FunctionDeclaration node)
    {
        foreach (Statement statement in node.Body)
        {
            statement.Accept(this);
        }
    }

    public virtual void Visit(PrintStatement node)
    {
        node.Value.Accept(this);
    }

    public virtual void Visit(ExpressionStatement node)
    {
        node.Expression.Accept(this);
    }

    public virtual void Visit(VariableDeclaration node)
    {
        node.Initializer.Accept(this);
    }

    public virtual void Visit(AssignmentStatement node)
    {
        node.Value.Accept(this);
    }

    public virtual void Visit(ReturnStatement node)
    {
        if (node.Value != null)
        {
            node.Value.Accept(this);
        }
    }

    public virtual void Visit(BlockStatement node)
    {
        foreach (Statement statement in node.Statements)
        {
            statement.Accept(this);
        }
    }

    public virtual void Visit(IfStatement node)
    {
        node.Condition.Accept(this);
        node.ThenBranch.Accept(this);

        if (node.ElseBranch != null)
        {
            node.ElseBranch.Accept(this);
        }
    }

    public virtual void Visit(WhileStatement node)
    {
        node.Condition.Accept(this);
        node.Body.Accept(this);
    }

    public virtual void Visit(ForStatement node)
    {
        node.Initializer?.Accept(this);
        node.Condition?.Accept(this);
        node.Update?.Accept(this);
        node.Body.Accept(this);
    }

    public virtual void Visit(BreakStatement node)
    {
    }

    public virtual void Visit(BinaryExpression node)
    {
        node.Left.Accept(this);
        node.Right.Accept(this);
    }

    public virtual void Visit(UnaryExpression node)
    {
        node.Operand.Accept(this);
    }

    public virtual void Visit(AbsExpression node)
    {
        node.Argument.Accept(this);
    }

    public virtual void Visit(MinMaxExpression node)
    {
        foreach (Expression argument in node.Arguments)
        {
            argument.Accept(this);
        }
    }

    public virtual void Visit(FunctionCallExpression node)
    {
        foreach (Expression argument in node.Arguments)
        {
            argument.Accept(this);
        }
    }

    public virtual void Visit(NumericConversionExpression node)
    {
        node.Argument.Accept(this);
    }

    public virtual void Visit(IntLiteral node)
    {
    }

    public virtual void Visit(DoubleLiteral node)
    {
    }

    public virtual void Visit(BooleanLiteral node)
    {
    }

    public virtual void Visit(ReadExpression node)
    {
    }

    public virtual void Visit(VariableExpression node)
    {
    }
}