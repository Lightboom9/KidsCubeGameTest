using KCGT.Game;

namespace KCGT.Core.Rulesets
{
    public class FreeRuleset : Ruleset
    {
        public FreeRuleset(CubeTowerModel model) : base(model) {
        }

        public override bool CanAddCube(CubeType cube)
        {
            return true;
        }
    }
}