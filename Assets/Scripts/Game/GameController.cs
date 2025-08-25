namespace KCGT.Game
{
    /// <summary>
    /// Класс для доступа к различным контроллерам игры, вроде контроллера уровней.
    /// </summary>
    public class GameController
    {
        public LevelController levels { get; }
        public CubeDragController drag { get; }

        public GameController()
        {
            levels = new LevelController();
            drag = new CubeDragController(this);
        }
    }
}