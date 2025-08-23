using KCGT.Data.Descriptions;
using UnityEngine;

namespace KCGT.Presenters.UI
{
    public class CubeScrollElementPresenter : BasePresenter
    {
        private readonly CubeDescription _cubeDescription;

        public Sprite cubeSprite => _cubeDescription.CubeSprite;

        public CubeScrollElementPresenter(CubeDescription cubeDescription)
        {
            _cubeDescription = cubeDescription;
        }
    }
}