namespace TsmReference
{
    public interface IProtocol
    {
        void Start();
        void Stop();

        event TEvent<bool> Connected;

        object GetConfig();
        void SetConfig(object cfg);
    }
}
