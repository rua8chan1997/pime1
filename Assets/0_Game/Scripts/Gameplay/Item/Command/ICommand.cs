namespace Game.Gameplay.Item.Command
{
    using System;

    /// <summary>
    /// Interface cho command pattern - cho phép thực thi và hủy các hành động
    /// </summary>
    public interface ICommand
    {
        /// <summary>
        /// Thực thi command
        /// </summary>
        void Execute();

        /// <summary>
        /// Hủy command (undo)
        /// </summary>
        void Undo();
    }
}

