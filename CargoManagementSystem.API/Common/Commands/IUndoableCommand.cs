namespace CargoManagementSystem.API.Common.Commands
{
    public interface IUndoableCommand
    {
        Task ExecuteAsync();
        Task UndoAsync();
    }
}