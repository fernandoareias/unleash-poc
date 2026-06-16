public interface IRule
{
    bool Matches(Context ctx);
    void Execute(Context ctx);
}
