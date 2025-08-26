using KCGT.Game;

namespace KCGT.Core.Rulesets
{
    /// <summary>
    /// Для примера: набор правил для добавления кубов только одного цвета.
    /// </summary>
    public class SameColorRuleset : Ruleset
    {
        public SameColorRuleset(CubeTowerModel model) : base(model) {
        }

        public override bool CanAddCube(CubeType cube)
        {
            if (_model.currentCubes.Count == 0)
            {
                return true;
            }

            return _model.currentCubes[^1].Cube == cube;
        }
    }
}