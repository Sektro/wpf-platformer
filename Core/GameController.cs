using _2DPlatformer.GameElements;
using _2DPlatformer.Rendering;
using System;
using System.Collections.Generic;
using System.Text;

namespace _2DPlatformer.Core
{
    class GameController
    {
        private Game game;
        private Renderer renderer;
        public GameController(Renderer renderer) 
        { 
            this.renderer = renderer;
            game = new Game();
        }
    }
}
