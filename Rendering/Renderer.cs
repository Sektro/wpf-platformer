using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace _2DPlatformer.Rendering
{
    class Renderer
    {
        private Canvas GameCanvas;
        public Renderer(Canvas GameCanvas)
        {
            this.GameCanvas = GameCanvas;
        }
    }
}
