using System;
using System.Collections.Generic;
using System.Text;

namespace Assets.GameFidgets
{
    internal interface IGameClickableObject
    {
        public void OnPressed();

        public void OnReleased();
    }
}
