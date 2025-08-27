namespace KCGT.Game
{
    /// <summary>
    /// Класс для доступа к различным контроллерам игры, вроде контроллера уровней.
    /// </summary>
    public class GameController
    {
        public LevelController levels { get; }
        public CubeDragController drag { get; }
        public HintController hints { get; }
        public ActionCubesController action { get; }

        public GameController()
        {
            levels = new(this);
            drag = new(this);
            hints = new();
            action = new();
        }
    }
}