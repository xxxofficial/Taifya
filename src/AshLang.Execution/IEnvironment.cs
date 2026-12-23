namespace AshLang.Execution;

public interface IEnvironment
{
    int ReadInt();

    double ReadDouble();

    void Print(int value);

    void Print(double value);

    void Print(bool value);
}