using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class BlurController : MonoBehaviour
{
    private DepthOfField blur;

    [SerializeField] private Volume postVolume;

    private void Awake()
    {
        if (postVolume != null)
            postVolume.profile.TryGet(out blur);
    }

    public void SetBlur(bool active)
    {
        if (blur != null)
            blur.active = active;
    }
}
