using UnityEngine;

public class PlayerPowerManager : MonoBehaviour
{
    public static PlayerPowerManager Instance;
    public Element currentElement = Element.None;
    void Awake() { Instance = this; }

    public void GiveElementalReward(Element e)
    {
        // unlock the element for the player or add a crystal
        if (e == Element.Fusion) CurrencyManager.Instance.AddFusionCrystals(1);
        else currentElement = e;
    }

    public void ActivateFusion(params Element[] elements)
    {
        // check crystals or cooldown, then apply Fusion boost
        // grant Element.Fusion to player for duration
        StartCoroutine(FusionRoutine());
    }

    System.Collections.IEnumerator FusionRoutine()
    {
        currentElement = Element.Fusion;
        PlayerController pc = FindObjectOfType<PlayerController>();
        var oldTmp = pc.currentElement;
        pc.currentElement = Element.Fusion;
        // boost stats (pseudo)
        yield return new WaitForSeconds(20f);
        pc.currentElement = oldTmp;
    }
}
