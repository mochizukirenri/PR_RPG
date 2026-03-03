using UnityEngine;

using UnityEngine.UI;


public class HealthBar:MonoBehaviour
{
    public HitPoints hitPoints;

    [HideInInspector]
    public Player player;

    public Image meterImage;

    public Text hpText;
    float maxPoints;

    private void Start()
    {
        maxPoints = player.maxHitPoints;

    }

    private void Update()
    {
        if (player != null)
        {
            meterImage.fillAmount = hitPoints.value / maxPoints;
            hpText.text = "HP:" + (meterImage.fillAmount * 100);

        }
    }

}