using UnityEngine;
using UnityEngine.Timeline;
using UnityEngine.UI;

namespace AoyamaGakuin{
    [TrackClipType(typeof(UIFadeClip))]
    [TrackBindingType(typeof(Graphic))]
    public class UIFadeTrack : TrackAsset
    {
    }
}