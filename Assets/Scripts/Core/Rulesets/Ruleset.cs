using KCGT.Game;

namespace KCGT.Core.Rulesets
{
    /// <summary>
    /// Базовый класс для наборов правил для уровней.
    /// Отвечает за то, какие кубики можно добавлять.
    /// В дальнейшем также может содержать условия победы, и прочее.
    /// </summary>
    public abstract class Ruleset
    {
        protected CubeTowerModel _model;

        protected Ruleset(CubeTowerModel model)
        {
            _model = model;
        }

        public abstract bool CanAddCube(CubeType cube);
    }
}