namespace Game.Gameplay.GrillBoard
{
    using System.Collections.Generic;

    public class GrillBoardRegistry : SingletonObject<GrillBoardRegistry>
    {
        private readonly Dictionary<string, GrillBoardController> _grillBoards = new Dictionary<string, GrillBoardController>();

        public void Register(string grillBoardId, GrillBoardController controller)
        {
            if (string.IsNullOrEmpty(grillBoardId)) return;
            
            _grillBoards[grillBoardId] = controller;
        }

        public void Unregister(string grillBoardId)
        {
            if (string.IsNullOrEmpty(grillBoardId)) return;
            
            _grillBoards.Remove(grillBoardId);
        }

        public GrillBoardController Get(string grillBoardId)
        {
            if (string.IsNullOrEmpty(grillBoardId)) return null;
            
            return _grillBoards.GetValueOrDefault(grillBoardId);
        }

        public void Clear()
        {
            _grillBoards.Clear();
        }
    }
}

