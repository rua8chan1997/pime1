
namespace Falcon.Helpers.Devkit
{
    public static class InitService
    {
        public static ExecState AllInitState { get; private set; } = ExecState.NotStarted;
    }
}