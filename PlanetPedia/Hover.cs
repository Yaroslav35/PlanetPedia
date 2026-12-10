using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetPedia
{
    internal class Hover
    {
        public Hover()
        {
            
        }

        public void ImageHover(Image el)
        {
            var ges = new PointerGestureRecognizer();
            el.GestureRecognizers.Add(ges);

            ges.PointerEntered += Ges_PointerEntered;
            ges.PointerExited += Ges_PointerExited;
        }

        private void Ges_PointerExited(object? sender, PointerEventArgs e)
        {
            (sender as VisualElement).Scale = 1.0f;
        }

        private void Ges_PointerEntered(object? sender, PointerEventArgs e)
        {
            (sender as VisualElement).Scale = 1.03f;
        }
    }
}
