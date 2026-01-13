using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.UI;

namespace AoyamaGakuin{
    public class UIFadeMixer : PlayableBehaviour
    {
        public Color ColorFrom = Color.white;
        public Color ColorTo = Color.white;

        public override void ProcessFrame(Playable playable, FrameData info, object playerData)
        {
            base.ProcessFrame(playable, info, playerData);

            Graphic graphic = playerData as Graphic;

            if(graphic == null) {
                return;
            }

            Color c = Color.Lerp(
                ColorFrom,
                ColorTo,
                (float)playable.GetTime() / (float)playable.GetDuration()
            );

            graphic.color = c;
        }
    }
}