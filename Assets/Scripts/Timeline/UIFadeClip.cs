using UnityEngine;
using UnityEngine.Playables;

namespace AoyamaGakuin{
    public class UIFadeClip : PlayableAsset
    {
        public Color ColorFrom = Color.white;
        public Color ColorTo = Color.white;

        public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
        {
            UIFadeMixer behaviour = new UIFadeMixer{
                ColorFrom = ColorFrom,
                ColorTo = ColorTo
            };

            return ScriptPlayable<UIFadeMixer>.Create(graph, behaviour);
        }
    }
}