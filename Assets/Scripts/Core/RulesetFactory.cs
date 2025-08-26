using System;
using System.Collections.Generic;
using KCGT.Core.Rulesets;

namespace KCGT.Core
{
    public class RulesetFactory
    {
        private readonly Dictionary<string, Func<CubeTowerModel, Ruleset>> _rulesetFuncs = new();

        public RulesetFactory()
        {
            Register("free", model => new FreeRuleset(model));
            // Для примера: на втором уровне можно бы было только использовать кубы одного цвета.
            Register("same_color", model => new SameColorRuleset(model));
        }

        public Ruleset CreateRuleset(string rulesetName, CubeTowerModel model)
        {
            return _rulesetFuncs[rulesetName](model);
        }

        private void Register(string levelName, Func<CubeTowerModel, Ruleset> rulesetFunc)
        {
            _rulesetFuncs.Add(levelName, rulesetFunc);
        }
    }
}